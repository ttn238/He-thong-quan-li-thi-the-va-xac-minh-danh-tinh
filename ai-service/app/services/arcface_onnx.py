"""Direct ONNX runner for InsightFace SCRFD face detection and ArcFace embeddings.

Runs without the `insightface` Python/Cython package — only requires `onnxruntime`,
`numpy`, and `opencv-python` (all already in `ai-service/requirements.txt`).

Supported packs (from official InsightFace v0.7 releases):
- `buffalo_l`  (default): `det_10g.onnx` (SCRFD-10G) + `w600k_r50.onnx` (ArcFace ResNet50, 512-d)
- `buffalo_sc` (light):   `det_500m.onnx` (SCRFD-500M) + `w600k_mbf.onnx` (ArcFace MobileFaceNet, 512-d)
"""
from __future__ import annotations

import logging
import threading
import urllib.request
import zipfile
from dataclasses import dataclass
from pathlib import Path
from typing import Optional

import cv2
import numpy as np

logger = logging.getLogger(__name__)

# Official InsightFace v0.7 release URLs & required files per pack.
FACE_MODEL_PACKS: dict[str, dict[str, str]] = {
    "buffalo_l": {
        "url": "https://github.com/deepinsight/insightface/releases/download/v0.7/buffalo_l.zip",
        "det": "det_10g.onnx",
        "rec": "w600k_r50.onnx",
        "rec_label": "w600k_r50",
        "recommended_cosine_threshold": "0.50",
    },
    "buffalo_sc": {
        "url": "https://github.com/deepinsight/insightface/releases/download/v0.7/buffalo_sc.zip",
        "det": "det_500m.onnx",
        "rec": "w600k_mbf.onnx",
        "rec_label": "w600k_mbf",
        "recommended_cosine_threshold": "0.50",
    },
}

# Standard ArcFace 5-point landmark target coordinates for 112x112 aligned crop.
ARCFACE_DST_112 = np.array(
    [
        [38.2946, 51.6963],  # left eye
        [73.5318, 51.5014],  # right eye
        [56.0252, 71.7366],  # nose tip
        [41.5493, 92.3655],  # left mouth corner
        [70.7299, 92.2041],  # right mouth corner
    ],
    dtype=np.float32,
)

_STRIDES = (8, 16, 32)
_NUM_ANCHORS = 2


@dataclass(frozen=True)
class DetectedFace:
    box: tuple[int, int, int, int]  # (x1, y1, x2, y2)
    score: float
    landmarks: np.ndarray  # shape (5, 2) float32


def _umeyama_similarity_2d(src: np.ndarray, dst: np.ndarray) -> np.ndarray:
    """Estimate 2x3 similarity transform matrix mapping `src` (5, 2) -> `dst` (5, 2)."""
    src = np.asarray(src, dtype=np.float64)
    dst = np.asarray(dst, dtype=np.float64)
    num = src.shape[0]
    dim = src.shape[1]

    src_mean = src.mean(axis=0)
    dst_mean = dst.mean(axis=0)
    src_demean = src - src_mean
    dst_demean = dst - dst_mean

    cov = (dst_demean.T @ src_demean) / num
    d = np.ones((dim,), dtype=np.float64)
    if np.linalg.det(cov) < 0:
        d[dim - 1] = -1.0

    u, s, vt = np.linalg.svd(cov)
    rank = np.linalg.matrix_rank(cov)
    r = np.eye(dim, dtype=np.float64)
    if rank == 0:
        return np.array([[1.0, 0.0, 0.0], [0.0, 1.0, 0.0]], dtype=np.float32)
    if rank == dim - 1:
        if np.linalg.det(u) * np.linalg.det(vt) > 0:
            r = u @ vt
        else:
            last = d[dim - 1]
            d[dim - 1] = -1.0
            r = u @ np.diag(d) @ vt
            d[dim - 1] = last
    else:
        r = u @ np.diag(d) @ vt

    src_var = src_demean.var(axis=0).sum()
    scale = 1.0 / src_var * float(s @ d) if src_var > 1e-12 else 1.0
    t = dst_mean - scale * (r @ src_mean)

    mat = np.zeros((2, 3), dtype=np.float32)
    mat[:2, :2] = (scale * r).astype(np.float32)
    mat[:2, 2] = t.astype(np.float32)
    return mat


def align_face_112(bgr: np.ndarray, landmarks: np.ndarray) -> np.ndarray:
    """Align and crop a face to 112x112 using the standard 5-point ArcFace template."""
    mat = _umeyama_similarity_2d(landmarks, ARCFACE_DST_112)
    return cv2.warpAffine(bgr, mat, (112, 112), borderValue=0.0)


def _nms(dets: np.ndarray, thresh: float) -> list[int]:
    x1, y1, x2, y2, scores = dets[:, 0], dets[:, 1], dets[:, 2], dets[:, 3], dets[:, 4]
    areas = np.maximum(0.0, x2 - x1 + 1.0) * np.maximum(0.0, y2 - y1 + 1.0)
    order = scores.argsort()[::-1]
    keep: list[int] = []
    while order.size > 0:
        i = int(order[0])
        keep.append(i)
        if order.size == 1:
            break
        xx1 = np.maximum(x1[i], x1[order[1:]])
        yy1 = np.maximum(y1[i], y1[order[1:]])
        xx2 = np.minimum(x2[i], x2[order[1:]])
        yy2 = np.minimum(y2[i], y2[order[1:]])
        inter = np.maximum(0.0, xx2 - xx1 + 1.0) * np.maximum(0.0, yy2 - yy1 + 1.0)
        iou = inter / np.maximum(1e-6, areas[i] + areas[order[1:]] - inter)
        order = order[np.where(iou <= thresh)[0] + 1]
    return keep


def resolve_pack_paths(model_dir: Path, pack: str) -> tuple[Path, Path]:
    """Return `(det_path, rec_path)` checking `<model_dir>/<pack>/` then `<model_dir>/`."""
    if pack not in FACE_MODEL_PACKS:
        raise ValueError(f"Unsupported face model pack: {pack}")
    meta = FACE_MODEL_PACKS[pack]
    candidates = [model_dir / pack, model_dir]
    for folder in candidates:
        det = folder / meta["det"]
        rec = folder / meta["rec"]
        if det.is_file() and rec.is_file():
            return det, rec
    return model_dir / pack / meta["det"], model_dir / pack / meta["rec"]


def download_face_model_pack(model_dir: Path, pack: str, timeout_s: float = 120.0) -> tuple[Path, Path]:
    """Download an official InsightFace pack zip and extract only its SCRFD + ArcFace ONNX files."""
    if pack not in FACE_MODEL_PACKS:
        raise ValueError(f"Unsupported face model pack: {pack}")
    meta = FACE_MODEL_PACKS[pack]
    target_dir = model_dir / pack
    target_dir.mkdir(parents=True, exist_ok=True)
    det_path = target_dir / meta["det"]
    rec_path = target_dir / meta["rec"]
    if det_path.is_file() and rec_path.is_file():
        return det_path, rec_path

    zip_path = target_dir / f".{pack}.download.zip"
    logger.info("Downloading InsightFace pack '%s' from %s ...", pack, meta["url"])
    req = urllib.request.Request(meta["url"], headers={"User-Agent": "DeathManagement-AI-Service/1.0"})
    try:
        with urllib.request.urlopen(req, timeout=timeout_s) as resp, open(zip_path, "wb") as out:
            while chunk := resp.read(1024 * 1024):
                out.write(chunk)
        needed = {meta["det"], meta["rec"]}
        with zipfile.ZipFile(zip_path, "r") as zf:
            for member in zf.namelist():
                base = Path(member).name
                if base in needed:
                    dest = target_dir / base
                    with zf.open(member) as src, open(dest, "wb") as dst:
                        while chunk := src.read(1024 * 1024):
                            dst.write(chunk)
    finally:
        zip_path.unlink(missing_ok=True)

    if not (det_path.is_file() and rec_path.is_file()):
        raise FileNotFoundError(
            f"Missing required ONNX files after extracting {pack}: {det_path.name}, {rec_path.name}"
        )
    logger.info("Extracted %s and %s into %s", det_path.name, rec_path.name, target_dir)
    return det_path, rec_path


class ArcFaceOnnxPipeline:
    """Thread-safe SCRFD face detector + ArcFace 512-d embedding extractor using onnxruntime."""

    def __init__(
        self,
        model_dir: Path,
        pack: str = "buffalo_l",
        det_thresh: float = 0.45,
        nms_thresh: float = 0.40,
        input_size: tuple[int, int] = (640, 640),
        auto_download: bool = False,
    ) -> None:
        if pack not in FACE_MODEL_PACKS:
            raise ValueError(f"Unsupported face model pack: {pack}")
        self.model_dir = Path(model_dir)
        self.pack = pack
        self.det_thresh = det_thresh
        self.nms_thresh = nms_thresh
        self.input_size = input_size
        self.auto_download = auto_download
        self._meta = FACE_MODEL_PACKS[pack]
        self._det_session = None
        self._rec_session = None
        self._det_input_name = ""
        self._rec_input_name = ""
        self._center_cache: dict[tuple[int, int, int], np.ndarray] = {}
        self._lock = threading.Lock()
        self._load_failed = False

    @property
    def model_name(self) -> str:
        return f"insightface/{self.pack}/{self._meta['rec_label']}"

    @property
    def is_loaded(self) -> bool:
        return self._det_session is not None and self._rec_session is not None

    def load(self) -> bool:
        if self.is_loaded:
            return True
        if self._load_failed:
            return False
        with self._lock:
            if self.is_loaded:
                return True
            if self._load_failed:
                return False
            try:
                import onnxruntime as ort

                det_path, rec_path = resolve_pack_paths(self.model_dir, self.pack)
                if not (det_path.is_file() and rec_path.is_file()):
                    if self.auto_download:
                        det_path, rec_path = download_face_model_pack(self.model_dir, self.pack)
                    else:
                        logger.info(
                            "ArcFace ONNX weights for '%s' not found in %s (run scripts/download_face_models.py)",
                            self.pack,
                            self.model_dir,
                        )
                        return False

                providers = ["CPUExecutionProvider"]
                avail = ort.get_available_providers()
                if "CUDAExecutionProvider" in avail:
                    providers = ["CUDAExecutionProvider", "CPUExecutionProvider"]

                self._det_session = ort.InferenceSession(str(det_path), providers=providers)
                self._rec_session = ort.InferenceSession(str(rec_path), providers=providers)
                self._det_input_name = self._det_session.get_inputs()[0].name
                self._rec_input_name = self._rec_session.get_inputs()[0].name
                logger.info("Loaded ArcFace ONNX pipeline: %s", self.model_name)
                return True
            except Exception as exc:
                self._load_failed = True
                logger.warning("ArcFace ONNX unavailable (%s); falling back", exc)
                return False

    def _anchor_centers(self, height: int, width: int, stride: int) -> np.ndarray:
        key = (height, width, stride)
        cached = self._center_cache.get(key)
        if cached is not None:
            return cached
        centers = np.stack(np.mgrid[:height, :width][::-1], axis=-1).astype(np.float32)
        centers = (centers * stride).reshape((-1, 2))
        centers = np.stack([centers] * _NUM_ANCHORS, axis=1).reshape((-1, 2))
        if len(self._center_cache) < 32:
            self._center_cache[key] = centers
        return centers

    def detect_faces(self, bgr: np.ndarray) -> list[DetectedFace]:
        if not self.load() or bgr is None or bgr.size == 0:
            return []
        in_w, in_h = self.input_size
        img_h, img_w = bgr.shape[:2]
        im_ratio = img_h / float(img_w)
        model_ratio = in_h / float(in_w)
        if im_ratio > model_ratio:
            new_h = in_h
            new_w = max(1, int(new_h / im_ratio))
        else:
            new_w = in_w
            new_h = max(1, int(new_w * im_ratio))
        det_scale = new_h / float(img_h)
        resized = cv2.resize(bgr, (new_w, new_h))
        canvas = np.zeros((in_h, in_w, 3), dtype=np.uint8)
        canvas[:new_h, :new_w, :] = resized

        blob = cv2.dnn.blobFromImage(canvas, 1.0 / 128.0, (in_w, in_h), (127.5, 127.5, 127.5), swapRB=True)
        outputs = self._det_session.run(None, {self._det_input_name: blob})
        fmc = len(_STRIDES)

        scores_list: list[np.ndarray] = []
        bboxes_list: list[np.ndarray] = []
        kps_list: list[np.ndarray] = []
        for idx, stride in enumerate(_STRIDES):
            scores = outputs[idx].reshape(-1)
            bbox_preds = outputs[idx + fmc].reshape(-1, 4) * stride
            kps_preds = outputs[idx + fmc * 2].reshape(-1, 10) * stride
            pos = np.where(scores >= self.det_thresh)[0]
            if pos.size == 0:
                continue
            centers = self._anchor_centers(in_h // stride, in_w // stride, stride)
            cx = centers[pos, 0]
            cy = centers[pos, 1]

            x1 = cx - bbox_preds[pos, 0]
            y1 = cy - bbox_preds[pos, 1]
            x2 = cx + bbox_preds[pos, 2]
            y2 = cy + bbox_preds[pos, 3]
            bboxes_list.append(np.stack([x1, y1, x2, y2], axis=-1) / det_scale)
            scores_list.append(scores[pos])

            kps = kps_preds[pos].reshape(-1, 5, 2).copy()
            kps[:, :, 0] += cx[:, None]
            kps[:, :, 1] += cy[:, None]
            kps_list.append(kps / det_scale)

        if not scores_list:
            return []

        scores_all = np.concatenate(scores_list, axis=0)
        bboxes_all = np.concatenate(bboxes_list, axis=0)
        kps_all = np.concatenate(kps_list, axis=0)
        dets = np.hstack([bboxes_all, scores_all[:, None]]).astype(np.float32)
        keep = _nms(dets, self.nms_thresh)

        faces: list[DetectedFace] = []
        for i in keep:
            x1, y1, x2, y2 = bboxes_all[i]
            box = (
                int(max(0, min(img_w - 1, round(x1)))),
                int(max(0, min(img_h - 1, round(y1)))),
                int(max(0, min(img_w, round(x2)))),
                int(max(0, min(img_h, round(y2)))),
            )
            if box[2] <= box[0] or box[3] <= box[1]:
                continue
            faces.append(DetectedFace(box=box, score=float(scores_all[i]), landmarks=kps_all[i].astype(np.float32)))
        return faces

    def detect_primary_face(self, bgr: np.ndarray) -> Optional[DetectedFace]:
        faces = self.detect_faces(bgr)
        if not faces:
            return None
        # Rank by area weighted by detector confidence so a slightly larger low-confidence
        # box doesn't beat a clear, high-confidence face in multi-person scenes.
        return max(faces, key=lambda f: (f.box[2] - f.box[0]) * (f.box[3] - f.box[1]) * f.score)

    def extract_embedding_from_aligned(self, aligned_112: np.ndarray) -> np.ndarray:
        if not self.load():
            raise RuntimeError("ArcFace ONNX session is not loaded")
        blob = cv2.dnn.blobFromImage(
            aligned_112, 1.0 / 127.5, (112, 112), (127.5, 127.5, 127.5), swapRB=True
        )
        feat = self._rec_session.run(None, {self._rec_input_name: blob})[0]
        vec = np.asarray(feat, dtype=np.float32).reshape(-1)
        norm = float(np.linalg.norm(vec))
        return vec / norm if norm > 1e-12 else vec

    def extract(self, bgr: np.ndarray) -> Optional[tuple[np.ndarray, DetectedFace]]:
        """Detect largest face, align to 112x112 with 5 landmarks, and return `(embedding_512d, face)`."""
        face = self.detect_primary_face(bgr)
        if face is None:
            return None
        aligned = align_face_112(bgr, face.landmarks)
        vec = self.extract_embedding_from_aligned(aligned)
        return vec, face
