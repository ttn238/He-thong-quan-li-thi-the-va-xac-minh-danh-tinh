# Sơ Đồ Lớp (Class Diagram) — Nghiệp Vụ Tin Báo, Khẩn Cấp & Quản Lý Hồ Sơ

```mermaid
classDiagram
    class IncidentController {
        +GetIncidentTypes() Task~ActionResult~
        +Submit(GuiTinBaoRequest) Task~ActionResult~
        +SubmitPublic(GuiTinBaoRequest) Task~ActionResult~
        +SubmitPublicWithImages(GuiTinBaoRequest, List~IFormFile~) Task~ActionResult~
        +SubmitEmergency(lat, lng, diaDiem, noiDung, sdt, files) Task~ActionResult~
        +Track(TrackIncidentRequest) Task~IActionResult~
        +GetList(IncidentFilterRequest) Task~ActionResult~
        +Process(id, ProcessIncidentRequest) Task~IActionResult~
    }

    class NearestAgencyHelper {
        +TryExtractCoordinates(string text) (double?, double?)
        +Resolve(double? lat, double? lng) NearestAgencyInfo
    }

    class TinBaoService {
        +GuiTinBaoAsync(GuiTinBaoRequest) Task~int~
        +GuiTinBaoCongKhaiAsync(GuiTinBaoRequest, string? ghiChu) Task~int~
        +LayDanhSachTinBaoAsync(IncidentFilterRequest) Task~IncidentPagedResultDto~
        +XuLyTinBaoAsync(int maTinBao, string? quyetDinh, string? phanHoi) Task
    }

    class GuiTinBaoRequest {
        +int MaLoaiTinBao
        +string TieuDe
        +string NoiDung
        +DateTime ThoiGianXayRa
        +string DiaDiem
        +string MucDoUuTien
        +bool AnDanh
        +Validate() List~string~
    }

    class GuiTinBaoResultDto {
        +int MaTinBao
        +string MaTin
        +string MucDoUuTien
        +int SoAnhDaTaiLen
        +string? CoQuanGanNhat
        +double? KhoangCachKm
        +string ThongBao
    }

    IncidentController --> TinBaoService : delegates
    IncidentController --> NearestAgencyHelper : routes GPS
    IncidentController ..> GuiTinBaoRequest : validates
    IncidentController ..> GuiTinBaoResultDto : returns
```
