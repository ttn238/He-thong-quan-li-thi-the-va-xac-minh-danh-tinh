"""Diem khoi chay AI Service (FastAPI).

Chay:  uvicorn main:app --host 0.0.0.0 --port 8000
"""
import asyncio
import importlib.util
import logging
import os
import subprocess
import sys
import time
import uuid
from contextlib import asynccontextmanager
from pathlib import Path

if importlib.util.find_spec("fastapi") is None:
    _venv_dir = Path(__file__).resolve().parent / ".venv"
    _venv_python = _venv_dir / ("Scripts/python.exe" if os.name == "nt" else "bin/python")
    if _venv_python.exists() and Path(sys.executable).resolve() != _venv_python.resolve():
        if sys.argv and sys.argv[0] not in ("-c", "-m", ""):
            raise SystemExit(subprocess.call([str(_venv_python), *sys.argv]))
        _site = _venv_dir / ("Lib/site-packages" if os.name == "nt" else f"lib/python{sys.version_info.major}.{sys.version_info.minor}/site-packages")
        if _site.exists():
            sys.path.insert(0, str(_site))

from fastapi import FastAPI, Request
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse, RedirectResponse
from starlette.exceptions import HTTPException as StarletteHTTPException

from app.api import face_routes, image_routes, location_routes, ocr_routes, plate_routes
from app.api.deps import get_detector, get_ocr_engine
from app.core.config import get_settings
from app.core.errors import AppError
from app.core.logging_setup import setup_logging
from app.schemas.prediction_schema import ApiResponse, ErrorBody

logger = logging.getLogger("ai-service")


def _error_response(request: Request, status: int, code: str, message: str) -> JSONResponse:
    started = getattr(request.state, "started", time.perf_counter())
    body = ApiResponse(
        success=False,
        request_id=getattr(request.state, "request_id", "-"),
        processing_ms=int((time.perf_counter() - started) * 1000),
        error=ErrorBody(code=code, message=message),
    )
    return JSONResponse(status_code=status, content=body.model_dump())


@asynccontextmanager
async def lifespan(app: FastAPI):
    settings = get_settings()
    setup_logging(settings.log_level)
    app.state.settings = settings
    app.state.semaphore = asyncio.Semaphore(settings.max_concurrent_jobs)
    if settings.preload_models:
        try:
            await asyncio.to_thread(get_ocr_engine().load)
            await asyncio.to_thread(get_detector().load)
            logger.info("models preloaded")
        except Exception:
            # Khong chan khoi dong: endpoint se bao loi ro rang neu thieu mo hinh
            logger.exception("model preload failed")
    yield


def create_app() -> FastAPI:
    settings = get_settings()
    app = FastAPI(
        title="AI Service — Nhận dạng & Đối chiếu Hồ sơ (Hỗ trợ Gợi ý)",
        description=(
            "Microservice hỗ trợ nghiệp vụ cho Hệ thống Quản lý Thi thể và Xác minh Danh tính:\n"
            "- **Face Matching (ArcFace ONNX)**: SCRFD + ArcFace (`buffalo_l` mặc định / `buffalo_sc` siêu nhẹ), "
            "căn chỉnh 5 điểm mốc 112x112, fallback an toàn sang OpenCLIP / Hybrid 512-d.\n"
            "- **Object Detection (YOLOv8n COCO)**: người, phương tiện, vật dụng cá nhân (`personal_item`), "
            "tách riêng pipeline vết xăm/sẹo (`ForensicMarkDetector`, cần trọng số fine-tune `AI_FORENSIC_WEIGHTS`).\n"
            "- **OCR & Document Extraction**: biển số xe & CCCD/CMND (RapidOCR / VietOCR / PaddleOCR).\n"
            "- **Location Search**: chuẩn hóa địa chỉ & tra cứu tọa độ Nominatim/OpenStreetMap.\n\n"
            "**Lưu ý pháp lý:** Mọi kết quả AI chỉ mang tính **gợi ý tham khảo**, không tự kết luận danh tính "
            "và không thay thế phương pháp định danh chính chuẩn DVI (ADN, vân tay, nha khoa)."
        ),
        version=settings.app_version,
        lifespan=lifespan,
    )

    @app.middleware("http")
    async def request_context(request: Request, call_next):
        request.state.request_id = uuid.uuid4().hex[:16]
        request.state.started = time.perf_counter()
        response = await call_next(request)
        response.headers["X-Request-ID"] = request.state.request_id
        # Chi log phuong thuc, duong dan co dinh, ma tra ve, thoi gian
        logger.info(
            "%s %s -> %d (%d ms) rid=%s",
            request.method,
            request.url.path,
            response.status_code,
            (time.perf_counter() - request.state.started) * 1000,
            request.state.request_id,
        )
        return response

    @app.exception_handler(AppError)
    async def app_error_handler(request: Request, exc: AppError):
        return _error_response(request, exc.status_code, exc.code, exc.message)

    @app.exception_handler(RequestValidationError)
    async def validation_handler(request: Request, exc: RequestValidationError):
        return _error_response(request, 422, "VALIDATION_ERROR", "Du lieu yeu cau khong hop le")

    @app.exception_handler(StarletteHTTPException)
    async def http_handler(request: Request, exc: StarletteHTTPException):
        return _error_response(request, exc.status_code, "HTTP_ERROR", str(exc.detail))

    @app.exception_handler(Exception)
    async def unhandled_handler(request: Request, exc: Exception):
        # Khong tra chi tiet noi bo; stack trace chi ghi vao log (khong co du lieu anh)
        logger.exception("unhandled error rid=%s", getattr(request.state, "request_id", "-"))
        return _error_response(request, 500, "INTERNAL_ERROR", "Loi he thong")

    @app.get("/", include_in_schema=False)
    async def root():
        return RedirectResponse(url="/docs")

    @app.get("/health", tags=["System"])
    async def health():
        return {"status": "ok", "service": settings.app_name, "version": settings.app_version}

    app.include_router(ocr_routes.router)
    app.include_router(plate_routes.router)
    app.include_router(image_routes.router)
    app.include_router(location_routes.router)
    app.include_router(face_routes.router)
    return app

app = create_app()


if __name__ == "__main__":
    import uvicorn


    uvicorn.run("main:app", host="127.0.0.1", port=8000)
