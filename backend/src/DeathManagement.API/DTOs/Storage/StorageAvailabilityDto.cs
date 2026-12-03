namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Thông tin tình trạng sức chứa của một ngăn lưu trữ từ view v_TinhTrangViTri (Task 7.5).
/// </summary>
public class StorageLocationAvailabilityDto
{
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public int SucChua { get; set; }
    public int DangChua { get; set; }
    public int ConTrong { get; set; }
    public string TrangThaiViTri { get; set; } = "Trong";

    public string ViTriDayDu => $"{Khu} - {Tu} - {Ngan}";
    public string HienThiDropdown => $"{Khu} - {Tu} - {Ngan} (Còn {ConTrong}/{SucChua} chỗ)";
}

/// <summary>
/// Kết quả kiểm tra sức chứa của một ngăn lưu trữ trước khi tiếp nhận / điều chuyển (Task 7.5).
/// </summary>
public class StorageCapacityCheckDto
{
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public int SucChua { get; set; }
    public int DangChua { get; set; }
    public int ConTrong { get; set; }
    public string TrangThaiViTri { get; set; } = "Trong";
    public bool ConCho { get; set; }
    public string ThongBao { get; set; } = string.Empty;
}

