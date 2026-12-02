namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Thông tin ngăn lưu trữ kèm tình trạng sức chứa (từ view v_TinhTrangViTri) phục vụ chọn ngăn khi phân vị trí (Task 7.4)
/// </summary>
public class AvailableStorageLocationDto
{
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public int SucChua { get; set; } = 1;
    public int DangChua { get; set; }
    public int ConTrong { get; set; }
    public string TrangThaiViTri { get; set; } = "Trong";

    public string ViTriDayDu => $"{Khu} - {Tu} - {Ngan}";
    public string SucChuaHienThi => $"{DangChua}/{SucChua}";
    public string NhanTrangThai => ConTrong > 0 ? $"Còn trống ({ConTrong})" : "Đã đầy";
    public string HienThiChon => $"{Khu} - {Tu} - {Ngan} (Còn trống {ConTrong}/{SucChua})";
}
