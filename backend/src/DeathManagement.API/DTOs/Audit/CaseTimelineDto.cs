namespace DeathManagement.API.DTOs.Audit;

/// <summary>
/// Một sự kiện trong dòng thời gian xử lý vụ việc (Task 11.2 / QLTT-112).
/// </summary>
public sealed class CaseTimelineEventDto
{
    public DateTime ThoiGian { get; set; }
    public string GiaiDoan { get; set; } = string.Empty; // TinBao | HoSoThiThe | LuuTru | DoiSanh | XacMinh | PheDuyet | BanGiao | NhatKy
    public string TieuDe { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    public string? TrangThai { get; set; }
    public string? NguoiThucHien { get; set; }
    public string? DoiTuong { get; set; }
    public string MauSac { get; set; } = "#2563eb";
}

/// <summary>
/// Kết quả tổng hợp dòng thời gian xử lý vụ việc từ lúc phát hiện đến lúc bàn giao.
/// </summary>
public sealed class CaseTimelineResponseDto
{
    public long? MaHoSoThiThe { get; set; }
    public long? MaTinBao { get; set; }
    public string? MaTin { get; set; }
    public string? TrangThaiHienTai { get; set; }
    public int TongSuKien => SuKien.Count;
    public List<CaseTimelineEventDto> SuKien { get; set; } = [];
}
