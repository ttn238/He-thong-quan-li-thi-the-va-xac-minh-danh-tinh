namespace DeathManagement.API.DTOs.TinBao;

public sealed class TrackIncidentRequest
{
    public string? MaTin { get; set; }
    public string? SoDienThoai { get; set; }
}

public sealed class ProcessIncidentRequest
{
    public string? TrangThai { get; set; }
    public string? PhanHoiNguoiBao { get; set; }
}

public sealed class IncidentTrackingRow
{
    public string MaTin { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string TenLoaiTinBao { get; set; } = string.Empty;
    public DateTime NgayTiepNhan { get; set; }
    public DateTime NgayCapNhat { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? PhanHoiNguoiBao { get; set; }
}

public sealed class IncidentTrackingDto
{
    public string MaTin { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string TenLoaiTinBao { get; set; } = string.Empty;
    public DateTime NgayTiepNhan { get; set; }
    public DateTime NgayCapNhat { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string NhanTrangThai { get; set; } = string.Empty;
    public string? PhanHoiNguoiBao { get; set; }
    public List<IncidentTrackingHistoryDto> LichSu { get; set; } = [];
}

public sealed record IncidentTrackingHistoryDto(
    DateTime ThoiGian,
    string TrangThai,
    string NhanTrangThai,
    string? TuTrangThai);

public sealed class AuditHistoryRow
{
    public DateTime ThoiGian { get; set; }
    public string HanhDong { get; set; } = string.Empty;
    public string? DoiTuongTacDong { get; set; }
}
