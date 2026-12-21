import logging
from typing import Optional

from fastapi import APIRouter, Depends, Request

from app.api.deps import get_detector, get_forensic_detector, read_image_bytes, run_limited, success
from app.schemas.prediction_schema import ApiResponse, ImageAnalysisResult
from app.services.object_detection import ForensicMarkDetector, ObjectDetector, analyze_image
from app.utils.image_processing import decode_image

router = APIRouter(prefix="/api/v1/image", tags=["Image analysis"])
logger = logging.getLogger(__name__)


@router.post(
    "/analyze",
    response_model=ApiResponse[ImageAnalysisResult],
    summary="Nhận diện người, phương tiện, vật dụng cá nhân (YOLOv8n COCO) và pipeline vết xăm/sẹo",
    description=(
        "Phát hiện nhóm `person`, `vehicle` và `personal_item` (backpack, handbag, suitcase, umbrella, bottle, "
        "cell phone) kèm ước lượng màu sắc cơ bản. Đặc điểm pháp y (vết xăm, sẹo) được tách riêng qua "
        "`ForensicMarkDetector` (`AI_FORENSIC_WEIGHTS`); khi chưa có trọng số fine-tune riêng, API trả "
        "`forensic_marks_supported=false` kèm ghi chú yêu cầu giám định viên kiểm tra thủ công."
    ),
)
async def analyze(
    request: Request,
    data: Optional[bytes] = Depends(read_image_bytes),
    detector: ObjectDetector = Depends(get_detector),
    forensic_detector: ForensicMarkDetector = Depends(get_forensic_detector),
):
    settings = request.app.state.settings

    def job() -> ImageAnalysisResult:
        return analyze_image(decode_image(data, settings), detector, forensic_detector)

    result = await run_limited(request, job)
    return success(request, result)