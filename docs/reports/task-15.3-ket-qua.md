# Kết quả sửa và kiểm tra task 15.3

## Phạm vi

Rà soát 36 lớp form Frm*, bao gồm FrmThongBao sau khi ghép task 15.2. Các thay đổi nằm trên nhánh B-Khoa ở máy phát triển.

## Các nhóm lỗi đã sửa

| Nhóm | Thay đổi |
| --- | --- |
| Bố cục | Sửa kích thước thanh nút, bố trí xuống dòng và vùng cuộn khi cửa sổ nhỏ |
| Khung bao ngoài | Sửa hàng ảnh ở màn đối sánh và thanh thao tác quản lý tài khoản bị panel cắt dù bản thân nút vẫn nằm trong hàng |
| Nút bị khóa | Thêm lý do về quyền, trạng thái, lựa chọn dòng, phân trang và quá trình tải hoặc lưu |
| Thông báo | Chặn bấm lặp và thao tác đồng thời, bắt lỗi gọi API, khôi phục nút sau khi hoàn tất |
| Hộp thoại phụ | Áp dụng bố cục thích nghi và tooltip cho hộp sửa đặc điểm, đồ vật, xếp ngăn, điều chuyển, đăng ký, phóng ảnh và mở lại hồ sơ |
| Thao tác quan trọng | Thêm hoặc giữ xác nhận khi kết luận, duyệt, từ chối, chuyển tuyến, xếp ngăn, bàn giao, hủy và mở lại hồ sơ |
| Bàn giao | Đồng bộ nút với trạng thái thực tế và quyền từng bước, lấy bản ghi đang chọn qua Tag để tránh nhầm sau khi sắp xếp bảng |
| Xác minh | Tách quyền người kết luận và người duyệt, chặn tự duyệt, yêu cầu nhận xét khi kết luận không khớp |
| AI | Gắn nhãn gợi ý, yêu cầu đủ hai ảnh trước khi so sánh, bỏ thông báo lưu thành công khi chưa có thao tác lưu |

## Lỗi môi trường đã xác định và xử lý

- API và WinForms đã có khóa JWT chung trong cấu hình cục bộ được Git bỏ qua.
- Đã áp dụng V004 vào QL_XACMINHTHITHE, tạo bảng DVI và cơ quan tiếp nhận cùng các thành phần của migration.
- Hai migration V001 và V002 thiếu thiết lập QUOTED_IDENTIFIER và ANSI_NULLS trước khi tạo thủ tục. Đã sửa file nguồn và áp dụng lại vào database trên máy.
- Lỗi áp dụng gợi ý AI vào tin báo đi qua sp_XuLyTinBao thuộc nhóm lỗi SQL trên. Kiểm tra cập nhật ghi chú AI và đặc điểm thi thể trong giao dịch hoàn tác đã qua.
- Đã thêm cấu hình JWT cục bộ cho ImageApi. ImageApi ở cổng 5001 và AI ở cổng 8000 trả health thành công.

## Kết quả kiểm tra

| Kiểm tra | Kết quả |
| --- | --- |
| Toàn bộ bộ kiểm thử backend và WinForms | 346 kiểm thử qua |
| Bố cục 36 form ở DPI 125%, cửa sổ 1280×720 và 1366×768 có trừ vùng thanh tác vụ | Qua kiểm thử tự động |
| Bố cục ở DPI 100% với cùng kích thước | Qua kiểm thử tự động trong tiến trình riêng |
| Thu nhỏ cửa sổ và đổi thẻ | Có trong kiểm thử bố cục |
| Kiểm tra nút bị khung cha hoặc khung bao ngoài cắt, trùng nút và trùng bảng | Có trong kiểm thử bố cục |
| Nút bàn giao theo trạng thái và trường hợp thiếu quyền | Qua |
| Chặn bấm lặp và phục hồi nút trên màn thông báo | Qua |
| Luồng SQL từ tin khẩn, tiếp nhận, lập hồ sơ, lưu giữ, đối sánh, xác minh, duyệt đến bàn giao | Qua trên database phát triển |
| Đóng và mở lại hồ sơ có lý do | Qua trong cùng giao dịch thử |
| Áp dụng ghi chú và đặc điểm AI | Qua kiểm tra cập nhật SQL trong giao dịch thử |

Luồng SQL dùng các tài khoản mẫu canbo01, canbo02 và nhaxac01 để thực hiện các bước khác quyền. Toàn bộ hồ sơ thử được hoàn tác. SQL Server có thể tăng bộ đếm ID sau khi hoàn tác.

Script kiểm tra nằm ở tests/manual/winforms-15.3-workflow.sql. Hướng dẫn cho người mới nằm ở docs/reports/WinForms-huong-dan-va-kiem-thu.md.

## Giới hạn nghiệm thu

Kiểm thử bố cục dùng cửa sổ thử và dữ liệu mô phỏng. Kiểm tra luồng SQL xác nhận nghiệp vụ ở tầng cơ sở dữ liệu. Hai cách này chưa thay thế việc mở từng form với mọi trạng thái dữ liệu thực tế và kiểm tra tooltip bằng chuột.

Chưa có người dùng mới độc lập đi trọn luồng trên giao diện. Chưa thể đánh dấu điều kiện nghiệm thu người mới là hoàn thành. Chưa đánh giá chất lượng nhận diện AI hoặc gửi tin khẩn thật ra bên ngoài.

Các sửa đổi task 15.3 chưa được commit hoặc push.
