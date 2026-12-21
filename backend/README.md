# Backend - DeathManagement

## 1. Tổng quan
Phân hệ Backend được xây dựng trên nền tảng **.NET** theo kiến trúc tách lớp thành các project dùng chung lõi (`DeathManagement.Core`), áp dụng mô hình **Repository - Service Pattern** để xử lý nghiệp vụ, quản lý dữ liệu, phân quyền truy cập, xác thực và tích hợp với microservice AI.

## 2. Cấu trúc thư mục
```text
backend/
├── DeathManagement.slnx            # File solution (.slnx)
├── NuGet.Config
└── src/
    ├── DeathManagement.Core/       # Thư viện lõi dùng chung (Class Library)
    │   ├── Common/                 # Hằng số, dùng chung (RoleConstants, ...)
    │   ├── Configurations/         # Fluent API Entity configurations
    │   ├── Data/                   # DbContext và Seeding
    │   ├── DTOs/                   # Data Transfer Objects cho Request / Response
    │   ├── Entities/               # Data models / Database entities
    │   ├── Helpers/                # Validation, File, Image processing helpers
    │   ├── Migrations/             # EF Core migrations
    │   ├── Repositories/           # Tương tác cơ sở dữ liệu qua EF Core
    │   ├── Security/               # JWT, Password Hasher, RBAC Policies
    │   ├── Services/               # Xử lý business logic
    │   ├── AppRuntime.cs           # Cấu hình, DbContext factory, khởi tạo bảo mật dùng chung
    │   └── Session.cs              # Quản lý phiên đăng nhập WinForms
    │
    ├── DeathManagement.API/        # Web API chính (mặc định http://localhost:5000)
    │   ├── Controllers/            # API Endpoints tiếp nhận request
    │   ├── Middleware/             # Exception Handling, Request Logging
    │   ├── Properties/             # launchSettings.json (profile Web API (--body-api))
    │   ├── BodyApiHost.cs
    │   ├── Program.cs
    │   └── appsettings*.json
    │
    ├── DeathManagement.ImageApi/   # Web API xử lý ảnh & gọi AI (mặc định http://localhost:5001)
    │   ├── Controllers/
    │   ├── Properties/             # launchSettings.json
    │   ├── AiServiceClient.cs
    │   ├── Dockerfile
    │   ├── Program.cs
    │   └── appsettings*.json
    │
    └── DeathManagement.WinForms/   # Ứng dụng Desktop WinForms
        ├── Forms/                  # Các form giao diện
        ├── Program.cs
        └── appsettings.json        # ApiBaseUrl trỏ về http://localhost:5000

tests/
└── backend/
    └── DeathManagement.Tests/      # Unit tests cho backend
```

## 3. Hướng dẫn chạy nhanh
- **Cấu hình local:** Tạo file `appsettings.local.json` (đã có trong `.gitignore`) chứa `ConnectionStrings:DefaultConnection` và `Jwt:Key` tại các project cần kết nối DB trực tiếp (`DeathManagement.API` và nếu chạy cục bộ có gọi `NewDb()` thì thêm cả ở `DeathManagement.WinForms`).
- **Chạy từ Visual Studio:** Mở `backend/DeathManagement.slnx`, vào **Configure Startup Projects... → Multiple startup projects**:
  - `DeathManagement.API`: chọn profile `Web API (--body-api)` (`http://localhost:5000`).
  - `DeathManagement.WinForms`: ứng dụng desktop gọi về API cổng `5000`.
  - `DeathManagement.ImageApi`: bật thêm khi cần chạy/test các endpoint ảnh và AI (`http://localhost:5001`).
- **Chạy bằng CLI:**
  ```powershell
  dotnet run --project backend/src/DeathManagement.API -- --urls http://localhost:5000
  dotnet run --project backend/src/DeathManagement.ImageApi
  dotnet run --project backend/src/DeathManagement.WinForms
  dotnet test tests/backend/DeathManagement.Tests/DeathManagement.Tests.csproj
  ```

## 4. Các thực thể chính (Entities)
- `User`, `Role`: Tài khoản và phân quyền người dùng (Admin, Cán bộ xác minh, User).
- `MissingPerson`, `MissingPersonImage`: Hồ sơ người mất tích và hình ảnh đính kèm.
- `Body`, `BodyImage`: Hồ sơ thi thể chưa xác định và hình ảnh lưu trữ an toàn.
- `ObjectItem`: Đồ vật, tư trang, phương tiện thu thập tại hiện trường.
- `Identification`, `AIResult`: Quá trình đối chiếu và kết quả phân tích AI (Face, OCR, Matching score).
- `Verification`: Hồ sơ thẩm tra, phê duyệt xác nhận hoặc từ chối danh tính.
- `Handover`: Hồ sơ và biên bản bàn giao thi thể cho thân nhân.
- `Notification`: Quản lý thông báo người dùng và cán bộ.
- `AuditLog`: Nhật ký theo dõi hoạt động toàn hệ thống.

## 5. Nguyên tắc bảo mật & phân quyền
- **JWT Authentication:** Xác thực người dùng qua token, phân quyền chi tiết theo Role.
- **Dữ liệu nhạy cảm:** Hình ảnh thi thể (`BodyImage`) được bảo vệ nghiêm ngặt, chỉ cán bộ có thẩm quyền mới được truy cập tệp gốc.
- **Audit Logging:** Mọi hành vi cập nhật hồ sơ, kết luận xác minh và phê duyệt bàn giao đều được ghi vết tự động.
