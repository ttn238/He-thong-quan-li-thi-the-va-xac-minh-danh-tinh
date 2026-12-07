namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Kết quả tiếp nhận thi thể vào nhà tang lễ / kho lưu trữ (Task 7.9).
/// </summary>
public class ReceiveBodyResultDto
{
    public long MaHoSoThiThe { get; set; }
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public string ViTriHienThi { get; set; } = string.Empty;
    public string TrangThaiHoSo { get; set; } = string.Empty;
    public string NhanTrangThai { get; set; } = string.Empty;
    public DateTime ThoiGianTiepNhan { get; set; }
    public long NguoiTiepNhanId { get; set; }
    public string? GhiChu { get; set; }
    public bool DaTaoHoSoMoi { get; set; }
    public string Message { get; set; } = string.Empty;
}
