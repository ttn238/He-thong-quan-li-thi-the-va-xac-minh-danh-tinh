namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Kết quả sau khi điều chuyển thi thể sang ngăn lưu trữ mới.
/// </summary>
public class MoveStorageResultDto
{
    public long MaHoSoThiThe { get; set; }
    public int? MaViTriCu { get; set; }
    public string ViTriCuHienThi { get; set; } = "Chưa xếp vị trí";
    public int MaViTriMoi { get; set; }
    public string ViTriMoiHienThi { get; set; } = string.Empty;
    public string LyDoDiChuyen { get; set; } = string.Empty;
    public DateTime ThoiGianDiChuyen { get; set; } = DateTime.Now;
    public string Message { get; set; } = string.Empty;
}
