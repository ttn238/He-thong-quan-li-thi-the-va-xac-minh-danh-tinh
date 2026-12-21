"""Pydantic schemas cho API trich xuat embedding va so sanh khuon mat / hinh anh (Task 9.5 & 15.4)."""
from typing import Optional

from pydantic import BaseModel, Field

DEFAULT_ADVISORY_LABEL = "CHỈ MANG TÍNH GỢI Ý THAM KHẢO"
DEFAULT_FACE_DISCLAIMER = (
    "Kết quả đối sánh khuôn mặt/hình ảnh bằng AI chỉ mang tính gợi ý tham khảo, "
    "không có giá trị kết luận danh tính pháp lý. Bắt buộc xác minh bởi cán bộ thẩm tra "
    "và các phương pháp định danh chính chuẩn DVI (ADN, vân tay, nha khoa)."
)


class FaceBox(BaseModel):
    xMin: int
    yMin: int
    xMax: int
    yMax: int


class EmbeddingResponse(BaseModel):
    embedding: list[float] = Field(..., description="Vector đặc trưng đã chuẩn hóa L2 (512 chiều)")
    dimension: int = Field(..., description="Số chiều của vector (mặc định 512)")
    embedding_base64: str = Field(..., description="Byte array float32 mã hóa Base64 tương thích SQL VARBINARY(MAX)")
    face_detected: bool = Field(..., description="Có phát hiện được khuôn mặt hay không")
    face_box: Optional[FaceBox] = Field(None, description="Khung bao khuôn mặt nếu phát hiện")
    aligned: bool = Field(False, description="Đã căn chỉnh 5 điểm mốc khuôn mặt 112x112 (ArcFace) hay chưa")
    model_name: str = Field(..., description="Tên mô hình thực tế đã trích xuất (ArcFace ONNX / OpenCLIP / Hybrid)")
    normalized: bool = Field(True, description="Vector đã được chuẩn hóa L2 hay chưa")
    warnings: list[str] = Field(default_factory=list, description="Cảnh báo nếu có fallback mô hình hoặc không thấy mặt")


class CompareVectorsRequest(BaseModel):
    vector_a: Optional[list[float]] = Field(None, description="Vector đặc trưng ảnh A (hoac dung base64_a)")
    vector_b: Optional[list[float]] = Field(None, description="Vector đặc trưng ảnh B (hoac dung base64_b)")
    base64_a: Optional[str] = Field(None, description="VARBINARY Base64 cua anh A")
    base64_b: Optional[str] = Field(None, description="VARBINARY Base64 cua anh B")
    threshold: float = Field(75.0, ge=0.0, le=100.0, description="Ngưỡng điểm % để đánh giá khớp")
    model_name: str = Field("vector-compare", description="Tên mô hình tạo ra 2 vector (tránh trộn khác không gian vector)")


class FaceCompareResponse(BaseModel):
    similarity_score: float = Field(..., ge=0.0, le=100.0, description="Điểm tương đồng quy đổi thang 0 - 100%")
    cosine_similarity: float = Field(..., ge=-1.0, le=1.0, description="Cosine similarity gốc [-1, 1]")
    euclidean_distance: float = Field(..., ge=0.0, description="Khoảng cách Euclidean giữa 2 vector")
    is_match: bool = Field(..., description="Có đạt ngưỡng threshold yêu cầu hay không (chỉ mang tính gợi ý)")
    confidence: float = Field(..., ge=0.0, le=1.0, description="Độ tin cậy chuẩn hóa [0, 1]")
    match_level: str = Field(..., description="Phân loại tham khảo: UuTien / CanXacMinh / CoKhaNang / Thap")
    recommended_cosine_threshold: float = Field(
        0.75, ge=0.0, le=1.0, description="Ngưỡng cosine tham khảo theo mô hình (ArcFace ~0.50, Hybrid/CLIP ~0.75)"
    )
    face_detected_a: bool = False
    face_detected_b: bool = False
    aligned_a: bool = False
    aligned_b: bool = False
    embedding_dim: int = 512
    model_name: str = "hybrid-spatial-hog-512d"
    is_advisory_only: bool = Field(True, description="Luôn True: AI không tự động kết luận danh tính")
    advisory_label: str = Field(DEFAULT_ADVISORY_LABEL, description="Nhãn cảnh báo hiển thị trên WinForms/Web")
    disclaimer: str = Field(DEFAULT_FACE_DISCLAIMER, description="Giải thích giới hạn và nguyên tắc sử dụng AI")
    warnings: list[str] = Field(default_factory=list, description="Cảnh báo fallback / lệch mô hình nếu có")
