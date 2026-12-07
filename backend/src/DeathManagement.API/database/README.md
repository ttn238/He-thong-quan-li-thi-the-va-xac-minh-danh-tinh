# Cơ Sở Dữ Liệu (Database Scripts)

## 1. Tổng quan
Hệ thống sử dụng SQL Server. Các tập lệnh SQL được phân chia tuần tự theo thứ tự thực thi từ 01 đến 11 để đảm bảo tính toàn vẹn dữ liệu.

## 2. Danh mục kịch bản SQL (01 - 11)
1. `01_create_database.sql`: Khởi tạo cơ sở dữ liệu và cấu hình collation/encoding UTF-8.
2. `02_create_tables.sql`: Định nghĩa các bảng chính:
   - `TaiKhoan`, `NguoiDung`, `CanBo`, `NguoiThan`
   - `HoSoNguoiMatTich`, `HoSoChuaXacDinh`, `HoSoNguoiDaXacDinh`, `VuViec`
   - `HinhAnh`, `KetQuaAI`, `AI_Matching`, `YeuCauXacNhan`, `ThongBao`, `NhatKyHeThong`
3. `03_constraints.sql`: Ràng buộc khóa ngoại (Foreign Keys), khóa duy nhất (Unique), kiểm tra logic (Check Constraints).
4. `04_indexes.sql`: Thiết lập chỉ mục (Indexes) trên các cột tìm kiếm thường xuyên (CCCD, Họ tên, Ngày mất tích, Khu vực, Trạng thái, Điểm matching).
5. `05_views.sql`: Khung nhìn phục vụ tra cứu tổng hợp và thống kê Dashboard.
6. `06_procedures.sql`: Thủ tục lưu trữ xử lý các luồng nghiệp vụ phức tạp.
7. `07_functions.sql`: Hàm tính toán tiện ích (tính tuổi, chuẩn hóa chuỗi, tính điểm trọng số cơ bản).
8. `08_triggers.sql`: Tự động ghi nhật ký hệ thống (`NhatKyHeThong`) khi có thay đổi trạng thái hồ sơ.
9. `09_seed_data.sql`: Dữ liệu mẫu (Tài khoản Admin mặc định, các vai trò, dữ liệu mẫu ban đầu phục vụ kiểm thử).

10. `10_incident_tracking.sql`: Nâng cấp cơ sở dữ liệu cho Task 10.4, tạo cột phản hồi công khai riêng và cập nhật thủ tục xử lý tin báo. Chạy sau các script 01–09; có thể chạy lặp lại an toàn trên CSDL đã có.
11. `11_matching_threshold.sql`: Cập nhật `sp_ChayDoiSanh` để tính lại điểm đang chờ, lọc đúng ngưỡng ở lần chạy hiện tại và không trả ứng viên đã loại. Chạy sau script 06 trên CSDL đã cài đặt trước đó; có thể chạy lặp lại an toàn.
