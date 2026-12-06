using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ lịch sử xác minh & phê duyệt danh tính (Task 9.10).
/// </summary>
public class VerificationService : IVerificationService
{
    private readonly IVerificationRepository _repository;

    public VerificationService(IVerificationRepository? repository = null)
    {
        _repository = repository ?? new VerificationRepository();
    }

    public async Task<VerificationHistoryDto> GetVerificationHistoryAsync(
        long? maHoSoThiThe = null,
        long? maHoSoMatTich = null)
    {
        AccessControl.RequireAny(
            (ResourceVerification, ActionView),
            (ResourceVerification, ActionApprove));

        if (maHoSoThiThe.HasValue && maHoSoThiThe.Value <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        if (maHoSoMatTich.HasValue && maHoSoMatTich.Value <= 0)
            throw new ArgumentException("Mã hồ sơ người mất tích không hợp lệ.", nameof(maHoSoMatTich));

        return await _repository.GetVerificationHistoryAsync(maHoSoThiThe, maHoSoMatTich);
    }
}
