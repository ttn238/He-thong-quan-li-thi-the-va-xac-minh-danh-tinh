"""Cau hinh he thong. Moi gia tri co the ghi de bang bien moi truong tien to AI_
hoac file .env (vi du AI_MAX_IMAGE_MB=5)."""
from functools import lru_cache
from pathlib import Path
from typing import Literal, Optional

from pydantic import Field
from pydantic_settings import BaseSettings, SettingsConfigDict

BASE_DIR = Path(__file__).resolve().parent.parent  # thu muc app/


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="AI_", env_file=".env", extra="ignore")

    app_name: str = "ai-service"
    app_version: str = "1.0.0"
    log_level: str = "INFO"
    data_dir: Path = BASE_DIR / "data"

    # --- Dau vao anh ---
    max_image_mb: float = Field(10.0, gt=0, description="Dung luong anh toi da (MB)")
    max_image_pixels: int = Field(40_000_000, gt=0, description="So pixel toi da (chong decompression bomb)")
    min_image_side: int = Field(32, gt=0, description="Canh ngan nhat cho phep (px)")
    process_max_side: int = Field(1600, gt=0, description="Canh dai toi da khi xu ly, anh lon hon se duoc thu nho")
    allowed_formats: tuple[str, ...] = ("JPEG", "PNG", "WEBP", "BMP")

    # Thu muc goc cho phep doc anh theo duong dan. De trong = tat che do image_path.
    image_base_dir: Optional[Path] = None

    # --- Gioi han thoi gian / tai ---
    request_timeout_s: float = Field(20.0, gt=0, description="Thoi gian xu ly toi da cho 1 request")
    max_concurrent_jobs: int = Field(2, ge=1, description="So tac vu AI chay dong thoi")

    # --- OCR ---
    ocr_min_confidence: float = Field(0.5, ge=0, le=1)

    # Engine OCR: "rapidocr" (mac dinh, ONNX) hoac "paddle" (PaddleOCR, can requirements-paddle.txt)
    ocr_engine: Literal["rapidocr", "paddle", "vietocr"] = "rapidocr"
    vietocr_model: str = "vgg_transformer"
    vietocr_device: str = "cpu"
    paddle_lang: str = "en"
    paddle_device: str = "cpu"  # "cpu" hoac "gpu:0" (GPU chua kiem thu)
    paddle_det_model: Optional[str] = None  # vi du PP-OCRv5_mobile_det (chua kiem thu), None = mac dinh
    paddle_rec_model: Optional[str] = None  # vi du PP-OCRv5_mobile_rec (chua kiem thu), None = mac dinh
    paddle_retry_cooldown_s: float = Field(30.0, ge=0, description="Cho bay nhieu giay sau loi nap truoc khi thu lai")

    # --- Nhan dien doi tuong & pipeline vet xam / seo (Task 15.4) ---
    # The official pretrained COCO weight is downloaded on first load if it is not present.
    detector_weights: Path = BASE_DIR / "models" / "image_model" / "yolov8n.pt"
    detector_min_confidence: float = Field(0.35, ge=0, le=1)
    detector_max_objects: int = Field(50, ge=1)
    # Trong so YOLOv8 fine-tune rieng cho vet xam / seo (de None = chua ho tro, bao unsupported trong missing_fields)
    forensic_weights: Optional[Path] = None
    forensic_min_confidence: float = Field(0.35, ge=0, le=1)

    # --- Nhan dien khuon mat ArcFace ONNX / CLIP / Hybrid (Task 9.5 & 15.4) ---
    # auto: uu tien ArcFace ONNX (buffalo_l / buffalo_sc) -> OpenCLIP -> Hybrid 512-d offline
    embedding_backend: Literal["auto", "arcface", "clip", "hybrid"] = "auto"
    face_model_dir: Path = BASE_DIR / "models" / "face_model"
    # buffalo_l: chinh xac cao nhat (det_10g + w600k_r50, ~191 MB)
    # buffalo_sc: sieu nhe cho may van phong yeu / CI (det_500m + w600k_mbf, ~16 MB)
    face_model_pack: Literal["buffalo_l", "buffalo_sc"] = "buffalo_l"
    face_det_threshold: float = Field(0.45, ge=0.1, le=0.99)
    face_auto_download: bool = False
    clip_model_name: str = "ViT-B-32"
    clip_pretrained: str = "laion2b_s34b_b79k"
    embedding_dim: int = Field(512, ge=64, le=2048)
    face_match_threshold: float = Field(75.0, ge=0, le=100)

    # --- Tra cuu dia diem (Nominatim/OpenStreetMap, mien phi) ---
    # Chinh sach Nominatim cong cong: <= 1 yeu cau/giay, User-Agent dinh danh (nen kem lien he), phai cache,
    # khong gui du lieu ca nhan/mat. Dat geocoder_enabled=false de tat; doi geocoder_base_url de dung may chu rieng.
    geocoder_enabled: bool = True
    geocoder_base_url: str = "https://nominatim.openstreetmap.org"
    geocoder_user_agent: str = "DeathManagement-AI-Service/1.0"
    geocoder_timeout_s: float = Field(5.0, gt=0, description="Timeout moi lan goi nguon tra cuu")
    geocoder_min_interval_s: float = Field(1.0, ge=0, description="Khoang cach toi thieu giua 2 lan goi ra ngoai")
    geocoder_country_codes: str = "vn"
    geocoder_language: str = "vi"
    geocoder_max_attempts: int = Field(3, ge=1, le=5, description="So bien the (day du -> rut gon) thu toi da")
    geocoder_budget_s: float = Field(12.0, gt=0, description="Tong thoi gian toi da de thu cac bien the rut gon")
    geocoder_cache_ttl_s: float = Field(86400.0, ge=0)
    geocoder_negative_cache_ttl_s: float = Field(300.0, ge=0, description="Cache ket qua 'khong tim thay'")
    geocoder_cache_max_entries: int = Field(1000, ge=1)
    geocoder_cooldown_s: float = Field(60.0, ge=0, description="Tam ngung goi sau loi mang/429/403/5xx")

    # Nap san mo hinh luc khoi dong de request dau khong bi cham/timeout
    preload_models: bool = True


@lru_cache
def get_settings() -> Settings:
    return Settings()
