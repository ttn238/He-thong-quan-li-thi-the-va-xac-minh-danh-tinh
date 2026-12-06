using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.MissingPerson;

/// <summary>
/// DTO yêu cầu chuyển đổi trạng thái hồ sơ người mất tích (Task 8.2)
/// </summary>
public class ChangeMissingPersonStatusRequest
{
    [Required(ErrorMessage = "Trạng thái mới không được để trống.")]
    [MaxLength(30, ErrorMessage = "Trạng thái không được vượt quá 30 ký tự.")]
    public string TrangThaiMoi { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Lý do / Ghi chú không được vượt quá 500 ký tự.")]
    public string? LyDo { get; set; }
}
