using BodyEntity = DeathManagement.API.Entities.Body;

namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Kết quả phân vị trí lưu trữ cho hồ sơ thi thể sau khi gọi sp_XepViTri (Task 7.4 — QLTT-70)
/// </summary>
public class AssignStorageLocationResultDto
{
    public long MaHoSoThiThe { get; set; }
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public int SucChua { get; set; }
    public string ViTriDayDu => $"{Khu} - {Tu} - {Ngan}";

    public string TrangThaiTruoc { get; set; } = string.Empty;
    public string TrangThaiSau { get; set; } = string.Empty;
    public string NhanTrangThaiTruoc => BodyEntity.GetStatusLabel(TrangThaiTruoc);
    public string NhanTrangThaiSau => BodyEntity.GetStatusLabel(TrangThaiSau);

    /// <summary>
    /// True nếu trigger trg_LichSuLuuTru_KiemTra đã tự động chuyển hồ sơ từ MoiTiepNhan sang DangLuuGiu
    /// </summary>
    public bool TuDongChuyenTrangThai =>
        string.Equals(TrangThaiTruoc, BodyEntity.StatusMoiTiepNhan, StringComparison.Ordinal) &&
        string.Equals(TrangThaiSau, BodyEntity.StatusDangLuuGiu, StringComparison.Ordinal);

    public DateTime ThoiGianXep { get; set; }
    public string ThongBao { get; set; } = string.Empty;
}
