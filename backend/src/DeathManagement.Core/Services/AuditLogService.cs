using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ tra cứu Nhật ký hoạt động (NhatKyHeThong) và Lịch sử đăng nhập (LichSuDangNhap)
/// dành riêng cho Quản trị viên hệ thống (Task 11.1 / QLTT-111).
/// </summary>
public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repository;

    public AuditLogService(IAuditLogRepository? repository = null)
    {
        _repository = repository ?? new AuditLogRepository();
    }

    public async Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter)
    {
        RequireAdminAuditAccess();

        filter ??= new AuditLogFilterRequest();
        ValidatePagingAndRange(filter.PageIndex, filter.PageSize, filter.MaTaiKhoan, filter.TuNgay, filter.DenNgay);

        return await _repository.GetAuditLogsAsync(filter);
    }

    public async Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter)
    {
        RequireAdminAuditAccess();

        filter ??= new LoginHistoryFilterRequest();
        ValidatePagingAndRange(filter.PageIndex, filter.PageSize, filter.MaTaiKhoan, filter.TuNgay, filter.DenNgay);

        return await _repository.GetLoginHistoryAsync(filter);
    }

    public async Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync()
    {
        RequireAdminAuditAccess();
        return await _repository.GetFilterOptionsAsync();
    }

    public async Task<CaseTimelineResponseDto> GetCaseHistoryTimelineAsync(long? maHoSoThiThe, long? maTinBao)
    {
        AccessControl.RequireAny((ResourceBody, ActionView), (ResourceIncident, ActionView), (ResourceAudit, ActionView));
        if (!maHoSoThiThe.HasValue && !maTinBao.HasValue)
            throw new ArgumentException("Vui lòng cung cấp Mã hồ sơ thi thể hoặc Mã tin báo để truy vết lịch sử vụ việc.");
        if (maHoSoThiThe is <= 0 || maTinBao is <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể và Mã tin báo phải là số nguyên dương.");

        return await _repository.GetCaseHistoryTimelineAsync(maHoSoThiThe, maTinBao);
    }

    private static void RequireAdminAuditAccess()
    {
        AccessControl.Require(ResourceAudit, ActionView);
        AccessControl.RequirePolicy(RequireAdmin);
    }

    private static void ValidatePagingAndRange(
        int pageIndex,
        int pageSize,
        long? maTaiKhoan,
        DateTime? tuNgay,
        DateTime? denNgay)
    {
        if (pageIndex < 1 || pageSize is < 1 or > 100)
            throw new ArgumentException("Trang phải từ 1 và số lượng mỗi trang từ 1 đến 100.");

        if (maTaiKhoan.HasValue && maTaiKhoan.Value <= 0)
            throw new ArgumentException("Mã tài khoản lọc phải lớn hơn 0.");

        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value > denNgay.Value)
            throw new ArgumentException("Thời gian bắt đầu không được lớn hơn thời gian kết thúc.");
    }
}
