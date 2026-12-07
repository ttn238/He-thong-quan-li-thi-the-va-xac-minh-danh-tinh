using System.ComponentModel.DataAnnotations;
using DeathManagement.API.DTOs.Body;

namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Request tiếp nhận thi thể vào nhà tang lễ / kho lưu trữ (Task 7.9).
/// Hỗ trợ cả 2 trường hợp:
/// 1) Tiếp nhận hồ sơ thi thể đã có (truyền MaHoSoThiThe > 0) vào một ngăn lưu trữ còn chỗ trống.
/// 2) Tiếp nhận mới trực tiếp tại nhà tang lễ (MaHoSoThiThe null/0): lập mới HoSoThiThe kèm HoSoMoi và xếp ngay vào ngăn lưu trữ.
/// </summary>
public class ReceiveBodyRequest
{
    /// <summary>Mã hồ sơ thi thể đã có (null hoặc <= 0 nếu lập hồ sơ mới khi tiếp nhận).</summary>
    public long? MaHoSoThiThe { get; set; }

    /// <summary>Mã ngăn lưu trữ tiếp nhận (bắt buộc > 0, phải còn chỗ trống).</summary>
    [Required(ErrorMessage = "Vui lòng chọn ngăn lưu trữ tiếp nhận.")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã vị trí lưu trữ không hợp lệ.")]
    public int MaViTri { get; set; }

    /// <summary>Ghi chú / lý do tiếp nhận thi thể vào nhà tang lễ.</summary>
    [MaxLength(500, ErrorMessage = "Ghi chú tiếp nhận không được vượt quá 500 ký tự.")]
    public string? GhiChu { get; set; }

    /// <summary>Thông tin lập hồ sơ thi thể mới (bắt buộc khi MaHoSoThiThe không được cung cấp).</summary>
    public CreateBodyRequest? HoSoMoi { get; set; }
}
