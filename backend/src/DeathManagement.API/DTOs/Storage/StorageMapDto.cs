namespace DeathManagement.API.DTOs.Storage;

/// <summary>Thi thể đang lưu giữ trong một ngăn (từ v_ViTriHienTai).</summary>
public class StorageMapOccupantDto
{
    public long MaHoSoThiThe { get; set; }
    public DateTime ThoiGianTiepNhan { get; set; }
}

/// <summary>Một ô ngăn lạnh trên sơ đồ lưới, dữ liệu lấy từ v_TinhTrangViTri.</summary>
public class StorageMapCompartmentDto
{
    public int MaViTri { get; set; }
    public string Khu { get; set; } = string.Empty;
    public string Tu { get; set; } = string.Empty;
    public string Ngan { get; set; } = string.Empty;
    public int SucChua { get; set; }
    public int DangChua { get; set; }
    public int ConTrong { get; set; }
    public string TrangThaiViTri { get; set; } = "Trong";

    /// <summary>Trong (xanh) | MotPhan (cam) | DaDay (đỏ)</summary>
    public string MucDo => DangChua <= 0 ? "Trong" : ConTrong <= 0 ? "DaDay" : "MotPhan";

    public string MauSac => MucDo switch
    {
        "DaDay" => "#c0392b",
        "MotPhan" => "#d97706",
        _ => "#1fa971"
    };

    public List<StorageMapOccupantDto> ThiTheDangLuuGiu { get; set; } = new();
}

/// <summary>Sơ đồ lưới ngăn lạnh phân tầng Khu -> Tủ -> Ngăn.</summary>
public class StorageMapDto
{
    public List<string> DanhSachKhu { get; set; } = new();
    public List<string> DanhSachTu { get; set; } = new();
    public string? KhuDangChon { get; set; }
    public string? TuDangChon { get; set; }
    public List<StorageMapCompartmentDto> DanhSachNgan { get; set; } = new();
    public DateTime ThoiGianCapNhat { get; set; } = DateTime.Now;
}
