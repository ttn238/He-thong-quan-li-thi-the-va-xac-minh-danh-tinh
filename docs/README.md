# Tài Liệu Thiết Kế Hệ Thống (System Documentation)

## 1. Mục lục tài liệu

```text
docs/
├── README.md                   # Mục lục tổng quan tài liệu thiết kế
├── requirements/               # Đặc tả yêu cầu hệ thống
│   ├── functional-requirements.md
│   └── non-functional-requirements.md
├── use-case/                   # Đặc tả chi tiết các ca sử dụng chính (UC01 - UC07)
│   ├── UC01-login.md
│   ├── UC02-manage-user.md
│   ├── UC03-report-missing-person.md
│   ├── UC04-manage-body.md
│   ├── UC05-identification.md
│   ├── UC06-verification.md
│   └── UC07-handover.md
├── activity/                   # Sơ đồ hoạt động (Activity Diagrams)
│   └── emergency-and-citizen-flow.md
├── sequence/                   # Sơ đồ tuần tự (Sequence Diagrams)
│   └── emergency-sos-sequence.md
├── class-diagram/              # Sơ đồ lớp (Class Diagrams)
│   └── domain-and-api-classes.md
├── database/                   # Sơ đồ quan hệ thực thể (ERD 30 bảng) & Thiết kế CSDL
│   ├── README.md               # Hướng dẫn cấu trúc và xuất ảnh ERD từ draw.io
│   ├── 3.3-thiet-ke-account-permission.md
│   ├── xml/                    # File nguồn draw.io (.drawio.xml) cho ERD 30 bảng
│   └── diagram/                # Ảnh sơ đồ ERD xuất từ draw.io (PNG/SVG)
├── architecture/               # Kiến trúc tổng thể, đa tầng & Microservice AI
│   └── system-architecture.md
├── api/                        # Tài liệu API Endpoints
│   └── api-documentation.md
├── deployment/                 # Đánh giá tính khả thi và phương án triển khai
│   └── 13.2-deployment-feasibility.md
├── management/                 # Checklist kiểm thử, thống nhất nghiệp vụ, quản lý Jira
└── reports/                    # Báo cáo chuyên sâu từng phân hệ (AI, phân quyền, kiểm thử, báo cáo đồ án)
```

## 2. Tiêu chuẩn tuân thủ
- Mọi mô hình thiết kế và luồng xử lý phải tuân thủ nguyên tắc: **AI chỉ đóng vai trò gợi ý tham khảo, cán bộ có thẩm quyền ra quyết định chính thức kèm chuẩn định danh DVI (ADN, vân tay, nha khoa)**.
- Bảo mật dữ liệu nhạy cảm (hình ảnh tử thi luôn gắn cờ `LaNhayCam = 1`, nhật ký `NhatKyHeThong` chỉ thêm mới).
- Ghi nhận trung thực bảng `HoSoCongDan` (50 hồ sơ) là dữ liệu mẫu giả lập phục vụ đồ án, không kết nối CSDL Quốc gia về dân cư.
