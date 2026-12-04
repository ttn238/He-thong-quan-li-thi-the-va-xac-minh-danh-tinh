using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Yêu cầu điều chuyển thi thể từ ngăn lưu trữ hiện tại sang ngăn lưu trữ mới.
/// </summary>
public class MoveStorageRequest
{
    [Required(ErrorMessage = "Vui lòng chỉ định mã hồ sơ thi thể.")]
    [Range(1, long.MaxValue, ErrorMessage = "Mã hồ sơ thi thể phải lớn hơn 0.")]
    public long MaHoSoThiThe { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngăn lưu trữ mới.")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã vị trí lưu trữ mới phải lớn hơn 0.")]
    public int MaViTriMoi { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lý do điều chuyển.")]
    [StringLength(500, ErrorMessage = "Lý do điều chuyển không được vượt quá 500 ký tự.")]
    public string LyDoDiChuyen { get; set; } = string.Empty;
}
