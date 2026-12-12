using IdentificationEntity = DeathManagement.API.Entities.Identification;

namespace DeathManagement.API.DTOs.Identification;

/// <summary>
/// DTO ánh xạ đầy đủ các cột từ view dbo.v_DoiSanhChiTiet phục vụ danh sách ứng viên đối sánh (Task 9.3 / QLTT-87).
/// </summary>
public sealed class CandidateDetailDto
{
    public long MaDoiSanh { get; set; }
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string HoTenNguoiMatTich { get; set; } = string.Empty;
    public decimal? DiemDoiSanh { get; set; }
    public string? MucDoPhuHop { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? TieuChi { get; set; }
    public DateTime ThoiGianYeuCau { get; set; }
    public string NguoiYeuCau { get; set; } = string.Empty;

    public string NhanMucDoPhuHop => IdentificationEntity.GetLevelLabel(MucDoPhuHop);
    public string NhanTrangThai => IdentificationEntity.GetStatusLabel(TrangThai);
}
