using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Repositories.Interfaces;

namespace DeathManagement.API.Services.Interfaces;

/// <summary>
/// Dịch vụ nghiệp vụ đối sánh hồ sơ thi thể và người mất tích (Task 9.1 / QLTT-85).
/// </summary>
public interface IIdentificationService
{
    /// <summary>
    /// Chạy thuật toán đối sánh cho một hồ sơ thi thể thông qua sp_ChayDoiSanh.
    /// </summary>
    Task<IdentificationMatchResultDto> RunMatchingAsync(IdentificationMatchRequest request);

    /// <summary>
    /// Tính trực tiếp 3 điểm thành phần từ CSDL (fn_DiemCoBan, fn_DiemDiaDiem, fn_DiemThoiGian) cho một cặp hồ sơ.
    /// </summary>
    Task<ComponentMatchScores> EvaluateComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich);
}
