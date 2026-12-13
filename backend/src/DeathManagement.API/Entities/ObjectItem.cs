namespace DeathManagement.API.Entities;

/// <summary>
/// Danh mục loại đồ vật cá nhân (bảng LoaiDoVat).
/// </summary>
public class ObjectCategory
{
    public int MaLoaiDoVat { get; set; }
    public string TenLoai { get; set; } = string.Empty;

    public virtual ICollection<ObjectItem> DoVatCaNhans { get; set; } = new List<ObjectItem>();
}

/// <summary>
/// Đồ vật cá nhân / di vật kèm theo hồ sơ thi thể (bảng DoVatCaNhan).
/// </summary>
public class ObjectItem
{
    public long MaDoVat { get; set; }
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public string? TinhTrang { get; set; }
    public long MaHoSoThiThe { get; set; }
    public int MaLoaiDoVat { get; set; }

    public virtual Body? HoSoThiThe { get; set; }
    public virtual ObjectCategory? LoaiDoVat { get; set; }
}

