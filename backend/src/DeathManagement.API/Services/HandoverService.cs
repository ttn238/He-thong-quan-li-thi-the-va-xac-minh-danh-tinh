using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ quản lý quy trình bàn giao thi thể cho thân nhân (Task 7.10 — QLTT-76).
/// Kiểm soát chặt phân quyền RBAC (HANDOVER:VIEW/CREATE/UPDATE/HANDOVER/CONFIRM) và máy trạng thái bàn giao
/// trước khi gọi sp_LapBanGiao và sp_BuocBanGiao.
/// </summary>
public class HandoverService : IHandoverService
{
    private readonly IHandoverRepository _handoverRepository;

    public HandoverService(IHandoverRepository? handoverRepository = null)
    {
        _handoverRepository = handoverRepository ?? new HandoverRepository();
    }

    public async Task<PagedResult<HandoverDto>> GetPagedListAsync(HandoverFilterRequest filter)
    {
        AccessControl.Require(ResourceHandover, ActionView);

        filter ??= new HandoverFilterRequest();
        if (filter.PageIndex < 1 || filter.PageSize is < 1 or > 100)
            throw new ArgumentException("Trang phải từ 1 và số lượng mỗi trang từ 1 đến 100.");

        if (!string.IsNullOrWhiteSpace(filter.TrangThai) && !Handover.IsValidStatus(filter.TrangThai))
            throw new ArgumentException($"Trạng thái bàn giao '{filter.TrangThai}' không hợp lệ.");

        return await _handoverRepository.GetPagedListAsync(filter);
    }

    public async Task<HandoverDto?> GetByIdAsync(long maBanGiao)
    {
        AccessControl.Require(ResourceHandover, ActionView);

        if (maBanGiao <= 0)
            throw new ArgumentException("Mã phiếu bàn giao phải lớn hơn 0.", nameof(maBanGiao));

        return await _handoverRepository.GetByIdAsync(maBanGiao);
    }

    public async Task<List<HandoverDto>> GetByBodyIdAsync(long maHoSoThiThe)
    {
        AccessControl.Require(ResourceHandover, ActionView);

        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể phải lớn hơn 0.", nameof(maHoSoThiThe));

        return await _handoverRepository.GetByBodyIdAsync(maHoSoThiThe);
    }

    public async Task<List<HandoverEligibleCaseDto>> GetEligibleCasesAsync()
    {
        AccessControl.Require(ResourceHandover, ActionView);
        return await _handoverRepository.GetEligibleCasesAsync();
    }

    public async Task<HandoverDto> CreateAsync(CreateHandoverRequest request)
    {
        AccessControl.Require(ResourceHandover, ActionCreate);

        ArgumentNullException.ThrowIfNull(request);

        if (request.MaXacMinh <= 0)
            throw new ArgumentException("Mã phiên xác minh phải lớn hơn 0.", nameof(request));

        if (request.MaNguoiThan <= 0)
            throw new ArgumentException("Mã người thân nhận bàn giao phải lớn hơn 0.", nameof(request));

        if (request.MaNguoiGiao <= 0)
            throw new ArgumentException("Mã cán bộ giao thi thể phải lớn hơn 0.", nameof(request));

        if (request.DiaDiem != null && request.DiaDiem.Trim().Length > 255)
            throw new ArgumentException("Địa điểm bàn giao không được vượt quá 255 ký tự.", nameof(request));

        var maTaiKhoan = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceHandover, ActionCreate);

        var maBanGiao = await _handoverRepository.CreateAsync(request, maTaiKhoan);

        return await _handoverRepository.GetByIdAsync(maBanGiao)
               ?? new HandoverDto
               {
                   MaBanGiao = maBanGiao,
                   ThoiGian = DateTime.Now,
                   DiaDiem = string.IsNullOrWhiteSpace(request.DiaDiem) ? null : request.DiaDiem.Trim(),
                   TrangThai = Handover.StatusChoBanGiao,
                   MaXacMinh = request.MaXacMinh,
                   MaNguoiThan = request.MaNguoiThan,
                   MaNguoiGiao = request.MaNguoiGiao
               };
    }

    public async Task<HandoverDto> ExecuteStepAsync(long maBanGiao, HandoverStepRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (maBanGiao <= 0)
            throw new ArgumentException("Mã phiếu bàn giao phải lớn hơn 0.", nameof(maBanGiao));

        if (!Handover.IsValidStep(request.Buoc))
            throw new ArgumentException("Bước bàn giao không hợp lệ. Chỉ chấp nhận: KIEMTRA, GIAO, XACNHAN hoặc HUY.", nameof(request));

        var buoc = Handover.NormalizeStep(request.Buoc);

        if (request.DiaDiem != null && request.DiaDiem.Trim().Length > 255)
            throw new ArgumentException("Địa điểm bàn giao không được vượt quá 255 ký tự.", nameof(request));

        // Kiểm tra phân quyền RBAC tương ứng từng bước trong sp_BuocBanGiao
        var requiredAction = buoc switch
        {
            Handover.StepKiemTra => ActionUpdate,
            Handover.StepGiao    => ActionHandover,
            Handover.StepXacNhan => ActionConfirm,
            Handover.StepHuy     => ActionCreate,
            _                    => throw new ArgumentException("Bước bàn giao không hợp lệ.", nameof(request))
        };

        AccessControl.Require(ResourceHandover, requiredAction);

        var maTaiKhoan = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceHandover, requiredAction);

        // Kiểm tra tồn tại và máy trạng thái trước khi gọi SQL SP để phản hồi thông báo rõ ràng
        var current = await _handoverRepository.GetByIdAsync(maBanGiao)
            ?? throw new KeyNotFoundException($"Không tìm thấy phiếu bàn giao #{maBanGiao}.");

        if (!Handover.CanExecuteStep(current.TrangThai, buoc))
        {
            var allowedSteps = Handover.GetAllowedNextSteps(current.TrangThai);
            var allowedText = allowedSteps.Count > 0 ? string.Join(", ", allowedSteps) : "Không có";
            throw new InvalidOperationException(
                $"Không thể thực hiện bước '{buoc}' khi phiếu bàn giao #{maBanGiao} đang ở trạng thái '{Handover.GetStatusLabel(current.TrangThai)}' ({current.TrangThai}). Bước hợp lệ tiếp theo: {allowedText}.");
        }

        await _handoverRepository.ExecuteStepAsync(
            maBanGiao,
            buoc,
            string.IsNullOrWhiteSpace(request.DiaDiem) ? null : request.DiaDiem.Trim(),
            maTaiKhoan);

        return await _handoverRepository.GetByIdAsync(maBanGiao)
               ?? throw new KeyNotFoundException($"Không tìm thấy phiếu bàn giao #{maBanGiao} sau khi cập nhật.");
    }

    public Task<HandoverDto> InspectAsync(long maBanGiao) =>
        ExecuteStepAsync(maBanGiao, new HandoverStepRequest { Buoc = Handover.StepKiemTra });

    public Task<HandoverDto> DeliverAsync(long maBanGiao, string? diaDiem = null) =>
        ExecuteStepAsync(maBanGiao, new HandoverStepRequest { Buoc = Handover.StepGiao, DiaDiem = diaDiem });

    public Task<HandoverDto> ConfirmAsync(long maBanGiao) =>
        ExecuteStepAsync(maBanGiao, new HandoverStepRequest { Buoc = Handover.StepXacNhan });

    public Task<HandoverDto> CancelAsync(long maBanGiao) =>
        ExecuteStepAsync(maBanGiao, new HandoverStepRequest { Buoc = Handover.StepHuy });
}
