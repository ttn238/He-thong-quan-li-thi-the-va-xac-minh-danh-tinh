using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.Handover;

/// <summary>
/// Yêu cầu lập phiếu bàn giao thi thể mới qua sp_LapBanGiao (Task 7.10 — QLTT-76)
/// </summary>
public class CreateHandoverRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Mã phiên xác minh phải lớn hơn 0.")]
    public long MaXacMinh { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Mã người thân nhận bàn giao phải lớn hơn 0.")]
    public long MaNguoiThan { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Mã cán bộ giao thi thể phải lớn hơn 0.")]
    public long MaNguoiGiao { get; set; }

    [StringLength(255, ErrorMessage = "Địa điểm bàn giao không được vượt quá 255 ký tự.")]
    public string? DiaDiem { get; set; }
}

/// <summary>
/// Yêu cầu thực hiện một bước trong quy trình bàn giao qua sp_BuocBanGiao:
/// KIEMTRA -> GIAO -> XACNHAN hoặc HUY (Task 7.10 — QLTT-76)
/// </summary>
public class HandoverStepRequest
{
    [Required(ErrorMessage = "Bước bàn giao không được để trống (KIEMTRA / GIAO / XACNHAN / HUY).")]
    [StringLength(10, ErrorMessage = "Mã bước bàn giao không hợp lệ.")]
    public string Buoc { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "Địa điểm bàn giao không được vượt quá 255 ký tự.")]
    public string? DiaDiem { get; set; }
}

/// <summary>
/// Bộ lọc tìm kiếm và phân trang danh sách phiếu bàn giao thi thể
/// </summary>
public class HandoverFilterRequest
{
    public string? Keyword { get; set; }
    public string? TrangThai { get; set; }
    public long? MaXacMinh { get; set; }
    public long? MaHoSoThiThe { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
