"""Nhan dien nguoi, phuong tien, vat dung ca nhan bang YOLOv8n (COCO) va tach rieng
pipeline dac diem phap y (hinh xam, seo) qua `ForensicMarkDetector` (Task 15.4).

Luu y: `yolov8n.pt` (COCO 80 lop) KHONG ho tro nhan dien vet xam / seo. Khi muon bat
pipeline vet xam / seo, dat trong so fine-tune rieng va cau hinh `AI_FORENSIC_WEIGHTS`.
"""
import logging
import shutil
import threading
from dataclasses import dataclass
from pathlib import Path
from typing import Optional, Protocol

import numpy as np

from app.core.errors import ModelUnavailableError
from app.schemas.prediction_schema import BoundingBox, DetectedObject, ImageAnalysisResult, ImageInfo
from app.services.feature_extraction import item_attributes, person_attributes, vehicle_attributes
from app.utils.image_processing import LoadedImage

logger = logging.getLogger(__name__)

# id COCO -> (nhan, nhom)
COCO_CLASSES = {
    0: ("person", "person"),
    1: ("bicycle", "vehicle"),
    2: ("car", "vehicle"),
    3: ("motorcycle", "vehicle"),
    5: ("bus", "vehicle"),
    7: ("truck", "vehicle"),
    # Vat dung ca nhan / hien truong thuong gap trong ho so xac minh danh tinh
    24: ("backpack", "personal_item"),
    25: ("umbrella", "personal_item"),
    26: ("handbag", "personal_item"),
    28: ("suitcase", "personal_item"),
    39: ("bottle", "personal_item"),
    67: ("cell phone", "personal_item"),
}

FORENSIC_UNSUPPORTED_NOTE = (
    "YOLOv8n (COCO) chưa được huấn luyện cho vết xăm/sẹo. Cần mô hình fine-tune riêng "
    "(cấu hình AI_FORENSIC_WEIGHTS); vui lòng kiểm tra thủ công bởi giám định viên."
)


@dataclass
class RawDetection:
    class_id: int
    confidence: float
    box: tuple[float, float, float, float]  # x1, y1, x2, y2 tren anh dau vao


class ObjectDetector(Protocol):
    def detect(self, bgr: np.ndarray) -> list[RawDetection]: ...


class YoloDetector:
    def __init__(self, weights: Path, min_confidence: float, max_objects: int) -> None:
        self._weights = Path(weights)
        self._min_conf = min_confidence
        self._max_det = max_objects
        self._model = None
        self._lock = threading.Lock()

    def load(self) -> None:
        if self._model is None:
            with self._lock:
                if self._model is None:
                    from ultralytics import YOLO
                    try:
                        if self._weights.is_file():
                            self._model = YOLO(str(self._weights))
                        elif self._weights.name == "yolov8n.pt":
                            # Ultralytics fetches its official COCO pretrained asset when passed its model name.
                            self._model = YOLO("yolov8n.pt")
                            source = Path(getattr(self._model, "ckpt_path", ""))
                            if source.is_file() and source.resolve() != self._weights.resolve():
                                self._weights.parent.mkdir(parents=True, exist_ok=True)
                                try:
                                    shutil.copy2(source, self._weights)
                                except OSError:
                                    logger.warning("Could not cache YOLO weights under configured model directory")
                        else:
                            self._model = YOLO(str(self._weights))
                    except Exception as exc:
                        logger.exception("YOLO model load failed")
                        raise ModelUnavailableError("Khong nap duoc mo hinh YOLOv8n") from exc

    def detect(self, bgr: np.ndarray) -> list[RawDetection]:
        self.load()
        res = self._model.predict(
            bgr, conf=self._min_conf, classes=list(COCO_CLASSES), max_det=self._max_det, verbose=False
        )[0]
        out = []
        for b in res.boxes:
            out.append(RawDetection(int(b.cls[0]), float(b.conf[0]), tuple(float(v) for v in b.xyxy[0])))
        return out


class ForensicMarkDetector:
    """Pipeline tach rieng cho nhan dien vet xam / seo (yeu cau trong so YOLOv8 fine-tune rieng)."""

    def __init__(self, weights: Optional[Path], min_confidence: float = 0.35, max_objects: int = 50) -> None:
        self._weights = Path(weights) if weights else None
        self._min_conf = min_confidence
        self._max_det = max_objects
        self._model = None
        self._lock = threading.Lock()

    @property
    def is_supported(self) -> bool:
        return self._weights is not None and self._weights.is_file()

    def load(self) -> bool:
        if not self.is_supported:
            return False
        if self._model is not None:
            return True
        with self._lock:
            if self._model is not None:
                return True
            try:
                from ultralytics import YOLO
                self._model = YOLO(str(self._weights))
                logger.info("Loaded custom forensic mark detector: %s", self._weights.name)
                return True
            except Exception:
                logger.exception("Forensic mark model load failed")
                return False

    def detect_marks(self, image: LoadedImage) -> list[DetectedObject]:
        if not self.load():
            return []
        h, w = image.bgr.shape[:2]
        res = self._model.predict(
            image.bgr, conf=self._min_conf, max_det=self._max_det, verbose=False
        )[0]
        names = getattr(res, "names", {}) or {}
        marks: list[DetectedObject] = []
        for b in res.boxes:
            cls_id = int(b.cls[0])
            conf = float(b.conf[0])
            x1, y1, x2, y2 = (int(max(0, v)) for v in (float(val) for val in b.xyxy[0]))
            x2, y2 = min(x2, w), min(y2, h)
            ox1, oy1, ox2, oy2 = image.to_original_box(x1, y1, x2, y2)
            label = str(names.get(cls_id, f"mark_{cls_id}"))
            marks.append(
                DetectedObject(
                    label=label,
                    category="forensic_mark",
                    confidence=round(conf, 4),
                    box=BoundingBox(x_min=ox1, y_min=oy1, x_max=ox2, y_max=oy2),
                    attributes=item_attributes(image.bgr, (x1, y1, x2, y2)),
                )
            )
        marks.sort(key=lambda m: m.confidence, reverse=True)
        return marks


def analyze_image(
    image: LoadedImage,
    detector: ObjectDetector,
    forensic_detector: Optional[ForensicMarkDetector] = None,
) -> ImageAnalysisResult:
    detections = detector.detect(image.bgr)
    h, w = image.bgr.shape[:2]
    objects: list[DetectedObject] = []
    for d in sorted(detections, key=lambda d: d.confidence, reverse=True):
        if d.class_id not in COCO_CLASSES:
            continue
        label, category = COCO_CLASSES[d.class_id]
        x1, y1, x2, y2 = (int(max(0, v)) for v in d.box)
        x2, y2 = min(x2, w), min(y2, h)
        if category == "person":
            attrs = person_attributes(image.bgr, (x1, y1, x2, y2))
        elif category == "vehicle":
            attrs = vehicle_attributes(image.bgr, (x1, y1, x2, y2))
        else:
            attrs = item_attributes(image.bgr, (x1, y1, x2, y2))
        ox1, oy1, ox2, oy2 = image.to_original_box(x1, y1, x2, y2)
        objects.append(
            DetectedObject(
                label=label,
                category=category,
                confidence=round(d.confidence, 4),
                box=BoundingBox(x_min=ox1, y_min=oy1, x_max=ox2, y_max=oy2),
                attributes=attrs,
            )
        )

    forensic_supported = bool(forensic_detector and forensic_detector.is_supported)
    forensic_marks = forensic_detector.detect_marks(image) if forensic_supported else []

    summary: dict[str, int] = {}
    for o in objects:
        summary[o.category] = summary.get(o.category, 0) + 1
    if forensic_marks:
        summary["forensic_mark"] = len(forensic_marks)

    logger.info(
        "image_analysis objects=%d forensic_marks=%d forensic_supported=%s",
        len(objects),
        len(forensic_marks),
        forensic_supported,
    )
    return ImageAnalysisResult(
        image=ImageInfo(width=image.original_width, height=image.original_height),
        objects=objects,
        forensic_marks=forensic_marks,
        forensic_marks_supported=forensic_supported,
        summary=summary,
        advisory_note=(
            "Kết quả AI chỉ mang tính gợi ý tham khảo; mọi đặc điểm nhận dạng cần giám định viên xác minh."
            if forensic_supported
            else FORENSIC_UNSUPPORTED_NOTE
        ),
    )
