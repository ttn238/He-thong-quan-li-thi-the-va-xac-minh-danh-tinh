using VerificationEntity = DeathManagement.API.Entities.Verification;

namespace DeathManagement.API.DTOs.Verification;

/// <summary>
/// Thông tin chi tiết một phiên xác minh và kết quả phê duyệt đi kèm (Task 9.9 / QLTT-93).
/// </summary>
public sealed class VerificationDto
{
    public long MaXacMinh { get; set; }
    public long MaDoiSanh { get; set; }
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string HoTenNguoiMatTich { get; set; } = string.Empty;
    public decimal? DiemDoiSanh { get; set; }
    public string? MucDoPhuHop { get; set; }

    public string? PhuongPhap { get; set; }
    public DateTime ThoiGian { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string NhanTrangThai => VerificationEntity.GetStatusLabel(TrangThai);

    public string? KetQua { get; set; }
    public string NhanKetQua => VerificationEntity.GetResultLabel(KetQua);
    public string? NhanXet { get; set; }
    public decimal? MucDoChacChan { get; set; }
    public string? BangChung { get; set; }

    public long MaTaiKhoanThucHien { get; set; }
    public string NguoiThucHien { get; set; } = string.Empty;

    public long? MaPheDuyet { get; set; }
    public string? TrangThaiPheDuyet { get; set; }
    public string NhanTrangThaiPheDuyet => VerificationEntity.GetDecisionLabel(TrangThaiPheDuyet);
    public string? YKienPheDuyet { get; set; }
    public DateTime? ThoiGianPheDuyet { get; set; }
    public long? MaNguoiDuyet { get; set; }
    public string? NguoiDuyet { get; set; }
}
