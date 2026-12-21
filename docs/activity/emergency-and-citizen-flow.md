# Sơ Đồ Hoạt Động (Activity Diagram) — Khẩn Cấp 1-Chạm & Cổng Công Dân

```mermaid
flowchart TD
    Start([Khách vãng lai / Công dân mở Web]) --> Choice{Chọn hành động}

    Choice -->|Bấm nút KHẨN CẤP| SOS[Mở hộp thoại Khẩn cấp 1-chạm]
    SOS --> GPS[Tự động gọi Geolocation API lấy tọa độ GPS]
    SOS --> Call[Hiển thị nút gọi nhanh 113 / 115]
    GPS --> Cam[Mở Camera chụp ảnh hiện trường tại chỗ]
    Cam --> SendSOS[Gửi POST /api/v1/incidents/emergency]
    SendSOS --> Route[NearestAgencyHelper tính khoảng cách Haversine<br/>Định tuyến tới cơ quan gần nhất]
    Route --> SaveDB[(Lưu TinBao + TepTinBao<br/>MucDoUuTien = KhanCap)]
    SaveDB --> ShowCode[Trả về Mã tra cứu TBxxxxxx & Cơ quan tiếp nhận]

    Choice -->|Báo tin hiện trường| Form[Điền thông tin + GPS + Ảnh]
    Form --> CheckNet{Có kết nối mạng?}
    CheckNet -->|Có| PostPublic[POST /api/v1/incidents/public hoặc /with-images]
    CheckNet -->|Không| OfflineQ[(Lưu tạm IndexedDB<br/>Đồng bộ khi có mạng)]
    PostPublic --> ShowCode

    Choice -->|Tra cứu hồ sơ| Track[Nhập Mã tin TBxxxxxx hoặc SĐT]
    Track --> PostTrack[POST /api/v1/incidents/track]
    PostTrack --> Neutral[Hiển thị tiến trình & nhãn trung tính]
```
