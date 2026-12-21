# Từ tin báo khẩn đến bàn giao

Dùng hồ sơ thử trên cơ sở dữ liệu đã cập nhật V004. Ghi lại mã tin báo, mã hồ sơ và mã biên bản để tìm lại sau khi chuyển tài khoản. Mỗi người chỉ thực hiện các bước được phân quyền.

1. Mở **Tin báo khẩn cấp**, chọn tin và kiểm tra địa điểm, người báo, ảnh đính kèm. Nếu thiếu thông tin, chọn **Yêu cầu bổ sung**.
2. Chọn **Tiếp nhận**. Khi đủ điều kiện, chọn **Lập hồ sơ thi thể**, kiểm tra thông tin rồi lưu. Tìm lại hồ sơ trong **Thi thể**.
3. Mở **Vị trí lưu trữ** và chọn **Xếp thi thể vào ngăn**. Đối chiếu mã hồ sơ, khu, tủ và ngăn trống trước khi xác nhận. Kiểm tra lại vị trí sau khi lưu.
4. Mở **Đối chiếu - Xác minh**, tìm mã hồ sơ và chọn hồ sơ người mất tích để so sánh. Khi so ảnh, chọn đủ hai ảnh. Điểm AI chỉ là gợi ý, cần đối chiếu bằng chứng trước khi kết luận.
5. Ghi nhận bằng chứng và kết luận. Nếu khớp, chọn **Trình duyệt kết luận khớp**. Người có quyền duyệt dùng tài khoản khác để kiểm tra và phê duyệt. Nếu không khớp, quay lại tìm ứng viên khác.
6. Trong **Bàn giao thi thể**, chọn hồ sơ đủ điều kiện, kiểm tra người nhận và chọn **Lập biên bản bàn giao**. Tìm biên bản trong thẻ thứ hai. Thực hiện lần lượt **Kiểm tra hồ sơ**, **Giao thi thể**, **Xác nhận hoàn tất** và **Đóng hồ sơ thi thể** theo thực tế.

Khi nút bị khóa, giữ con trỏ trên nút để xem lý do. Kiểm tra **Thông báo của tôi** sau khi chuyển bước.

## Kiểm tra trước nghiệm thu

- Chạy `dotnet test tests/backend/DeathManagement.Tests --filter FullyQualifiedName~WinFormsLayoutTests` trên màn hình đặt tỷ lệ 125%. Đặt biến môi trường `LAYOUT_DPI=96` cho lần chạy riêng ở 100%. Kiểm tra DPI cửa sổ trong nhật ký chi tiết.
- Trên cả 1280×720 và 1366×768, kiểm tra cửa sổ độc lập và bên trong trang chính. Thử thu nhỏ, phóng to, chuyển thẻ và cuộn tới hàng nút cuối. Kiểm tra với dữ liệu dài và danh sách trống.
- Tại từng hộp xác nhận, chọn **Không** trước và kiểm tra dữ liệu không đổi. Kiểm tra lý do khóa khi chưa chọn dòng, sai trạng thái và thiếu quyền. Người lập kết luận không được tự duyệt.
- Để một người mới đi hết sáu bước với các tài khoản thử phù hợp. Ghi lại mã hồ sơ và bước gặp khó khăn. Kiểm thử bố cục tự động không tải dữ liệu nghiệp vụ và không thay thế bước này.
