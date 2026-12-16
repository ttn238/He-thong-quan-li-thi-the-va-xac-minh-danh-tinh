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
│   └── V003__citizen_registry.sql
├── seeds/                         # 3. Dữ liệu khởi tạo & dữ liệu test
│   ├── 01_core_seed.sql           # Vai trò, quyền, tham số, tài khoản mẫu chuẩn
│   ├── 02_full_test_data.sql      # Dữ liệu mẫu đầy đủ cho 27 bảng (Dev/Test)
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
