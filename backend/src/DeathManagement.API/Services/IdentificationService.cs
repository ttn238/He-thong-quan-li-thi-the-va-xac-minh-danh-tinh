using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ thực thi thuật toán matching hồ sơ thi thể với hồ sơ người mất tích (Task 9.1 / QLTT-85).
/// Kiểm tra phân quyền RBAC, trạng thái hồ sơ thi thể và điều phối gọi sp_ChayDoiSanh cùng
/// các hàm điểm thành phần fn_DiemCoBan, fn_DiemDiaDiem, fn_DiemThoiGian.
/// </summary>
public class IdentificationService : IIdentificationService
{
    private readonly IIdentificationRepository _repository;

    public IdentificationService(IIdentificationRepository? repository = null)
    {
        _repository = repository ?? new IdentificationRepository();
    }

    public async Task<IdentificationMatchResultDto> RunMatchingAsync(IdentificationMatchRequest request)
    {
        AccessControl.Require(ResourceMatching, ActionCreate);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        ArgumentNullException.ThrowIfNull(request);

        if (request.MaHoSoThiThe <= 0)
            throw new ArgumentException("Vui lòng chọn hồ sơ thi thể hợp lệ.", nameof(request));

        if (request.DiemToiThieu is < 0 or > 100)
            throw new ArgumentException("Ngưỡng điểm cần nằm trong khoảng 0–100.", nameof(request));

        var bodyStatus = await _repository.GetBodyStatusAsync(request.MaHoSoThiThe);
        if (bodyStatus == null)
            throw new KeyNotFoundException("Không tìm thấy hồ sơ thi thể đã chọn.");

        if (bodyStatus is Body.StatusDaXacDinh or Body.StatusDaBanGiao or Body.StatusDongHoSo)
            throw new InvalidOperationException("Hồ sơ đã xác định hoặc đóng, không thể chạy đối sánh mới.");

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceMatching, ActionCreate);

        var rows = await _repository.RunMatchingProcedureAsync(
            request.MaHoSoThiThe,
            userId,
            request.DiemToiThieu);

        return new IdentificationMatchResultDto
        {
            MaHoSoThiThe = request.MaHoSoThiThe,
            TongUngVien = rows.Count,
            DiemToiThieu = request.DiemToiThieu,
            ThoiGianChay = DateTime.Now,
            UngVien = rows
                .OrderByDescending(x => x.DiemDoiSanh ?? -1)
                .Select(x => new IdentificationCandidateDto
                {
                    MaDoiSanh = x.MaDoiSanh,
                    MaHoSoThiThe = request.MaHoSoThiThe,
                    MaHoSoMatTich = x.MaHoSoMatTich,
                    HoTen = x.HoTen,
                    DiemDoiSanh = x.DiemDoiSanh,
                    MucDoPhuHop = x.MucDoPhuHop,
                    TrangThai = x.TrangThai,
                    TieuChi = x.TieuChi
                })
                .ToList()
        };
    }

    public async Task<ComponentMatchScores> EvaluateComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich)
    {
        AccessControl.Require(ResourceMatching, ActionView);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        if (maHoSoMatTich <= 0)
            throw new ArgumentException("Mã hồ sơ người mất tích không hợp lệ.", nameof(maHoSoMatTich));

        if (await _repository.GetBodyStatusAsync(maHoSoThiThe) == null)
            throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

        if (!await _repository.MissingPersonExistsAsync(maHoSoMatTich))
            throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{maHoSoMatTich}.");

        return await _repository.GetComponentScoresAsync(maHoSoThiThe, maHoSoMatTich);
    }
}
