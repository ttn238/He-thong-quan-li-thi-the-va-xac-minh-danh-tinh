namespace DeathManagement.API.DTOs.Report;

/// <summary>
/// Dữ liệu bàn làm việc trung tâm cho Cán bộ Công an / Quản trị viên (Task 10.5).
/// 7 chỉ số thống kê đọc trực tiếp từ view dbo.v_BangDieuKhien.
/// </summary>
public class OfficerDashboardSummaryDto
{
    public int TinBaoChoTiepNhan { get; set; }
    public int ThiTheDangXuLy { get; set; }
    public int MatTichDangTim { get; set; }
    public int ThiTheDaXacDinh { get; set; }
    public int TongThiThe { get; set; }
    public int ViTriTrong { get; set; }
    public int XacMinhChoDuyet { get; set; }
    public DateTime ThoiGianCapNhat { get; set; } = DateTime.Now;
    public List<DashboardPendingTaskDto> CongViecCanXuLy { get; set; } = new();
}

/// <summary>
/// Một đầu việc ưu tiên cần xử lý ngay trên Dashboard công an.
/// </summary>
public class DashboardPendingTaskDto
{
    public string Loai { get; set; } = string.Empty; // "XAC_MINH" | "TIN_BAO" | "THI_THE"
    public string TieuDe { get; set; } = string.Empty;
    public string MoTa { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string MucDoUuTien { get; set; } = "BinhThuong";
    public DateTime ThoiGian { get; set; }
    public string TargetRoute { get; set; } = string.Empty;
}
