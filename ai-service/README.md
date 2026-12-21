# AI Service — Trí Tuệ Nhân Tạo Hỗ Trợ Nhận Dạng & Đối Chiếu Hồ Sơ

> **Nguyên tắc nghiệp vụ:** Phân hệ AI chỉ đóng vai trò **hỗ trợ ra quyết định (Decision Support)**. Mọi điểm số tương đồng khuôn mặt và nhận diện vật thể đều gắn nhãn **`CHỈ MANG TÍNH GỢI Ý THAM KHẢO`**, tuyệt đối **không tự động kết luận danh tính** và không thay thế các phương pháp định danh chính chuẩn **DVI** (*ADN, vân tay, nha khoa*).

## 1. Tổng quan & Các module đã triển khai

Microservice phát triển bằng **Python 3.12 + FastAPI**, chạy CPU (không yêu cầu GPU, không cần cài gói `insightface`/MSVC C++ Build Tools):

| Module | Endpoint chính | Mô hình / Cơ chế |
|---|---|---|
| **1. Face Matching (ArcFace ONNX)** | `POST /api/v1/face/embedding`, `/compare`, `/compare-vectors` | InsightFace **SCRFD + ArcFace ONNX trực tiếp** (`buffalo_l` mặc định / `buffalo_sc` siêu nhẹ), căn chỉnh 5 điểm mốc `112×112`, vector `512-d` L2-normalized (`VARBINARY(MAX)` 2048 bytes). Fallback an toàn: `ArcFace ONNX → OpenCLIP → Hybrid Spatial-HOG 512-d`. |
| **2. Phân tích hình ảnh hiện trường** | `POST /api/v1/image/analyze`, `POST /v1/results` | **YOLOv8n (COCO)** phát hiện người (`person`), phương tiện (`vehicle`), vật dụng cá nhân (`personal_item`: `backpack`, `umbrella`, `handbag`, `suitcase`, `bottle`, `cell phone`) kèm màu sắc chủ đạo. Pipeline **vết xăm/sẹo** tách riêng qua `ForensicMarkDetector` (`AI_FORENSIC_WEIGHTS`); khi chưa có trọng số fine-tune riêng sẽ trả `forensic_marks_supported=false` và `status="unsupported"` trong `missing_fields`. |
| **3. OCR biển số & giấy tờ CCCD/CMND** | `POST /api/v1/ocr/license-plate`, `/api/v1/ocr/document` | **RapidOCR (ONNX)** mặc định, tùy chọn **VietOCR (`vgg_transformer`)** đọc tiếng Việt có dấu hoặc **PaddleOCR**. |
| **4. Tra cứu & chuẩn hóa địa điểm** | `POST /api/v1/location/search`, `/from-document` | Chuẩn hóa địa chỉ Việt Nam + tra cứu **Nominatim / OpenStreetMap** (cache TTL, rate limit ≤ 1 req/s, cooldown). |

*(Phần chấm điểm hồ sơ tổng hợp đa tiêu chí — AI Matching dữ liệu — do Backend .NET & SQL Server đảm nhận, đồng bộ với kết quả gợi ý hình ảnh từ `ai-service`.)*

## 2. Cấu trúc thư mục

```text
ai-service/
├── app/
│   ├── api/                 # Endpoints FastAPI: face_routes, image_routes, location_routes, ocr_routes, plate_routes
│   ├── services/
│   │   ├── arcface_onnx.py       # SCRFD detector + căn chỉnh 5 điểm mốc + ArcFace ONNX (buffalo_l / buffalo_sc)
│   │   ├── feature_extraction.py # Chuỗi fallback ArcFace -> OpenCLIP -> Hybrid 512-d & helpers VARBINARY/màu sắc
│   │   ├── face_matching.py      # So sánh cosine/euclidean, chặn trộn model khác nhau, gắn cờ advisory_only
│   │   ├── object_detection.py   # YOLOv8n COCO (người/xe/đồ vật cá nhân) + ForensicMarkDetector (vết xăm/sẹo)
│   │   ├── ocr_service.py, vietocr_engine.py, paddle_ocr_engine.py, document_extractor.py
│   │   └── address_normalizer.py, geocoding_provider.py, location_service.py
│   ├── models/
│   │   ├── face_model/      # Chứa trọng số ONNX (buffalo_l/ hoặc buffalo_sc/, được .gitignore)
│   │   └── image_model/     # yolov8n.pt (và trọng số fine-tune vết xăm/sẹo nếu có)
│   ├── schemas/             # Pydantic schemas (face_schema, prediction_schema, ocr_schema, location_schema)
│   ├── core/                # config.py, errors.py, logging_setup.py
│   └── utils/               # Tiền xử lý & kiểm tra an toàn ảnh đầu vào
├── scripts/
│   ├── download_face_models.py   # Tải bộ ONNX SCRFD + ArcFace chính thức từ InsightFace v0.7
│   └── paddle_smoke_test.py
├── tests/                   # Unit & API integration tests (pytest)
├── env.example
├── main.py
├── postman_collection.json
└── requirements.txt
```

## 3. Cài đặt & Tải trọng số mô hình

```powershell
cd ai-service
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
pip install -r requirements.txt
```

### Tải trọng số khuôn mặt InsightFace ONNX (`app/models/face_model/`)
Chỉ trích xuất **2 file `.onnx` cần dùng** (detector + ArcFace), không cần cài gói `insightface` hay trình biên dịch C++:

```powershell
# Mặc định — độ chính xác cao nhất (det_10g.onnx + w600k_r50.onnx, ~191 MB)
python scripts/download_face_models.py --pack buffalo_l

# Tùy chọn siêu nhẹ cho laptop văn phòng yếu / CI (det_500m.onnx + w600k_mbf.onnx, ~16 MB)
python scripts/download_face_models.py --pack buffalo_sc
```

> **Lưu ý quan trọng:** Vector từ `buffalo_l` (`w600k_r50`) và `buffalo_sc` (`w600k_mbf`) **không cùng không gian vector**. Không so sánh trực tiếp embedding đã lưu trong SQL giữa 2 model khác nhau — API sẽ luôn trả kèm `model_name` để kiểm tra.

Nếu chưa tải trọng số (hoặc chạy offline / không phát hiện được khuôn mặt), `ai-service` vẫn chạy an toàn nhờ fallback sang `open_clip` (nếu cài) hoặc `hybrid-spatial-hog-512d` và trả cảnh báo rõ trong `warnings`.

### Tải trọng số YOLOv8n (`app/models/image_model/yolov8n.pt`)
Trọng số đã đặt sẵn tại `app/models/image_model/yolov8n.pt` (hoặc tự tải khi khởi động lần đầu).

## 4. Chạy service

Chạy từ thư mục `ai-service/` (cổng mặc định `8000`, **giữ cửa sổ terminal mở** trong lúc sử dụng, nhấn `Ctrl+C` để tắt):

```powershell
# Cách 1 — Đã kích hoạt .venv
uvicorn main:app --host 127.0.0.1 --port 8000

# Cách 2 — Chạy trực tiếp bằng Python trong .venv (không cần activate)
.\.venv\Scripts\python.exe -m uvicorn main:app --host 127.0.0.1 --port 8000

# Nếu cổng 8000 bị chiếm, đổi sang cổng khác (ví dụ 8001)
.\.venv\Scripts\python.exe -m uvicorn main:app --host 127.0.0.1 --port 8001
```
- Kiểm tra cổng `8000` có đang chạy không (Windows PowerShell): `netstat -ano | findstr :8000`
- Swagger UI: `http://127.0.0.1:8000/docs`
- Health check: `GET http://127.0.0.1:8000/health`
- Postman: import `postman_collection.json` (đặt `baseUrl = http://127.0.0.1:8000`).

## 5. Hợp đồng API tiêu biểu

### 5.1. `POST /api/v1/face/compare`
Gửi `multipart/form-data` gồm `file_a`, `file_b` (hoặc `image_path_a`, `image_path_b`), `threshold` (mặc định `75.0`), `prefer_face` (mặc định `true`).

Phản hồi `data`:
```json
{
  "similarity_score": 68.42,
  "cosine_similarity": 0.684215,
  "euclidean_distance": 0.794714,
  "is_match": false,
  "confidence": 0.6842,
  "match_level": "CoKhaNang",
  "recommended_cosine_threshold": 0.5,
  "face_detected_a": true,
  "face_detected_b": true,
  "aligned_a": true,
  "aligned_b": true,
  "embedding_dim": 512,
  "model_name": "insightface/buffalo_l/w600k_r50",
  "is_advisory_only": true,
  "advisory_label": "CHỈ MANG TÍNH GỢI Ý THAM KHẢO",
  "disclaimer": "Kết quả đối sánh khuôn mặt/hình ảnh bằng AI chỉ mang tính gợi ý tham khảo, không có giá trị kết luận danh tính pháp lý. Bắt buộc xác minh bởi cán bộ thẩm tra và các phương pháp định danh chính chuẩn DVI (ADN, vân tay, nha khoa).",
  "warnings": []
}
```
> Ngưỡng cosine tham khảo với ArcFace (`w600k_r50`/`w600k_mbf`) là **`0.50`** trở lên (vùng `0.35–0.49` là vùng xám dễ dương tính giả); điểm `similarity_score` giữ nguyên quy đổi minh bạch `clamp(cosine, 0, 1) * 100` để không phóng đại độ tương đồng.

**Bảng phân vùng tham khảo Cosine (`buffalo_l / w600k_r50`):**

| Khoảng Cosine | Diễn giải tham khảo | Ý nghĩa nghiệp vụ |
|---|---|---|
| `< 0.35` | Rất thấp | Gần như chắc chắn khác người |
| `0.35 – 0.49` | **Vùng xám** | Dễ dương tính giả (giống nét/ánh sáng/góc chụp hoặc ảnh AI sinh); **không nên coi là khớp** |
| **`0.50 – 0.65`** | Ngưỡng sàng lọc đề xuất (`recommended_cosine_threshold = 0.50`) | Có khả năng cùng người, ưu tiên đưa cán bộ thẩm tra kiểm tra |
| `> 0.65` | Tương đồng cao | Gợi ý ưu tiên cao nhất, vẫn **bắt buộc xác minh bằng chuẩn DVI** |

*Ghi nhận test thủ công trên Swagger UI (`21/12/2026`): 2 người khác nhau dễ nhầm nét đạt `cosine = 0.436262` (`43.63%`, `match_level: "Thap"` — vùng xám); 2 ảnh khác nhau của cùng 1 người thật đạt `cosine = 0.692753` (`69.28%`, `match_level: "CoKhaNang"`).*

### 5.2. `POST /api/v1/image/analyze`
Phát hiện các nhóm:
- `person` (`person`) — thuộc tính `upper_color`, `lower_color`
- `vehicle` (`bicycle`, `car`, `motorcycle`, `bus`, `truck`) — thuộc tính `color`
- `personal_item` (`backpack`, `umbrella`, `handbag`, `suitcase`, `bottle`, `cell phone`) — thuộc tính `color`
- `forensic_mark` (vết xăm, sẹo) — chỉ kích hoạt khi cấu hình `AI_FORENSIC_WEIGHTS`; mặc định `forensic_marks_supported: false` kèm `advisory_note` yêu cầu kiểm tra thủ công.

### 5.3. Mã lỗi thống nhất
| HTTP | `error.code` | Nguyên nhân |
|---|---|---|
| 400 | `MISSING_IMAGE` / `INVALID_IMAGE` / `INVALID_VECTOR` | Thiếu ảnh, ảnh lỗi, hoặc vector sai kích thước |
| 403 | `IMAGE_PATH_FORBIDDEN` | `image_path` ngoài `AI_IMAGE_BASE_DIR` hoặc chế độ đang tắt |
| 404 | `IMAGE_NOT_FOUND` | Không tìm thấy ảnh |
| 413 | `IMAGE_TOO_LARGE` | Vượt dung lượng hoặc giới hạn pixel |
| 415 | `UNSUPPORTED_MEDIA_TYPE` | Định dạng ảnh không hỗ trợ |
| 422 | `VALIDATION_ERROR` | Tham số đầu vào không hợp lệ |
| 503 | `MODEL_UNAVAILABLE` | Thiếu trọng số bắt buộc / lỗi nạp mô hình |
| 504 | `PROCESSING_TIMEOUT` | Quá `AI_REQUEST_TIMEOUT_S` hoặc hàng đợi đầy |

## 6. Biến môi trường chính (tiền tố `AI_`, xem `env.example`)

| Biến | Mặc định | Ý nghĩa |
|---|---|---|
| `AI_EMBEDDING_BACKEND` | `auto` | `auto` (ArcFace → OpenCLIP → Hybrid) \| `arcface` \| `clip` \| `hybrid` |
| `AI_FACE_MODEL_PACK` | `buffalo_l` | `buffalo_l` (chính xác cao) \| `buffalo_sc` (siêu nhẹ) |
| `AI_FACE_DET_THRESHOLD` | `0.45` | Ngưỡng phát hiện khuôn mặt SCRFD |
| `AI_FACE_AUTO_DOWNLOAD` | `false` | Tự tải ONNX nếu thiếu (nên tắt trên CI/offline) |
| `AI_FORENSIC_WEIGHTS` | *(trống)* | Đường dẫn trọng số YOLOv8 fine-tune cho vết xăm/sẹo |
| `AI_FORENSIC_MIN_CONFIDENCE` | `0.35` | Ngưỡng tin cậy cho pipeline vết xăm/sẹo |
| `AI_DETECTOR_MIN_CONFIDENCE` | `0.35` | Ngưỡng tin cậy YOLOv8n COCO |
| `AI_OCR_ENGINE` | `rapidocr` | `rapidocr` \| `vietocr` \| `paddle` |
| `AI_REQUEST_TIMEOUT_S` | `20` | Thời gian chờ tối đa mỗi request |
| `AI_MAX_CONCURRENT_JOBS` | `2` | Số tác vụ AI chạy đồng thời |
| `AI_PRELOAD_MODELS` | `true` | Nạp sẵn OCR + YOLO khi khởi động |

## 7. Kiểm thử

Chạy từ thư mục gốc repository:

```powershell
# Bộ unit & API integration tests (không cần mạng)
& ./ai-service/.venv/Scripts/python.exe -m pytest -c ai-service/pytest.ini ai-service/tests -q -p no:cacheprovider

# Bộ real-model tests (chạy thật YOLOv8n, RapidOCR và ArcFace ONNX nếu đã tải weights)
$env:AI_RUN_REAL_MODELS='1'
& ./ai-service/.venv/Scripts/python.exe -m pytest -c tests/ai/pytest.ini tests/ai -v -p no:cacheprovider
```
Xem thêm báo cáo giới hạn AI & số liệu kiểm thử thực tế tại `docs/reports/15.4-ai-limitations-and-test-report.md`.

## 8. Bảo mật & Log
- Log chỉ ghi `request_id`, phương thức, endpoint, HTTP status, thời gian xử lý và số lượng kết quả — **không ghi** biển số, tên file, đường dẫn hay nội dung ảnh.
- Ảnh nhạy cảm (`body#`, `img#`, `hosothithe#`) được xóa khỏi ổ đĩa `ai-service/app/data/` ngay sau khi phân tích `/v1/results`.
- Service chưa bật xác thực nội bộ: chỉ mở trong mạng nội bộ hoặc đặt sau Backend / `DeathManagement.ImageApi`.
