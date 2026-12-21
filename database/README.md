# Cơ sở dữ liệu — Hệ thống Quản lý Thi thể & Xác minh Danh tính (`QL_XACMINHTHITHE`)

Thư mục này là **nguồn chuẩn duy nhất (Single Source of Truth)** cho toàn bộ script SQL Server của hệ thống.

## Cấu trúc thư mục

```text
database/
├── README.md                      # Tài liệu hướng dẫn này
├── setup.ps1                      # Script chạy tự động bằng PowerShell + sqlcmd
├── schema/                        # 1. Cấu trúc DDL nền (chạy khi dựng mới DB)
│   ├── 01_create_database.sql
│   ├── 02_create_tables.sql
│   ├── 03_constraints.sql
│   ├── 04_indexes.sql
│   ├── 05_views.sql
│   ├── 06_procedures.sql
│   ├── 07_functions.sql
│   └── 08_triggers.sql
├── migrations/                    # 2. Bản vá / nâng cấp schema theo phiên bản
│   ├── V001__incident_tracking.sql
│   ├── V002__matching_threshold.sql
│   ├── V003__citizen_registry.sql
│   └── V004__emergency_routing_and_dvi.sql
├── seeds/                         # 3. Dữ liệu khởi tạo & dữ liệu test
│   ├── 01_core_seed.sql           # Vai trò, quyền, tham số, tài khoản mẫu chuẩn
│   ├── 02_full_test_data.sql      # Dữ liệu mẫu đầy đủ cho 27 bảng nền (Dev/Test)
│   ├── 03_citizens_batch_01.sql   # Kho công dân CCCD đợt 1
│   ├── 04_citizens_batch_02.sql   # Kho công dân CCCD đợt 2
│   ├── 05_citizen_registry_seed.sql
│   ├── 06_citizens_23_to_50_and_fill_images.sql
│   └── 07_rich_cases_and_workflows.sql
└── tests/                         # 4. Kiểm thử cấu trúc, view, function, trigger
    └── verify_database.sql
```

## Hướng dẫn sử dụng nhanh

### 1. Dựng mới hoàn toàn cho môi trường Dev / Test
```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1 -CreateDatabase -IncludeTestData -RunTests
```

### 2. Dựng mới cho môi trường triển khai thật (không nạp dữ liệu test)
```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1 -CreateDatabase
```

### 3. Cập nhật migration + kiểm tra DB đang có sẵn
```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1 -IncludeTestData -RunTests
```

> Lưu ý: `setup.ps1` tự động truyền cờ `-C -I -b` cho `sqlcmd` (`TrustServerCertificate`, `QUOTED_IDENTIFIER ON`, dừng ngay khi có lỗi).

## Quy mô schema hiện tại

| Đối tượng | Số lượng |
|---|---:|
| Bảng (`BASE TABLE`) | **30** *(27 nền + `HoSoCongDan` + `CoQuanTiepNhan` + `HoSoDVI`)* |
| View | **6** |
| Stored Procedure | **22** |
| Function | **12** |
| Trigger | **25** *(13 nghiệp vụ/bảo vệ + 12 audit tự động)* |
| Index tường minh | **42** |

Chi tiết ERD, từ điển dữ liệu 30 bảng, ma trận ràng buộc và danh mục SP/Function/Trigger xem tại mục **3.5. Thiết kế cơ sở dữ liệu** trong báo cáo đồ án (`BAO_CAO_DO_AN_LTTQ_CHUAN_UTC2`).

## Tóm tắt các migration (`database/migrations/`)

| Phiên bản | Tệp | Nội dung chính |
|---|---|---|
| `V001` | `V001__incident_tracking.sql` | Thêm `TinBao.PhanHoiNguoiBao`, cập nhật `sp_XuLyTinBao` cho tra cứu tiến trình tin báo |
| `V002` | `V002__matching_threshold.sql` | Cập nhật `sp_ChayDoiSanh` không trả cặp có điểm mới dưới ngưỡng `@DiemToiThieu` |
| `V003` | `V003__citizen_registry.sql` | Tạo bảng `HoSoCongDan` (50 hồ sơ giả lập) kèm 2 chỉ mục tra cứu |
| `V004` | `V004__emergency_routing_and_dvi.sql` | Tạo `CoQuanTiepNhan` (tọa độ GPS + 6 đơn vị mẫu), gắn `TinBao.MaCoQuanTiepNhan`, tạo `HoSoDVI` (ADN, vân tay, nha khoa — `G1/G2`) |

## Lưu ý khi dev & kiểm thử

- **Dữ liệu mô phỏng (`HoSoCongDan`):** 50 hồ sơ công dân seed sẵn là dữ liệu giả lập kèm ảnh chân dung AI sinh, **không kết nối CSDL Quốc gia về dân cư**.
- **Tài khoản mẫu (`01_core_seed.sql`):** dùng hash SHA-256 giữ chỗ cho môi trường dev/test; khi đăng ký/đổi mật khẩu qua ứng dụng sẽ băm bằng BCrypt/Argon2.
- **Ràng buộc an toàn ở tầng DB:** `NhatKyHeThong` chỉ cho phép thêm mới (`append-only`, trigger chặn `UPDATE`/`DELETE`); bảng `ThamSoHeThong` bắt buộc tổng trọng số `MATCH_W_* = 100`; ảnh gắn `HoSoThiThe` luôn bị ép `LaNhayCam = 1`.
