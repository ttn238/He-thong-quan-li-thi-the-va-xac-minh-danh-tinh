using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.Object;

public class ObjectCategoryDto
{
    public int MaLoaiDoVat { get; set; }
    public string TenLoai { get; set; } = string.Empty;
}

public class ObjectItemDto
{
    public long MaDoVat { get; set; }
    public string Ten { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public string? TinhTrang { get; set; }
    public long MaHoSoThiThe { get; set; }
    public int MaLoaiDoVat { get; set; }
    public string TenLoaiDoVat { get; set; } = string.Empty;
}

public class ObjectFilterRequest
{
    public string? Keyword { get; set; }
    public long? MaHoSoThiThe { get; set; }
    public int? MaLoaiDoVat { get; set; }
}

public class CreateObjectItemRequest
{
    [Required(ErrorMessage = "Tên đồ vật không được để trống.")]
    [MaxLength(150)]
    public string Ten { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MoTa { get; set; }

    [MaxLength(100)]
    public string? TinhTrang { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Mã hồ sơ thi thể không hợp lệ.")]
    public long MaHoSoThiThe { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn loại đồ vật.")]
    public int MaLoaiDoVat { get; set; }
}

public class UpdateObjectItemRequest
{
    [Required(ErrorMessage = "Tên đồ vật không được để trống.")]
    [MaxLength(150)]
    public string Ten { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MoTa { get; set; }

    [MaxLength(100)]
    public string? TinhTrang { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn loại đồ vật.")]
    public int MaLoaiDoVat { get; set; }
}

