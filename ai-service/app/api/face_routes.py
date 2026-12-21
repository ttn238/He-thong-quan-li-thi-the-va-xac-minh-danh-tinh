"""API routes cho trich xuat Face/Image Embedding (ArcFace ONNX) va so sanh khuon mat (Task 9.5, 9.6 & 15.4)."""
import asyncio
import logging
from typing import Optional

from fastapi import APIRouter, Depends, File, Form, Request, UploadFile

from app.api.deps import get_embedding_extractor, read_image_bytes, run_limited, success
from app.core.errors import AppError, ImageTooLargeError
from app.schemas.face_schema import (
    CompareVectorsRequest,
    EmbeddingResponse,
    FaceBox,
    FaceCompareResponse,
)
from app.schemas.prediction_schema import ApiResponse
from app.services.face_matching import compare_images, compare_vectors
from app.services.feature_extraction import ImageEmbeddingExtractor, embedding_to_base64
from app.utils.image_processing import decode_image, read_bytes_from_path

router = APIRouter(prefix="/api/v1/face", tags=["Face Matching (ArcFace ONNX)"])
logger = logging.getLogger(__name__)


async def _read_pair_bytes(
    request: Request,
    file: Optional[UploadFile],
    image_path: Optional[str],
    label: str,
) -> Optional[bytes]:
    settings = request.app.state.settings
    if file is not None:
        limit = int(settings.max_image_mb * 1024 * 1024)
        data = await file.read(limit + 1)
        if len(data) > limit:
            raise ImageTooLargeError(f"Anh {label} vuot qua {settings.max_image_mb:g} MB")
        return data
    if image_path:
        return await asyncio.to_thread(read_bytes_from_path, image_path, settings)
    return None


@router.post(
    "/embedding",
    response_model=ApiResponse[EmbeddingResponse],
    summary="Trích xuất vector đặc trưng khuôn mặt 512-d (ArcFace ONNX / fallback an toàn)",
    description=(
        "Ưu tiên mô hình InsightFace SCRFD + ArcFace ONNX (`buffalo_l` mặc định hoặc `buffalo_sc` siêu nhẹ) "
        "với bước căn chỉnh 5 điểm mốc khuôn mặt 112x112. Nếu thiếu trọng số hoặc không phát hiện khuôn mặt, "
        "hệ thống tự động fallback sang OpenCLIP (nếu cài) hoặc Hybrid Spatial-HOG 512-d và luôn trả về "
        "`model_name` thực tế kèm cảnh báo trong `warnings`."
    ),
)
async def extract_embedding(
    request: Request,
    prefer_face: bool = Form(True, description="Ưu tiên phát hiện, căn chỉnh khuôn mặt trước khi trích xuất"),
    data: Optional[bytes] = Depends(read_image_bytes),
    extractor: ImageEmbeddingExtractor = Depends(get_embedding_extractor),
):
    settings = request.app.state.settings

    def job() -> EmbeddingResponse:
        bgr = decode_image(data, settings).bgr
        res = extractor.extract(bgr, prefer_face=prefer_face)
        box = (
            FaceBox(xMin=res.face_box[0], yMin=res.face_box[1], xMax=res.face_box[2], yMax=res.face_box[3])
            if res.face_box is not None
            else None
        )
        vec_list = [round(float(x), 6) for x in res.vector.tolist()]
        return EmbeddingResponse(
            embedding=vec_list,
            dimension=res.dimension,
            embedding_base64=embedding_to_base64(res.vector),
            face_detected=res.face_detected,
            face_box=box,
            aligned=res.aligned,
            model_name=res.model_name,
            normalized=True,
            warnings=[res.warning] if res.warning else [],
        )

    result = await run_limited(request, job)
    return success(request, result)


@router.post(
    "/compare",
    response_model=ApiResponse[FaceCompareResponse],
    summary="So sánh độ tương đồng 2 khuôn mặt (CHỈ MANG TÍNH GỢI Ý THAM KHẢO)",
    description=(
        "Trích xuất vector 512-d bằng ArcFace ONNX (`buffalo_l` / `buffalo_sc`, có fallback an toàn) cho cả 2 ảnh "
        "và tính Cosine Similarity + Euclidean Distance. Kết quả luôn kèm `is_advisory_only=true`, `advisory_label` "
        "và `disclaimer` — tuyệt đối không thay thế kết luận pháp lý / DVI (ADN, vân tay, nha khoa)."
    ),
)
async def compare_faces(
    request: Request,
    file_a: Optional[UploadFile] = File(None, description="Ảnh A (multipart)"),
    file_b: Optional[UploadFile] = File(None, description="Ảnh B (multipart)"),
    image_path_a: Optional[str] = Form(None, description="Đường dẫn ảnh A"),
    image_path_b: Optional[str] = Form(None, description="Đường dẫn ảnh B"),
    threshold: float = Form(75.0, ge=0.0, le=100.0, description="Ngưỡng đánh giá khớp tham khảo (%)"),
    prefer_face: bool = Form(True, description="Ưu tiên phát hiện và căn chỉnh khuôn mặt 5 điểm mốc"),
    extractor: ImageEmbeddingExtractor = Depends(get_embedding_extractor),
):
    settings = request.app.state.settings
    data_a = await _read_pair_bytes(request, file_a, image_path_a, "A")
    data_b = await _read_pair_bytes(request, file_b, image_path_b, "B")

    def job() -> FaceCompareResponse:
        bgr_a = decode_image(data_a, settings).bgr
        bgr_b = decode_image(data_b, settings).bgr
        return compare_images(bgr_a, bgr_b, extractor, threshold=threshold, prefer_face=prefer_face)

    result = await run_limited(request, job)
    return success(request, result)


@router.post(
    "/compare-vectors",
    response_model=ApiResponse[FaceCompareResponse],
    summary="So sánh trực tiếp 2 vector embedding / Base64 VARBINARY đã lưu SQL (gợi ý tham khảo)",
    description=(
        "So sánh 2 vector float32[512] hoặc chuỗi Base64 đã lưu trong SQL Server. "
        "Lưu ý: chỉ so sánh 2 vector được sinh bởi CÙNG `model_name` (không trộn `buffalo_l` với `buffalo_sc`)."
    ),
)
async def compare_saved_vectors(
    request: Request,
    payload: CompareVectorsRequest,
):
    def job() -> FaceCompareResponse:
        try:
            return compare_vectors(
                vec_a=payload.vector_a,
                vec_b=payload.vector_b,
                base64_a=payload.base64_a,
                base64_b=payload.base64_b,
                threshold=payload.threshold,
                model_name=payload.model_name,
            )
        except ValueError as exc:
            raise AppError(400, "INVALID_VECTOR", str(exc)) from exc

    result = await run_limited(request, job)
    return success(request, result)
