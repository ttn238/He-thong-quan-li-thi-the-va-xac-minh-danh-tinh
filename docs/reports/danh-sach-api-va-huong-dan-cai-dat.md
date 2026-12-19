# Danh Sách Toàn Bộ API & Hướng Dẫn Cài Đặt Cho Thành Viên Nhóm

> **Dự án:** Hệ Thống Quản Lý Thi Thể Và Xác Minh Danh Tính (`QL_XACMINHTHITHE`)  
> **Mục đích:** Tổng hợp đầy đủ các API nội bộ và API bên ngoài mà dự án đang sử dụng, giải thích chức năng từng API và hướng dẫn cài đặt từng bước để toàn bộ thành viên trong nhóm dựng môi trường đồng nhất.

---

## 1. Tóm tắt nhanh cho nhóm

- **Không có API trả phí hay yêu cầu đăng ký API Key bắt buộc** (không cần OpenAI API Key, không cần Google Maps API Key trả phí).
- Toàn bộ hệ thống gồm **3 API nội bộ tự chạy (self-hosted)** nằm sẵn trong repository và **3 nhóm API công khai miễn phí bên ngoài** (có cơ chế fallback nếu máy offline):

| Nhóm | Tên API / Dịch vụ | Cổng / Địa chỉ mặc định | Cần API Key? | Bắt buộc cài? |
| :--- | :--- | :--- | :---: | :---: |
| **Nội bộ #1** | **Backend Core API** (`DeathManagement.API` - .NET 10) | `http://localhost:5000` | Không (dùng JWT nội bộ) | **Bắt buộc** |
| **Nội bộ #2** | **Backend Image / AI Gateway API** (`DeathManagement.ImageApi` - .NET 10) | `http://localhost:5001` | Không (dùng chung JWT Key) | **Bắt buộc** (khi dùng Web UI phân tích ảnh AI) |
| **Nội bộ #3** | **AI Service** (`ai-service` - Python FastAPI) | `http://localhost:8000` | Không | **Bắt buộc** (cho OCR, YOLO, Face Matching, Địa điểm) |
| **Bên ngoài #1** | **OpenStreetMap Nominatim API** | `https://nominatim.openstreetmap.org` | Không (cần `User-Agent`) | Tự động gọi qua Internet |
| **Bên ngoài #2** | **ipwho.is Geolocation API** | `https://ipwho.is/` | Không | Tự động gọi (fallback GPS theo IP) |
| **Bên ngoài #3** | **Google Maps & OpenStreetMap URL/Embed** | `https://www.google.com/maps/...` & `https://www.openstreetmap.org/...` | Không | Tự động mở trên trình duyệt / iframe |

---

## 2. Kiến trúc kết nối giữa các API

```mermaid
flowchart LR
    FE["Frontend Web<br/>React + Vite<br/>(localhost:5173)"]
    WF["Desktop App<br/>WinForms .NET 10<br/>(DeathManagement.API)"]
    API1["Backend Core API<br/>DeathManagement.API<br/>(localhost:5000)"]
    API2["Image / AI Gateway API<br/>DeathManagement.ImageApi<br/>(localhost:5001)"]
    AI["AI Service<br/>Python FastAPI<br/>(localhost:8000)"]
    DB[("SQL Server<br/>QL_XACMINHTHITHE<br/>(localhost:1433 / SQLEXPRESS)")]
    EXT["API Công khai miễn phí<br/>Nominatim OSM / ipwho.is"]

    FE -->|"/api/*"| API1
    FE -->|"/api/v1/identification/images/*"| API2
    FE -->|"Reverse Geocode (trực tiếp)"| EXT
    WF --> DB
    WF --> AI
    WF --> EXT
    API1 --> DB
    API1 --> AI
    API2 -->|"Xác thực JWT & Proxy"| AI
    AI -->|"Tra cứu địa điểm"| EXT
```

---

## 3. Chi tiết các API trong dự án

### 3.1. Các API nội bộ (Thành viên cần cài đặt & khởi chạy)

#### A. Backend Core API — `DeathManagement.API` (.NET 10)
- **Thư mục mã nguồn:** `backend/src/DeathManagement.API`
- **Địa chỉ mặc định:** `http://localhost:5000`
- **Vai trò:** Xử lý toàn bộ nghiệp vụ chính, kết nối SQL Server (`QL_XACMINHTHITHE`), xác thực JWT, phân quyền RBAC và ghi nhật ký Audit Log. Project này vừa chạy được giao diện **WinForms Desktop** (mặc định), vừa chạy được **RESTful Web API** khi truyền cờ `--body-api`.
- **17 nhóm Endpoint chính (Controllers):**

| STT | Controller | Route gốc | Chức năng chính |
| :-: | :--- | :--- | :--- |
| 1 | `AuthController` | `/api/v1/auth` | Đăng nhập (`login`), đăng ký công dân (`register-citizen`), đổi mật khẩu (`change-password`). |
| 2 | `UserController` | `/api/v1/users` | Quản lý tài khoản, thông tin cá nhân (`me`), khóa/mở khóa, đặt lại mật khẩu. |
| 3 | `RoleController` | `/api/v1/roles` | Quản lý vai trò, danh sách quyền (`permissions`), gán vai trò/quyền. |
| 4 | `BodyController` | `/api/v1/bodies` | Quản lý hồ sơ thi thể chưa xác định danh tính, đặc điểm nhận dạng, ảnh thi thể (có mã hóa), trạng thái & lịch sử trạng thái. |
| 5 | `MissingPersonController` | `/api/v1/missing-persons` | Quản lý hồ sơ người mất tích, tìm kiếm, ảnh người mất tích. |
| 6 | `CitizenController` | `/api/v1/citizens` | Tra cứu kho công dân CCCD, đối chiếu công dân với hồ sơ thi thể (`match-body/{bodyId}`), ảnh công dân. |
| 7 | `IncidentController` | `/api/v1/incidents` | Tiếp nhận & quản lý tin báo vụ việc, hiện trường, tọa độ GPS. |
| 8 | `ObjectController` | `/api/v1/objects` | Quản lý vật phẩm, tư trang, phương tiện đi kèm thi thể / vụ việc. |
| 9 | `ImageController` | `/api/v1/images` | Tải lên, lưu trữ và truy xuất hình ảnh hồ sơ. |
| 10 | `StorageController` | `/api/v1/storage` & `/api/v1/storage-locations` | Quản lý khu vực/ngăn lưu trữ bảo quản, sơ đồ (`map`), tiếp nhận (`receive`), phân bổ (`assign`), di chuyển (`move`), lịch sử di chuyển. |
| 11 | `IdentificationController` | `/api/v1/identifications` | Đối chiếu hồ sơ, chấm điểm tương đồng (Matching), gọi dịch vụ AI hỗ trợ nhận dạng. |
| 12 | `VerificationController` | `/api/v1/verifications` | Quy trình thẩm tra, gửi kết luận (`conclude`), phê duyệt (`approve`), lịch sử xác minh. |
| 13 | `HandoverController` | `/api/v1/handovers` | Quản lý hồ sơ & biên bản bàn giao thi thể cho thân nhân. |
| 14 | `CaseHistoryController` | `/api/v1/case-history` | Dòng thời gian (`timeline`) xử lý tổng thể của vụ việc. |
| 15 | `NotificationController` | `/api/v1/notifications` | Thông báo tự động cho người dùng và cán bộ. |
| 16 | `ReportController` | `/api/v1/reports` | Thống kê Dashboard và xuất báo cáo tổng hợp (`export/summary`). |
| 17 | `AuditLogController` | `/api/v1/audit-logs` | Nhật ký hệ thống, lịch sử đăng nhập (`login-history`), bộ lọc kiểm toán. |

---

#### B. Backend Image / AI Gateway API — `DeathManagement.ImageApi` (.NET 10)
- **Thư mục mã nguồn:** `backend/src/DeathManagement.ImageApi`
- **Địa chỉ mặc định:** `http://localhost:5001` (trong Docker Compose ánh xạ ra cổng `5000`).
- **Vai trò:** Làm lớp cổng bảo mật (Gateway) đứng trước `ai-service`. Kiểm tra JWT Token (dùng chung `Jwt:Key` với `DeathManagement.API`) và kiểm tra quyền `AI_RESULT:VIEW` / `AI_RESULT:CONFIRM` trước khi chuyển tiếp yêu cầu sang `ai-service`.
- **Các Endpoint:**
  - `GET /health` — Kiểm tra trạng thái hoạt động của gateway.
  - `POST /api/v1/identification/images` — Gửi ảnh lên AI Service để phân tích/OCR và lưu kết quả.
  - `GET /api/v1/identification/images` — Lấy lịch sử các lần phân tích ảnh AI.
  - `GET /api/v1/identification/images/{requestId}` — Xem chi tiết kết quả phân tích AI.
  - `GET /api/v1/identification/images/{requestId}/image` — Lấy lại ảnh gốc của lượt phân tích.
  - `POST /api/v1/identification/images/{requestId}/review` — Cán bộ đánh giá/duyệt kết quả AI (yêu cầu quyền `AI_RESULT:CONFIRM`).

---

#### C. AI Service — `ai-service` (Python FastAPI)
- **Thư mục mã nguồn:** `ai-service`
- **Địa chỉ mặc định:** `http://localhost:8000` (Swagger UI tự động tại `http://localhost:8000/docs`).
- **Vai trò:** Microservice xử lý thị giác máy tính, OCR tiếng Việt, phát hiện đối tượng, trích xuất vector khuôn mặt/hình ảnh và tra cứu địa chỉ.
- **Các Endpoint:**

| Nhóm | Method & Endpoint | Giải thích | Engine / Mô hình sử dụng |
| :--- | :--- | :--- | :--- |
| **System** | `GET /health` | Kiểm tra service còn sống. | FastAPI |
| **OCR** | `POST /api/v1/ocr/license-plate` | Nhận diện và chuẩn hóa biển số xe Việt Nam (1 dòng / 2 dòng). | RapidOCR (ONNX, mặc định) hoặc PaddleOCR |
| **OCR** | `POST /api/v1/ocr/document` | Bóc tách thông tin giấy tờ tùy thân (CCCD/CMND/GPLX: số CCCD, họ tên, ngày sinh, quê quán, nơi cư trú...). | Kiến trúc lai: RapidOCR (Detection) + VietOCR (`vgg_transformer` Recognition) |
| **Image** | `POST /api/v1/image/analyze` | Phát hiện người, phương tiện và ước lượng màu áo/quần/màu xe. | YOLOv8n (`yolov8n.pt` - Ultralytics) + OpenCV HSV |
| **Face / Embedding** | `POST /api/v1/face/embedding` | Phát hiện khuôn mặt & trích xuất vector đặc trưng 512 chiều (kèm Base64 lưu `VARBINARY` SQL Server). | OpenCV HaarCascade + Hybrid 512d offline (tùy chọn `open_clip` ViT-B-32) |
| **Face / Embedding** | `POST /api/v1/face/compare` | So sánh độ tương đồng trực tiếp giữa 2 ảnh (thi thể vs người mất tích). | Cosine Similarity trên vector 512d |
| **Face / Embedding** | `POST /api/v1/face/compare-vectors` | So sánh trực tiếp 2 vector hoặc chuỗi Base64 đã lưu trong CSDL. | NumPy Cosine Similarity |
| **Location** | `POST /api/v1/location/search` | Chuẩn hóa địa chỉ và tra cứu danh sách địa điểm gợi ý (tọa độ, link OSM). | OpenStreetMap Nominatim API |
| **Location** | `POST /api/v1/location/from-document` | OCR ảnh giấy tờ → lấy nơi cư trú/quê quán → tự động tra cứu tọa độ gợi ý. | Document OCR + Nominatim API |
| **AI Results** | `POST /v1/results`, `GET /v1/results`, `GET /v1/results/{id}`, `GET /v1/results/{id}/image`, `POST /v1/results/{id}/review` | Lưu trữ, truy vấn lịch sử, xem ảnh và duyệt kết quả phân tích AI (được `DeathManagement.ImageApi` gọi sang). | Lưu file nội bộ trong `AI_DATA_DIR` |

---

### 3.2. Các API công khai bên ngoài (Không cần cài đặt, không cần API Key)

1. **OpenStreetMap Nominatim API** (`https://nominatim.openstreetmap.org`)
   - **Dùng ở đâu:**
     - `ai-service/app/services/geocoding_provider.py` (tra cứu địa điểm từ địa chỉ/CCCD).
     - `backend/src/DeathManagement.API/Helpers/GpsLocationHelper.cs` (Forward & Reverse Geocoding cho WinForms).
     - `frontend/src/pages/ReportIncident.tsx` (Reverse Geocoding từ tọa độ GPS trên trình duyệt).
   - **Chính sách sử dụng miễn phí:** Giới hạn tối đa **1 request/giây**, bắt buộc có `User-Agent` định danh kèm liên hệ (cấu hình qua biến `AI_GEOCODER_USER_AGENT` trong `.env` của `ai-service`), không gửi thông tin cá nhân nhạy cảm.
2. **ipwho.is Geolocation API** (`https://ipwho.is/`)
   - **Dùng ở đâu:** `backend/src/DeathManagement.API/Helpers/GpsLocationHelper.cs`.
   - **Chức năng:** Lấy tọa độ ước lượng theo địa chỉ IP khi máy Windows tắt dịch vụ Windows Location Service. Nếu không có mạng, app tự bỏ qua không gây lỗi.
3. **Google Maps & OpenStreetMap Web/Embed**
   - **Dùng ở đâu:** `FrmChiTietTinBao.cs`, `FrmGpsPicker.cs`, `FrmKetQuaAI.cs`, `IncidentDetailPage.tsx`.
   - **Chức năng:** Mở link bản đồ hoặc nhúng iframe xem vị trí hiện trường/địa điểm, không cần đăng ký Google Cloud API Key.

---

## 4. Yêu cầu phần mềm nền cần cài trước (Prerequisites)

Mỗi thành viên cần cài đặt sẵn các công cụ sau trên máy Windows:

1. **.NET 10 SDK** (`net10.0` và `net10.0-windows`): Tải từ [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/10.0).
2. **SQL Server 2022 / SQL Server Express** (instance mặc định `localhost\SQLEXPRESS`) + công cụ dòng lệnh **`sqlcmd`** (hoặc chạy SQL Server qua Docker).
3. **Python 3.10 – 3.13** (khuyến nghị **Python 3.12 64-bit** trên Windows, nhớ tick *Add Python to PATH* khi cài).
4. **Node.js LTS** (khuyến nghị v20 hoặc v22, kèm `npm`) để chạy Frontend React + Vite.
5. *(Tùy chọn)* **Docker Desktop** nếu muốn chạy bằng `docker-compose.yml`.

---

## 5. Hướng dẫn cài đặt từng bước (Chạy cục bộ trên Windows)

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server (`QL_XACMINHTHITHE`)

Mở PowerShell tại thư mục `database` và chạy script tự động:

```powershell
cd database
powershell -ExecutionPolicy Bypass -File .\setup.ps1 -CreateDatabase -IncludeTestData -RunTests
```

> Nếu máy bạn dùng instance SQL Server khác `localhost\SQLEXPRESS` hoặc đăng nhập bằng tài khoản `sa`, hãy kiểm tra tham số trong `database/setup.ps1` và cập nhật chuỗi kết nối tương ứng ở Bước 3.

---

### Bước 2: Cài đặt & chạy AI Service (`ai-service` — cổng `8000`)

Mở PowerShell tại thư mục gốc của dự án:

```powershell
cd ai-service

# 1. Tạo và kích hoạt môi trường ảo Python
python -m venv .venv
.\.venv\Scripts\Activate.ps1

# 2. Nâng cấp pip và cài toàn bộ thư viện bắt buộc (~1 GB lần đầu do PyTorch CPU)
python -m pip install --upgrade pip
pip install -r requirements.txt

# 3. Tạo file cấu hình .env từ file mẫu
Copy-Item env.example .env
```

**Kiểm tra / Tải trọng số mô hình AI:**
- **RapidOCR:** Trọng số đi kèm sẵn trong gói `rapidocr`.
- **VietOCR:** Tự động tải trọng số `vgg_transformer` (~80 MB) ở lần gọi đầu tiên (cần Internet lần đầu).
- **YOLOv8n (`yolov8n.pt`):** Kiểm tra xem file `ai-service/app/models/image_model/yolov8n.pt` đã có chưa. Nếu chưa có, tải về bằng lệnh:

```powershell
New-Item -ItemType Directory -Force -Path app\models\image_model | Out-Null
curl.exe -L -o app\models\image_model\yolov8n.pt https://github.com/ultralytics/assets/releases/download/v8.3.0/yolov8n.pt
```

**Cấu hình khuyên dùng trong `ai-service/.env`:**

```env
AI_LOG_LEVEL=INFO
AI_OCR_ENGINE=vietocr
AI_REQUEST_TIMEOUT_S=60
AI_PRELOAD_MODELS=true
AI_GEOCODER_ENABLED=true
AI_GEOCODER_USER_AGENT=DeathManagement-AI-Service/1.0 (lien-he: nhom-lttq@example.com)
```

**Khởi chạy AI Service:**

```powershell
uvicorn main:app --host 0.0.0.0 --port 8000
```

- Kiểm tra sống: `http://localhost:8000/health`
- Xem tài liệu & thử API trực tiếp (Swagger UI): `http://localhost:8000/docs`

> **Tùy chọn nâng cao (không bắt buộc cài nếu không cần):**
> - **Dùng PaddleOCR thay RapidOCR/VietOCR:** Tạo venv riêng (Python 3.12), cài `pip install -r requirements.txt` rồi `pip install -r requirements-paddle.txt`, sau đó đặt `AI_OCR_ENGINE=paddle` và `AI_REQUEST_TIMEOUT_S=120`.
> - **Dùng mô hình CLIP thật cho Face/Image Embedding** (mặc định đang chạy Hybrid 512d 100% offline rất nhanh): cài thêm `pip install open-clip-torch` (cần Internet lần đầu để tải `ViT-B-32`).

---

### Bước 3: Cài đặt & chạy Backend Core API (`DeathManagement.API` — cổng `5000`)

1. Mở thư mục `backend/src/DeathManagement.API`, tạo file `appsettings.local.json` (file này không đẩy lên git, dùng để ghi đè cấu hình riêng cho máy cá nhân):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=QL_XACMINHTHITHE;Integrated Security=True;TrustServerCertificate=True;"
  },
  "Storage": {
    "RootPath": "D:\\DeathManagementStorage",
    "EncryptionKey": "ThayBangChuoiKhoaMaHoaAnhRiengCuaBan32Bytes!"
  },
  "Jwt": {
    "Key": "DeathManagement_Secret_Key_For_Jwt_Signing_Must_Be_At_Least_32_Bytes_Long!",
    "Issuer": "DeathManagement.API",
    "Audience": "DeathManagement.Client",
    "ExpireMinutes": 480
  },
  "AiService": {
    "BaseUrl": "http://localhost:8000",
    "TimeoutSeconds": 30
  }
}
```

> **Quan trọng:** Giá trị `Jwt:Key` phải dài tối thiểu **32 byte** và phải **trùng khớp 100%** với `Jwt:Key` của `DeathManagement.ImageApi`.

2. Cài gói NuGet và khởi chạy Web API trên cổng `5000`:

```powershell
cd backend\src\DeathManagement.API
dotnet restore
dotnet run -- --body-api --urls http://localhost:5000
```

*(Nếu muốn mở ứng dụng WinForms Desktop thay vì Web API, chỉ cần chạy `dotnet run` không có cờ `--body-api`.)*

---

### Bước 4: Cài đặt & chạy Backend Image / AI Gateway API (`DeathManagement.ImageApi` — cổng `5001`)

Mở một cửa sổ PowerShell mới:

```powershell
cd backend\src\DeathManagement.ImageApi
dotnet restore
dotnet run --urls http://localhost:5001
```

- Kiểm tra `appsettings.json` của `DeathManagement.ImageApi` để chắc chắn `Jwt:Key` khớp với Bước 3 và `AiService:BaseUrl` là `http://localhost:8000`.
- Kiểm tra sống: `http://localhost:5001/health` (trả về `{"status":"ok","service":"image-api"}`).

---

### Bước 5: Cài đặt & chạy Frontend Web (`frontend` — cổng `5173`)

Mở một cửa sổ PowerShell mới:

```powershell
cd frontend
npm install
npm run dev
```

- Mở trình duyệt truy cập: `http://localhost:5173`
- File `frontend/vite.config.ts` đã cấu hình sẵn proxy tự động:
  - `/api/v1/identification/images` → `http://localhost:5001` (`DeathManagement.ImageApi`)
  - `/api` → `http://localhost:5000` (`DeathManagement.API`)

---

## 6. Lệnh chạy nhanh hằng ngày (sau khi đã cài đặt xong)

Mở **4 cửa sổ PowerShell riêng** tại **thư mục gốc dự án**, chạy lần lượt:

```powershell
# Cửa sổ 1: Backend Core API (cổng 5000)
dotnet run --project backend/src/DeathManagement.API -- --body-api --urls http://localhost:5000

# Cửa sổ 2: AI Service - FastAPI (cổng 8000)
cd ai-service; .\.venv\Scripts\python.exe -m uvicorn main:app --host 127.0.0.1 --port 8000

# Cửa sổ 3: Backend Image / AI Gateway API (cổng 5001)
dotnet run --project backend/src/DeathManagement.ImageApi --urls http://localhost:5001

# Cửa sổ 4: Frontend Web - React + Vite (cổng 5173)
npm --prefix frontend run dev
```

> Dùng `.\.venv\Scripts\python.exe -m uvicorn` chạy thẳng từ venv nên không cần `Activate.ps1` trước. Có thể chạy `npm --prefix frontend run dev` mà không cần `cd frontend`.

---

## 7. Chạy nhanh bằng Docker Compose (Tùy chọn)

Nếu thành viên dùng Docker Desktop để dựng Database + AI Service + ImageApi + Frontend:

```powershell
$env:JWT_KEY = "DeathManagement_Secret_Key_For_Jwt_Signing_Must_Be_At_Least_32_Bytes_Long!"
docker compose up -d --build
```

> **Lưu ý:** Trong `docker-compose.yml` hiện tại, service `backend` build từ `DeathManagement.ImageApi` (cổng `5000`). Nếu chạy toàn bộ chức năng nghiệp vụ chính (17 Controllers), vẫn cần chạy `DeathManagement.API` trên Windows (vì project này target `net10.0-windows` có WinForms).

---

## 8. Checklist kiểm tra & Xử lý lỗi thường gặp

### Checklist sau khi cài xong
- [ ] `http://localhost:8000/health` → trả `{"status":"ok", ...}`
- [ ] `http://localhost:8000/docs` → mở được Swagger UI của AI Service
- [ ] `http://localhost:5001/health` → trả `{"status":"ok","service":"image-api"}`
- [ ] `http://localhost:5000/api/v1/auth/login` → phản hồi khi gọi từ Frontend / Postman
- [ ] `http://localhost:5173` → mở được giao diện Web và đăng nhập thành công

### Các lỗi hay gặp & cách khắc phục

| Lỗi gặp phải | Nguyên nhân | Cách xử lý |
| :--- | :--- | :--- |
| `401 Invalid token signature` khi gọi phân tích ảnh AI | `Jwt:Key` giữa `DeathManagement.API` và `DeathManagement.ImageApi` không khớp nhau. | Đặt cùng một chuỗi `Jwt:Key` (>= 32 ký tự) ở cả 2 file cấu hình rồi khởi động lại. |
| `503 MODEL_UNAVAILABLE` ở AI Service | Thiếu file trọng số `ai-service/app/models/image_model/yolov8n.pt` hoặc thiếu thư viện PaddleOCR. | Chạy lại lệnh `curl.exe` tải `yolov8n.pt` ở Bước 2. |
| `504 PROCESSING_TIMEOUT` khi OCR CCCD | Chạy VietOCR/PaddleOCR trên CPU mất nhiều thời gian hơn mặc định 20 giây. | Tăng `AI_REQUEST_TIMEOUT_S=60` (VietOCR) hoặc `120` (PaddleOCR) trong `ai-service/.env` và `AiService:TimeoutSeconds` trong Backend. |
| Lỗi `import cv2` trong Python | Xung đột giữa `opencv-python` và `opencv-python-headless`. | Chạy: `pip uninstall -y opencv-python opencv-python-headless opencv-contrib-python` rồi `pip install opencv-python-headless`. |
| Tra cứu địa điểm bị từ chối / chặn (403/429) | Chưa đổi `AI_GEOCODER_USER_AGENT` hoặc gửi quá 1 req/giây tới Nominatim. | Đặt `AI_GEOCODER_USER_AGENT` hợp lệ có thông tin liên hệ trong `ai-service/.env`. |
