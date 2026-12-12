"""Pydantic schemas cho API trich xuat embedding va so sanh hinh anh/khuon mat (Task 9.5 & 9.6)."""
from typing import Optional

from pydantic import BaseModel, Field


class FaceBox(BaseModel):
    xMin: int
    yMin: int
    xMax: int
    yMax: int


class EmbeddingResponse(BaseModel):
    embedding: list[float] = Field(..., description="Vector dac trung da chuan hoa L2")
    dimension: int = Field(..., description="So chieu cua vector (mac dinh 512)")
    embedding_base64: str = Field(..., description="Byte array float32 ma hoa Base64 tuong thich SQL VARBINARY")
    face_detected: bool = Field(..., description="Co phat hien duoc khuon mat hay khong")
    face_box: Optional[FaceBox] = Field(None, description="Khung bao khuon mat neu phat hien")
    model_name: str = Field(..., description="Ten mo hinh trich xuat (CLIP / Hybrid)")
    normalized: bool = Field(True, description="Vector da duoc chuan hoa L2 hay chua")


class CompareVectorsRequest(BaseModel):
    vector_a: Optional[list[float]] = Field(None, description="Vector dac trung anh A (hoac dung base64_a)")
    vector_b: Optional[list[float]] = Field(None, description="Vector dac trung anh B (hoac dung base64_b)")
    base64_a: Optional[str] = Field(None, description="VARBINARY Base64 cua anh A")
    base64_b: Optional[str] = Field(None, description="VARBINARY Base64 cua anh B")
    threshold: float = Field(75.0, ge=0.0, le=100.0, description="Nguong diem % de danh gia khop")


class FaceCompareResponse(BaseModel):
    similarity_score: float = Field(..., ge=0.0, le=100.0, description="Diem tuong dong quy doi thang 0 - 100%")
    cosine_similarity: float = Field(..., ge=-1.0, le=1.0, description="Cosine similarity goc [-1, 1]")
    euclidean_distance: float = Field(..., ge=0.0, description="Khoang cach Euclidean giua 2 vector")
    is_match: bool = Field(..., description="Co dat nguong khop hay khong")
    confidence: float = Field(..., ge=0.0, le=1.0, description="Do tin cay chuan hoa [0, 1]")
    match_level: str = Field(..., description="Phan loai: UuTien / CanXacMinh / CoKhaNang / Thap")
    face_detected_a: bool = False
    face_detected_b: bool = False
    embedding_dim: int = 512
    model_name: str = "hybrid-spatial-hog-512d"
