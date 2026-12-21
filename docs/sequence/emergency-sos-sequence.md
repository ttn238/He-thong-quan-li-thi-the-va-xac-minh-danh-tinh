# Sơ Đồ Tuần Tự (Sequence Diagram) — Báo Khẩn Cấp 1-Chạm & Định Tuyến Cơ Quan Gần Nhất

```mermaid
sequenceDiagram
    autonumber
    actor Guest as Khách vãng lai (Không đăng nhập)
    participant Web as Web Cổng Công dân (EmergencySosButton)
    participant Geo as Browser Geolocation / Camera
    participant API as IncidentController (/incidents/emergency)
    participant Router as NearestAgencyHelper
    participant DB as SQL Server (TinBao, TepTinBao)

    Guest->>Web: Bấm nút "KHẨN CẤP (GPS + CAMERA)"
    Web->>Geo: getCurrentPosition(enableHighAccuracy: true)
    Geo-->>Web: Trả về tọa độ (lat, lng)
    opt Chụp ảnh tại chỗ
        Guest->>Geo: Chụp ảnh qua Camera (capture="environment")
        Geo-->>Web: File ảnh hiện trường
    end
    opt Gọi khẩn cấp trực tiếp
        Guest->>Web: Bấm GỌI 113 / GỌI 115 (tel:113 / tel:115)
    end
    Guest->>Web: Bấm "GỬI TIN KHẨN CẤP NGAY"
    Web->>API: POST /api/v1/incidents/emergency (FormData: lat, lng, files)
    API->>Router: Resolve(lat, lng)
    Router-->>API: NearestAgencyInfo (TenCoQuan, KhoangCachKm, SoDienThoai)
    API->>DB: INSERT TinBao (MucDoUuTien='KhanCap', GhiChuXuLy=routingNote)
    DB-->>API: MaTinBao (TBxxxxxx)
    opt Có ảnh đính kèm
        API->>DB: INSERT TepTinBao (MaTinBao, DuongDan, MaNguoiTaiLen=NULL)
    end
    API-->>Web: 201 Created { MaTin, CoQuanGanNhat, KhoangCachKm, ThongBao }
    Web-->>Guest: Hiển thị mã tra cứu TBxxxxxx & nút theo dõi tiến trình
```
