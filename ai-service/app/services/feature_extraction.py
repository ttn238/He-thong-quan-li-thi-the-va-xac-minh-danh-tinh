"""Trich dac diem nhan dang va Image/Face Embedding (Task 9.5 & 15.4).

Ho tro:
- Dac diem mau sac (trang phuc, xe, vat dung ca nhan) cho pipeline object detection.
- Trich xuat vector khuon mat 512-d chuan L2 bang InsightFace SCRFD + ArcFace ONNX truc tiep
  (`buffalo_l` mac dinh hoac `buffalo_sc` sieu nhe), kem chuoi fallback an toan:
  ArcFace ONNX -> OpenCLIP (neu cai) -> Hybrid Spatial-HOG 512-d.
- Luon tra `model_name` thuc te va chuyen doi vector <-> bytes (VARBINARY SQL) <-> Base64.
"""
from __future__ import annotations

import base64
import importlib.util
import logging
from dataclasses import dataclass
from functools import lru_cache
from pathlib import Path
from typing import Optional

import cv2
import numpy as np

from app.services.arcface_onnx import ArcFaceOnnxPipeline

logger = logging.getLogger(__name__)

_COLOR_NAMES = ["black", "white", "gray", "red", "orange", "yellow", "green", "cyan", "blue", "purple", "pink"]


def dominant_color(region_bgr: np.ndarray) -> str:
    """Ten mau chiem uu the trong vung anh (tieng Anh, on dinh cho API)."""
    if region_bgr is None or region_bgr.size == 0:
        return "unknown"
    hsv = cv2.cvtColor(region_bgr, cv2.COLOR_BGR2HSV).reshape(-1, 3).astype(np.int32)
    hue, sat, val = hsv[:, 0], hsv[:, 1], hsv[:, 2]
    idx = np.full(len(hsv), 2)  # gray
    idx[val < 55] = 0           # black
    chromatic = (val >= 55) & (sat >= 45)
    idx[(val >= 55) & (sat < 45) & (val >= 190)] = 1  # white
    h = hue[chromatic]
    names = np.select(
        [(h < 8) | (h >= 170), h < 22, h < 35, h < 85, h < 100, h < 130, h < 155],
        [3, 4, 5, 6, 7, 8, 9],
        default=10,
    )
    idx[chromatic] = names
    return _COLOR_NAMES[int(np.bincount(idx, minlength=len(_COLOR_NAMES)).argmax())]


def person_attributes(bgr: np.ndarray, box: tuple[int, int, int, int]) -> dict[str, str]:
    """Uoc luong mau ao (than tren) va quan (than duoi) tu khung nguoi."""
    x1, y1, x2, y2 = box
    h, w = y2 - y1, x2 - x1
    if h < 20 or w < 10:
        return {}
    cx1, cx2 = x1 + int(w * 0.2), x2 - int(w * 0.2)
    upper = bgr[y1 + int(h * 0.20): y1 + int(h * 0.50), cx1:cx2]
    lower = bgr[y1 + int(h * 0.55): y1 + int(h * 0.90), cx1:cx2]
    return {"upper_color": dominant_color(upper), "lower_color": dominant_color(lower)}


def vehicle_attributes(bgr: np.ndarray, box: tuple[int, int, int, int]) -> dict[str, str]:
    x1, y1, x2, y2 = box
    h, w = y2 - y1, x2 - x1
    if h < 10 or w < 10:
        return {}
    core = bgr[y1 + int(h * 0.25): y1 + int(h * 0.75), x1 + int(w * 0.2): x2 - int(w * 0.2)]
    return {"color": dominant_color(core)}


def item_attributes(bgr: np.ndarray, box: tuple[int, int, int, int]) -> dict[str, str]:
    """Uoc luong mau sac chinh cua vat dung ca nhan / do vat hien truong."""
    return vehicle_attributes(bgr, box)


# ---------------------------------------------------------------------------
# Task 9.5 & 15.4: ArcFace ONNX / CLIP / Hybrid Embedding + VARBINARY helpers
# ---------------------------------------------------------------------------

@dataclass(frozen=True)
class EmbeddingResult:
    vector: np.ndarray          # float32 1D L2-normalized
    dimension: int
    face_detected: bool
    face_box: Optional[tuple[int, int, int, int]]  # (x1, y1, x2, y2)
    model_name: str
    aligned: bool = False
    warning: Optional[str] = None


@lru_cache(maxsize=1)
def _get_face_cascade() -> Optional[cv2.CascadeClassifier]:
    try:
        cascade_path = cv2.data.haarcascades + "haarcascade_frontalface_default.xml"
        clf = cv2.CascadeClassifier(cascade_path)
        if clf.empty():
            return None
        return clf
    except Exception:
        return None


def detect_primary_face(bgr: np.ndarray) -> Optional[tuple[int, int, int, int]]:
    """Phat hien khuon mat lon nhat trong anh (tra ve (x1, y1, x2, y2) hoac None)."""
    if bgr is None or bgr.size == 0:
        return None
    clf = _get_face_cascade()
    if clf is None:
        return None
    gray = cv2.cvtColor(bgr, cv2.COLOR_BGR2GRAY)
    gray = cv2.equalizeHist(gray)
    faces = clf.detectMultiScale(gray, scaleFactor=1.1, minNeighbors=4, minSize=(32, 32))
    if len(faces) == 0:
        return None
    # Chon khuon mat co dien tich lon nhat
    x, y, w, h = max(faces, key=lambda f: int(f[2]) * int(f[3]))
    # Mo rong margin 15% de giu duong net khuon mat
    img_h, img_w = bgr.shape[:2]
    mx = int(w * 0.15)
    my = int(h * 0.15)
    x1 = max(0, int(x) - mx)
    y1 = max(0, int(y) - my)
    x2 = min(img_w, int(x + w) + mx)
    y2 = min(img_h, int(y + h) + my)
    return (x1, y1, x2, y2)


@lru_cache(maxsize=4)
def _orthogonal_projection(in_dim: int, out_dim: int) -> np.ndarray:
    """Tao ma tran chieu co dinh (deterministic orthogonal-like) de giam chieu on dinh offline."""
    rng = np.random.default_rng(seed=20260905)
    mat = rng.standard_normal((in_dim, out_dim), dtype=np.float32)
    # Chuan hoa tung cot de bao toan khoang cach
    norms = np.linalg.norm(mat, axis=0, keepdims=True)
    norms = np.where(norms == 0, 1.0, norms)
    return mat / norms


def _l2_normalize(vec: np.ndarray) -> np.ndarray:
    vec = np.asarray(vec, dtype=np.float32).reshape(-1)
    norm = float(np.linalg.norm(vec))
    if norm > 1e-12:
        return vec / norm
    return vec


def _compute_hybrid_descriptor(bgr: np.ndarray, out_dim: int = 512) -> np.ndarray:
    """Trich xuat descriptor da ty le (Spatial Lab/HSV + HOG Gradient + Structural Grid)
    va chieu ve vector chuan L2 `out_dim` chieu. Hoat dong 100% offline, on dinh va nhanh."""
    resized = cv2.resize(bgr, (128, 128), interpolation=cv2.INTER_AREA)

    # 1. Spatial Color Histogram theo luoi 2x2 trong khong gian Lab (ben voi anh sang)
    lab = cv2.cvtColor(resized, cv2.COLOR_BGR2LAB)
    color_feats: list[np.ndarray] = []
    for r in range(2):
        for c in range(2):
            cell = lab[r * 64:(r + 1) * 64, c * 64:(c + 1) * 64]
            hist_l = cv2.calcHist([cell], [0], None, [16], [0, 256]).flatten()
            hist_a = cv2.calcHist([cell], [1], None, [16], [0, 256]).flatten()
            hist_b = cv2.calcHist([cell], [2], None, [16], [0, 256]).flatten()
            h_vec = np.concatenate([hist_l, hist_a, hist_b]).astype(np.float32)
            color_feats.append(_l2_normalize(h_vec))

    # 2. Gradient Orientation Histogram (HOG-like) theo luoi 4x4 tren anh xam
    gray = cv2.cvtColor(resized, cv2.COLOR_BGR2GRAY).astype(np.float32) / 255.0
    gx = cv2.Sobel(gray, cv2.CV_32F, 1, 0, ksize=3)
    gy = cv2.Sobel(gray, cv2.CV_32F, 0, 1, ksize=3)
    mag, ang = cv2.cartToPolar(gx, gy, angleInDegrees=True)
    hog_feats: list[np.ndarray] = []
    for r in range(4):
        for c in range(4):
            cell_mag = mag[r * 32:(r + 1) * 32, c * 32:(c + 1) * 32]
            cell_ang = ang[r * 32:(r + 1) * 32, c * 32:(c + 1) * 32]
            bins = np.floor((cell_ang % 180.0) / 20.0).astype(np.int32)
            bins = np.clip(bins, 0, 8)
            hist = np.bincount(bins.ravel(), weights=cell_mag.ravel(), minlength=9).astype(np.float32)
            hog_feats.append(_l2_normalize(hist))

    # 3. Thumbnail structural grayscale 16x16 (giam nhieu, giu cau truc tong the)
    thumb = cv2.resize(gray, (16, 16), interpolation=cv2.INTER_AREA).flatten()
    thumb_centered = _l2_normalize(thumb - float(np.mean(thumb)))

    raw = np.concatenate([*color_feats, *hog_feats, thumb_centered]).astype(np.float32)
    proj = _orthogonal_projection(len(raw), out_dim)
    return _l2_normalize(raw @ proj)


class ImageEmbeddingExtractor:
    """Bo trich xuat embedding khuon mat / hinh anh thong nhat cho AI Service.

    Thu tu uu tien khi `backend="auto"`:
    1. InsightFace SCRFD + ArcFace ONNX (`buffalo_l` mac dinh hoac `buffalo_sc` nhe) — 512-d,
       co can chinh khuon mat 5 diem moc (112x112).
    2. OpenCLIP (neu cai `open_clip`).
    3. Hybrid Spatial-HOG descriptor (`hybrid-spatial-hog-512d`, 100% offline fallback).
    """

    def __init__(
        self,
        backend: str = "auto",
        clip_model_name: str = "ViT-B-32",
        clip_pretrained: str = "laion2b_s34b_b79k",
        embedding_dim: int = 512,
        face_model_dir: Optional[Path] = None,
        face_model_pack: str = "buffalo_l",
        face_det_threshold: float = 0.45,
        face_auto_download: bool = False,
    ):
        self.backend = backend
        self.clip_model_name = clip_model_name
        self.clip_pretrained = clip_pretrained
        self.embedding_dim = embedding_dim
        self.face_model_dir = Path(face_model_dir) if face_model_dir is not None else (
            Path(__file__).resolve().parent.parent / "models" / "face_model"
        )
        self.face_model_pack = face_model_pack
        self.face_det_threshold = face_det_threshold
        self.face_auto_download = face_auto_download

        self._arcface: Optional[ArcFaceOnnxPipeline] = None
        self._clip_model = None
        self._clip_preprocess = None
        self._active_model_name: Optional[str] = None

    def _get_arcface(self) -> Optional[ArcFaceOnnxPipeline]:
        if self.backend in ("clip", "hybrid"):
            return None
        if self._arcface is None:
            self._arcface = ArcFaceOnnxPipeline(
                model_dir=self.face_model_dir,
                pack=self.face_model_pack,
                det_thresh=self.face_det_threshold,
                auto_download=self.face_auto_download,
            )
        return self._arcface if self._arcface.load() else None

    @property
    def active_backend_name(self) -> str:
        """Ten model uu tien cao nhat hien co the nap duoc tren moi truong nay."""
        arc = self._get_arcface()
        if arc is not None:
            return arc.model_name
        if self.backend not in ("hybrid", "arcface") and self._try_load_clip():
            return self._active_model_name or f"open_clip/{self.clip_model_name}"
        return f"hybrid-spatial-hog-{self.embedding_dim}d"

    def _try_load_clip(self) -> bool:
        if self._clip_model is not None:
            return True
        if self.backend in ("hybrid", "arcface"):
            return False
        if importlib.util.find_spec("open_clip") is None:
            return False
        try:
            import open_clip  # type: ignore
            import torch
            model, _, preprocess = open_clip.create_model_and_transforms(
                self.clip_model_name, pretrained=self.clip_pretrained, device="cpu"
            )
            model.eval()
            self._clip_model = model
            self._clip_preprocess = preprocess
            self._active_model_name = f"open_clip/{self.clip_model_name}"
            logger.info("Loaded CLIP model: %s", self._active_model_name)
            return True
        except Exception as exc:
            logger.warning("CLIP unavailable (%s); falling back to hybrid embedding", exc)
            return False

    def extract(self, bgr: np.ndarray, prefer_face: bool = True) -> EmbeddingResult:
        """Trich xuat embedding tu anh BGR.

        Neu `prefer_face=True` va ArcFace ONNX san sang:
        - Phat hien khuon mat bang SCRFD, can chinh 5 diem moc (112x112) va trich xuat ArcFace 512-d.
        - Neu khong phat hien duoc khuon mat, tu dong fallback ve OpenCLIP/Hybrid va gan `warning` ro rang.
        """
        if bgr is None or bgr.size == 0:
            raise ValueError("Anh dau vao rong")

        warning: Optional[str] = None
        if prefer_face and self.backend in ("auto", "arcface"):
            arc = self._get_arcface()
            if arc is not None:
                arc_out = arc.extract(bgr)
                if arc_out is not None:
                    vec, face = arc_out
                    return EmbeddingResult(
                        vector=_l2_normalize(vec),
                        dimension=int(vec.shape[0]),
                        face_detected=True,
                        face_box=face.box,
                        model_name=arc.model_name,
                        aligned=True,
                    )
                warning = (
                    f"Khong phat hien khuon mat ro rang bang SCRFD ({self.face_model_pack}); "
                    "da fallback sang mo hinh du phong."
                )
            elif self.backend == "arcface":
                warning = (
                    f"Chua nap duoc trong so ArcFace ONNX ({self.face_model_pack}) trong {self.face_model_dir}; "
                    "da fallback sang mo hinh du phong."
                )
            else:
                warning = (
                    f"Trong so ArcFace ONNX ({self.face_model_pack}) chua duoc cai dat; "
                    "dang su dung mo hinh du phong."
                )

        face_box = detect_primary_face(bgr) if prefer_face else None
        face_detected = face_box is not None
        roi = bgr[face_box[1]:face_box[3], face_box[0]:face_box[2]] if face_box is not None else bgr
        if roi.size == 0:
            roi = bgr
            face_detected = False
            face_box = None

        if self._try_load_clip():
            import torch
            from PIL import Image
            rgb = cv2.cvtColor(roi, cv2.COLOR_BGR2RGB)
            pil_img = Image.fromarray(rgb)
            tensor = self._clip_preprocess(pil_img).unsqueeze(0)
            with torch.no_grad():
                feat = self._clip_model.encode_image(tensor)
                feat = feat / feat.norm(dim=-1, keepdim=True)
            vec = feat.squeeze(0).cpu().numpy().astype(np.float32)
            return EmbeddingResult(
                vector=_l2_normalize(vec),
                dimension=int(vec.shape[0]),
                face_detected=face_detected,
                face_box=face_box,
                model_name=self._active_model_name or f"open_clip/{self.clip_model_name}",
                aligned=False,
                warning=warning,
            )

        vec = _compute_hybrid_descriptor(roi, out_dim=self.embedding_dim)
        return EmbeddingResult(
            vector=vec,
            dimension=self.embedding_dim,
            face_detected=face_detected,
            face_box=face_box,
            model_name=f"hybrid-spatial-hog-{self.embedding_dim}d",
            aligned=False,
            warning=warning,
        )


# ---------------------------------------------------------------------------
# Helpers chuyen doi vector <-> bytes (VARBINARY SQL Server) <-> Base64
# ---------------------------------------------------------------------------

def embedding_to_bytes(vector: np.ndarray | list[float]) -> bytes:
    """Chuyen vector float sang chuoi byte little-endian float32 (tuong thich SQL VARBINARY(MAX))."""
    arr = np.asarray(vector, dtype="<f4").reshape(-1)
    return arr.tobytes()


def bytes_to_embedding(raw: bytes) -> np.ndarray:
    """Khoi phuc vector float32 tu bytes VARBINARY SQL Server."""
    if not raw or len(raw) % 4 != 0:
        raise ValueError("Du lieu byte embedding khong hop le (do dai phai chia het cho 4)")
    return np.frombuffer(raw, dtype="<f4").copy()


def embedding_to_base64(vector: np.ndarray | list[float]) -> str:
    """Ma hoa vector sang Base64 de truyen qua JSON API va giai ma thanh VARBINARY."""
    return base64.b64encode(embedding_to_bytes(vector)).decode("ascii")


def base64_to_embedding(b64: str) -> np.ndarray:
    """Giai ma chuoi Base64 thanh numpy float32 vector."""
    raw = base64.b64decode(b64.encode("ascii"))
    return bytes_to_embedding(raw)
