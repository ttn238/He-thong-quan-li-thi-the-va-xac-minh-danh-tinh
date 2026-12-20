using System.ComponentModel.DataAnnotations;

namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// Yêu cầu gán / phân vị trí ngăn lưu trữ cho hồ sơ thi thể (Task 7.4 — QLTT-70)
/// </summary>
public class AssignStorageLocationRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Mã hồ sơ thi thể phải lớn hơn 0.")]
    public long MaHoSoThiThe { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Mã vị trí lưu trữ phải lớn hơn 0.")]
    public int MaViTri { get; set; }
}
