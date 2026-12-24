# Tài Liệu & Sơ Đồ Cơ Sở Dữ Liệu (`QL_XACMINHTHITHE`)

Thư mục này lưu mã nguồn sơ đồ ERD (định dạng draw.io XML), ảnh sơ đồ sau khi xuất (PNG/SVG) và tài liệu thiết kế phân hệ CSDL cho báo cáo đồ án (mục **3.5. Thiết kế cơ sở dữ liệu**).

## Cấu trúc thư mục

```text
docs/database/
├── README.md                                  # Hướng dẫn sử dụng và xuất sơ đồ ERD
├── 3.3-thiet-ke-account-permission.md         # Thiết kế chi tiết phân hệ Tài khoản & Phân quyền (RBAC)
├── xml/                                       # File nguồn draw.io (.drawio.xml, nền trắng - chữ đen, Times New Roman)
│   ├── erd-01-phan-quyen-tin-bao.drawio.xml       # Nhóm 1: Phân quyền RBAC, Hệ thống, Tin báo & Định tuyến khẩn cấp (12 bảng)
│   ├── erd-02-thi-the-dvi-xac-minh.drawio.xml     # Nhóm 2: Thi thể, Chuẩn DVI, Lưu trữ, Mất tích, Đối sánh, Xác minh & Bàn giao (18 bảng)
│   └── erd-tong-the-30-bang.drawio.xml            # Sơ đồ tổng thể cả 30 bảng (dạng gọn chỉ hiện PK/FK)
└── diagram/                                   # Ảnh xuất từ draw.io (PNG nền trắng, chèn vào Google Docs / Word)
```

## Quy ước & Nguồn đối chiếu

- **30 bảng cơ sở** được đối chiếu trực tiếp từ script SQL thật tại `database/schema/02_create_tables.sql` (27 bảng nền), `database/migrations/V003__citizen_registry.sql` (`HoSoCongDan` - 50 hồ sơ giả lập) và `database/migrations/V004__emergency_routing_and_dvi.sql` (`CoQuanTiepNhan`, `HoSoDVI`).
- Phong cách trình bày **trắng đen** (`#FFFFFF` / `#000000`), font **Times New Roman**, ký pháp chân chim (Crow's Foot) thống nhất với chuẩn in báo cáo đồ án UTC2.
- Nếu muốn in rõ trên khổ A4, ưu tiên dùng cặp 2 ảnh tách cụm (`erd-01` + `erd-02`); file `erd-tong-the-30-bang.drawio.xml` dùng khi cần xem toàn bộ liên kết 30 bảng trên một khung hình.

## Hướng dẫn xuất ảnh từ draw.io vào `diagram/`

1. Mở [app.diagrams.net](https://app.diagrams.net/) (hoặc ứng dụng draw.io Desktop) → **File → Open from → Device** → chọn tệp trong `docs/database/xml/`.
2. Chỉnh nhẹ vị trí đường nối nếu cần (bố cục mặc định đã xếp không chồng chéo).
3. Chọn **File → Export as → PNG...** với cấu hình:
   - **Zoom:** `200%` (hoặc `300%` để chữ nét khi in A4)
   - **Border Width:** `10`
   - Bỏ chọn *Transparent Background* (giữ nền trắng `#FFFFFF`)
4. Lưu ảnh vào `docs/database/diagram/` theo đúng tên gốc (ví dụ `erd-01-phan-quyen-tin-bao.png`, `erd-02-thi-the-dvi-xac-minh.png`, `erd-tong-the-30-bang.png`) rồi chèn vào mục **3.5.1 (Hình 3.3)** trong báo cáo.
