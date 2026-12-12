using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ xác minh danh tính 3 bước (sp_TaoXacMinh -> sp_KetLuanXacMinh -> sp_DuyetKetLuan — Task 9.9)
/// và lịch sử xác minh &amp; phê duyệt danh tính (Task 9.10).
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

    public async Task<VerificationDto?> GetByIdAsync(long maXacMinh)
    {
        AccessControl.RequireAny(
            (ResourceVerification, ActionView),
            (ResourceVerification, ActionApprove));

        if (maXacMinh <= 0)
            throw new ArgumentException("Mã phiên xác minh phải lớn hơn 0.", nameof(maXacMinh));

        return await _repository.GetByIdAsync(maXacMinh);
    }

    public async Task<VerificationDto> CreateVerificationAsync(CreateVerificationRequest request)
    {
        AccessControl.Require(ResourceVerification, ActionCreate);
        ArgumentNullException.ThrowIfNull(request);

        if (request.MaDoiSanh <= 0)
            throw new ArgumentException("Mã cặp đối sánh không hợp lệ.", nameof(request));

        var method = string.IsNullOrWhiteSpace(request.PhuongPhap)
            ? "Đối chiếu hồ sơ và hình ảnh"
            : request.PhuongPhap.Trim();
        if (method.Length > 100)
            throw new ArgumentException("Phương pháp xác minh tối đa 100 ký tự.", nameof(request));

        var pair = await _repository.GetMatchPairAsync(request.MaDoiSanh)
            ?? throw new KeyNotFoundException($"Không tìm thấy cặp đối sánh #{request.MaDoiSanh}.");

        if (!string.Equals(pair.TrangThai, Identification.StatusChoXuLy, StringComparison.Ordinal))
            throw new InvalidOperationException("Cặp đối sánh không ở trạng thái ChoXuLy (đã chuyển xác minh hoặc đã bị loại).");

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceVerification, ActionCreate);

        var maXacMinh = await _repository.CreateVerificationAsync(request.MaDoiSanh, userId, method);

        return await _repository.GetByIdAsync(maXacMinh)
            ?? new VerificationDto
            {
                MaXacMinh          = maXacMinh,
                MaDoiSanh          = request.MaDoiSanh,
                MaHoSoThiThe       = pair.MaHoSoThiThe,
                MaHoSoMatTich      = pair.MaHoSoMatTich,
                PhuongPhap         = method,
                ThoiGian           = DateTime.Now,
                TrangThai          = Verification.StatusDangXacMinh,
                MaTaiKhoanThucHien = userId
            };
    }

    public async Task<VerificationDto> ConcludeVerificationAsync(long maXacMinh, ConcludeVerificationRequest request)
    {
        AccessControl.Require(ResourceVerification, ActionConfirm);
        ArgumentNullException.ThrowIfNull(request);

        if (maXacMinh <= 0)
            throw new ArgumentException("Mã phiên xác minh không hợp lệ.", nameof(maXacMinh));

        var ketLuan = request.KetLuan?.Trim() ?? string.Empty;
        if (!Verification.IsValidResult(ketLuan))
            throw new ArgumentException("Kết luận xác minh chỉ chấp nhận 'Khop' hoặc 'KhongKhop'.", nameof(request));

        var nhanXet = string.IsNullOrWhiteSpace(request.NhanXet) ? null : request.NhanXet.Trim();
        if (nhanXet is { Length: > 1000 })
            throw new ArgumentException("Nhận xét chuyên môn tối đa 1000 ký tự.", nameof(request));

        if (string.Equals(ketLuan, Verification.ResultKhongKhop, StringComparison.Ordinal) && nhanXet == null)
            throw new ArgumentException("Bắt buộc nhập lý do nhận xét khi kết luận Không khớp (KhongKhop).", nameof(request));

        if (request.MucDoChacChan is < 0 or > 100)
            throw new ArgumentException("Mức độ chắc chắn phải nằm trong khoảng 0 đến 100.", nameof(request));

        var bangChung = string.IsNullOrWhiteSpace(request.BangChung) ? null : request.BangChung.Trim();

        var existing = await _repository.GetByIdAsync(maXacMinh)
            ?? throw new KeyNotFoundException($"Không tìm thấy phiên xác minh #{maXacMinh}.");

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceVerification, ActionConfirm);

        if (existing.MaTaiKhoanThucHien != userId)
            throw AccessControl.NoPermission(
                AccessControl.Principal,
                ResourceVerification,
                ActionConfirm,
                "Chỉ cán bộ thực hiện phiên xác minh này mới được quyền ra kết luận.");

        if (!Verification.CanConclude(existing.TrangThai))
            throw new InvalidOperationException(
                $"Phiên xác minh đang ở trạng thái '{Verification.GetStatusLabel(existing.TrangThai)}', không thể ra kết luận.");

        await _repository.ConcludeVerificationAsync(
            maXacMinh,
            userId,
            ketLuan,
            nhanXet,
            request.MucDoChacChan,
            bangChung);

        return await _repository.GetByIdAsync(maXacMinh)
            ?? throw new InvalidOperationException($"Không tải lại được phiên xác minh #{maXacMinh} sau khi kết luận.");
    }

    public async Task<VerificationDto> ApproveVerificationAsync(long maXacMinh, ApproveVerificationRequest request)
    {
        AccessControl.Require(ResourceVerification, ActionApprove);
        ArgumentNullException.ThrowIfNull(request);

        if (maXacMinh <= 0)
            throw new ArgumentException("Mã phiên xác minh không hợp lệ.", nameof(maXacMinh));

        var quyetDinh = request.QuyetDinh?.Trim() ?? string.Empty;
        if (!Verification.IsValidDecision(quyetDinh))
            throw new ArgumentException("Quyết định phê duyệt chỉ chấp nhận 'Duyet' hoặc 'TuChoi'.", nameof(request));

        var yKien = string.IsNullOrWhiteSpace(request.YKien) ? null : request.YKien.Trim();
        if (yKien is { Length: > 1000 })
            throw new ArgumentException("Ý kiến phê duyệt tối đa 1000 ký tự.", nameof(request));

        if (string.Equals(quyetDinh, Verification.DecisionTuChoi, StringComparison.Ordinal) && yKien == null)
            throw new ArgumentException("Bắt buộc nhập ý kiến/lý do khi từ chối duyệt kết luận.", nameof(request));

        var existing = await _repository.GetByIdAsync(maXacMinh)
            ?? throw new KeyNotFoundException($"Không tìm thấy phiên xác minh #{maXacMinh}.");

        if (!string.Equals(existing.TrangThai, Verification.StatusChoDuyet, StringComparison.Ordinal))
            throw new InvalidOperationException("Chỉ có thể phê duyệt phiên xác minh đang ở trạng thái Chờ duyệt (ChoDuyet).");

        var approverId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceVerification, ActionApprove);

        if (existing.MaTaiKhoanThucHien == approverId)
            throw AccessControl.NoPermission(
                AccessControl.Principal,
                ResourceVerification,
                ActionApprove,
                "Người phê duyệt phải khác cán bộ thực hiện xác minh (chống tự phê duyệt).");

        await _repository.ApproveVerificationAsync(maXacMinh, approverId, quyetDinh, yKien);

        return await _repository.GetByIdAsync(maXacMinh)
            ?? throw new InvalidOperationException($"Không tải lại được phiên xác minh #{maXacMinh} sau khi phê duyệt.");
    }
}
