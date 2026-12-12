"""API routes cho trich xuat CLIP / Image Embedding va so sanh khuon mat / hinh anh (Task 9.5 & 9.6)."""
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

router = APIRouter(prefix="/api/v1/face", tags=["Face & Image Embedding"])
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
    summary="Trich xuat vector dac trung hinh anh / khuon mat (CLIP / Hybrid 512d + VARBINARY Base64)",
)
async def extract_embedding(
    request: Request,
    prefer_face: bool = Form(True, description="Uu tien cat vung khuon mat truoc khi trich xuat"),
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
            model_name=res.model_name,
            normalized=True,
        )

    result = await run_limited(request, job)
    return success(request, result)


@router.post(
    "/compare",
    response_model=ApiResponse[FaceCompareResponse],
    summary="So sanh do tuong dong giua 2 anh (thi the va nguoi mat tich)",
)
async def compare_faces(
    request: Request,
    file_a: Optional[UploadFile] = File(None, description="Anh A (multipart)"),
    file_b: Optional[UploadFile] = File(None, description="Anh B (multipart)"),
    image_path_a: Optional[str] = Form(None, description="Duong dan anh A"),
    image_path_b: Optional[str] = Form(None, description="Duong dan anh B"),
    threshold: float = Form(75.0, ge=0.0, le=100.0, description="Nguong danh gia khop (%)"),
    prefer_face: bool = Form(True, description="Uu tien cat vung khuon mat neu phat hien"),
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
    summary="So sanh truc tiep 2 vector embedding hoac chuoi Base64 VARBINARY da luu trong SQL",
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
            )
        except ValueError as exc:
            raise AppError(400, "INVALID_VECTOR", str(exc)) from exc

    result = await run_limited(request, job)
    return success(request, result)
