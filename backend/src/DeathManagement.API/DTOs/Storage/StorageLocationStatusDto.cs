namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Bản ghi đọc trực tiếp từ view dbo.v_TinhTrangViTri trong CSDL.
/// </summary>
public class StorageLocationStatusDto
{
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public int SucChua { get; set; }
    public int DangChua { get; set; }
    public int ConTrong { get; set; }
    public string TrangThaiViTri { get; set; } = "Trong";
}
