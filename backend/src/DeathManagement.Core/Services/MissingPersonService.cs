using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ quản lý hồ sơ người mất tích (Task 8.2 — Cập nhật hồ sơ & chuyển trạng thái)
/// </summary>
public class MissingPersonService : IMissingPersonService
{
    private readonly IMissingPersonRepository _repository;

    public MissingPersonService(IMissingPersonRepository? repository = null)
    {
        _repository = repository ?? new Repositories.MissingPersonRepository();
    }

    public async Task<MissingPersonDto?> GetSummaryByIdAsync(long id)
    {
        AccessControl.Require(ResourceMissingPerson, ActionView);

        var person = await _repository.GetByIdAsync(id, includeRelatives: true);
        if (person == null) return null;

        // Nếu quyền có phạm vi OWN (Người dân), chỉ xem được hồ sơ do chính mình tạo
        var scope = AccessControl.ScopeOf(ResourceMissingPerson, ActionView);
        if (scope == ScopeOwn && person.MaNguoiTao.HasValue && person.MaNguoiTao != AccessControl.UserId)
        {
            throw AccessControl.NoPermission(
                AccessControl.Principal, ResourceMissingPerson, ActionView,
                "Bạn chỉ có quyền xem hồ sơ do chính mình tạo.");
        }

        return MapToDto(person);
    }

    public async Task<(List<MissingPersonDto> Items, int Total)> GetPagedListAsync(
        string? keyword = null, string? status = null, int page = 1, int pageSize = 20)
    {
        return await FilterAsync(new MissingPersonFilterRequest
        {
            Keyword = keyword,
            TrangThai = status,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<(List<MissingPersonDto> Items, int Total)> FilterAsync(MissingPersonFilterRequest request)
    {
        AccessControl.Require(ResourceMissingPerson, ActionView);

        var scope = AccessControl.ScopeOf(ResourceMissingPerson, ActionView);
        var isOwnScope = scope == ScopeOwn;
        var (items, total) = await _repository.FilterAsync(request, AccessControl.UserId, isOwnScope);

        return (items.Select(MapToDto).ToList(), total);
    }

    public async Task<MissingPersonDto> CreateAsync(CreateMissingPersonRequest request)
    {
        AccessControl.Require(ResourceMissingPerson, ActionCreate);

        ValidateBusinessRules(request.HoTen, request.NgaySinh, request.GioiTinh, request.ThoiGianMatTich);
        var (chieuCao, dacDiemNhanDang) = MissingPersonCharacteristicsHelper.Resolve(
            request.ChieuCao,
            request.DacDiemNhanDang,
            request.DacDiemChiTiet);

        var entity = new MissingPerson
        {
            HoTen = request.HoTen.Trim(),
            NgaySinh = request.NgaySinh,
            GioiTinh = NormalizeGender(request.GioiTinh),
            ThoiGianMatTich = request.ThoiGianMatTich,
            NoiMatTich = request.NoiMatTich?.Trim(),
            ChieuCao = chieuCao,
            DacDiemNhanDang = dacDiemNhanDang,
            TrangThai = MissingPerson.StatusDangTimKiem
        };

        var created = await _repository.CreateAsync(entity, request.NguoiThans, AccessControl.UserId);
        var result = await _repository.GetByIdAsync(created.MaHoSoMatTich, includeRelatives: true);
        return MapToDto(result ?? created);
    }

    /// <summary>
    /// Cập nhật thông tin hồ sơ người mất tích & danh sách người thân (Task 8.2)
    /// </summary>
    public async Task<MissingPersonDto> UpdateAsync(long id, UpdateMissingPersonRequest request)
    {
        // 1. Kiểm tra quyền MISSING_PERSON:UPDATE
        AccessControl.Require(ResourceMissingPerson, ActionUpdate);

        // 2. Tìm hồ sơ hiện tại
        var existing = await _repository.GetByIdAsync(id, includeRelatives: true)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{id}.");

        // 3. Nếu là Người dân (role NGUOI_DAN có phạm vi quyền OWN), kiểm tra quyền sở hữu đối với hồ sơ
        AccessControl.RequireOwnerOrAll(ResourceMissingPerson, ActionUpdate, existing.MaNguoiTao);

        // 4. Cấm sửa nếu hồ sơ đã ở trạng thái DaDong (muốn sửa phải chuyển trạng thái mở lại)
        if (string.Equals(existing.TrangThai, MissingPerson.StatusDaDong, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Hồ sơ đã ở trạng thái Đóng (DaDong), không thể chỉnh sửa. Vui lòng chuyển trạng thái mở lại hồ sơ trước khi cập nhật.");
        }

        // 5. Kiểm tra ràng buộc hợp lệ dữ liệu
        ValidateBusinessRules(request.HoTen, request.NgaySinh, request.GioiTinh, request.ThoiGianMatTich);
        var (chieuCao, dacDiemNhanDang) = MissingPersonCharacteristicsHelper.Resolve(
            request.ChieuCao,
            request.DacDiemNhanDang,
            request.DacDiemChiTiet);

        // 6. Gán các trường cập nhật
        existing.HoTen = request.HoTen.Trim();
        existing.NgaySinh = request.NgaySinh;
        existing.GioiTinh = NormalizeGender(request.GioiTinh);
        existing.ThoiGianMatTich = request.ThoiGianMatTich;
        existing.NoiMatTich = request.NoiMatTich?.Trim();
        existing.ChieuCao = chieuCao;
        existing.DacDiemNhanDang = dacDiemNhanDang;

        // 7. Cập nhật thông tin hồ sơ và thông tin thân nhân trong transaction
        await _repository.UpdateAsync(existing, request.NguoiThans, AccessControl.UserId);

        var updated = await _repository.GetByIdAsync(id, includeRelatives: true);
        return MapToDto(updated ?? existing);
    }

    /// <summary>
    /// Cập nhật chuẩn hóa bộ đặc điểm nhận dạng &amp; chiều cao ước tính của hồ sơ người mất tích (Task 8.6).
    /// </summary>
    public async Task<MissingPersonDto> UpdateCharacteristicsAsync(long id, UpdateMissingPersonCharacteristicsRequest request)
    {
        AccessControl.Require(ResourceMissingPerson, ActionUpdate);
        ArgumentNullException.ThrowIfNull(request);

        var existing = await _repository.GetByIdAsync(id, includeRelatives: true)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{id}.");

        AccessControl.RequireOwnerOrAll(ResourceMissingPerson, ActionUpdate, existing.MaNguoiTao);

        if (string.Equals(existing.TrangThai, MissingPerson.StatusDaDong, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Hồ sơ đã ở trạng thái Đóng (DaDong), không thể chỉnh sửa đặc điểm nhận dạng.");
        }

        var (chieuCao, dacDiemNhanDang) = MissingPersonCharacteristicsHelper.Resolve(
            request.ChieuCao,
            request.DacDiemNhanDang,
            request.DacDiemChiTiet);

        await _repository.UpdateCharacteristicsAsync(id, chieuCao, dacDiemNhanDang, AccessControl.UserId);

        existing.ChieuCao = chieuCao;
        existing.DacDiemNhanDang = dacDiemNhanDang;
        var updated = await _repository.GetByIdAsync(id, includeRelatives: true);
        return MapToDto(updated ?? existing);
    }

    /// <summary>
    /// Chuyển đổi trạng thái hồ sơ người mất tích và ghi log hệ thống (Task 8.2)
    /// </summary>
    public async Task<MissingPersonDto> ChangeStatusAsync(long id, string newStatus, string? reason = null)
    {
        // 1. Kiểm tra quyền MISSING_PERSON:UPDATE
        AccessControl.Require(ResourceMissingPerson, ActionUpdate);

        if (string.IsNullOrWhiteSpace(newStatus))
            throw new ArgumentException("Trạng thái mới không được để trống.", nameof(newStatus));

        var cleanStatus = newStatus.Trim();

        // 2. Tìm hồ sơ hiện tại
        var existing = await _repository.GetByIdAsync(id, includeRelatives: true)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{id}.");

        // 3. Nếu người dùng chỉ có phạm vi OWN, kiểm tra quyền sở hữu
        AccessControl.RequireOwnerOrAll(ResourceMissingPerson, ActionUpdate, existing.MaNguoiTao);

        // 4. Kiểm tra quy tắc chuyển trạng thái hợp lệ qua hàm SQL fn_ChuyenTrangThaiHopLe
        var isValid = await _repository.IsValidStatusTransitionAsync(existing.TrangThai, cleanStatus);
        if (!isValid)
        {
            throw new InvalidOperationException(
                $"Không cho phép chuyển trạng thái hồ sơ người mất tích từ '{existing.TrangThai}' sang '{cleanStatus}'.");
        }

        // 5. Cập nhật trạng thái và ghi log vào NhatKyHeThong
        await _repository.ChangeStatusAsync(id, cleanStatus, reason, AccessControl.UserId);

        var updated = await _repository.GetByIdAsync(id, includeRelatives: true);
        return MapToDto(updated ?? existing);
    }

    private static void ValidateBusinessRules(string hoTen, DateTime? ngaySinh, string? gioiTinh, DateTime? thoiGianMatTich)
    {
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new ArgumentException("Họ tên không được để trống.");

        if (thoiGianMatTich.HasValue && thoiGianMatTich.Value > DateTime.Now.AddMinutes(5))
            throw new ArgumentException("Thời gian mất tích không được nằm ở tương lai.");

        if (ngaySinh.HasValue && ngaySinh.Value > DateTime.Today)
            throw new ArgumentException("Ngày sinh không được nằm ở tương lai.");

        if (!string.IsNullOrWhiteSpace(gioiTinh))
        {
            var validGenders = new[] { "Nam", "Nu", "Khac" };
            if (!validGenders.Contains(gioiTinh.Trim(), StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException("Giới tính không hợp lệ (chỉ chấp nhận: Nam, Nu, Khac).");
        }
    }

    private static string? NormalizeGender(string? g)
    {
        if (string.IsNullOrWhiteSpace(g)) return null;
        var s = g.Trim();
        if (string.Equals(s, "Nam", StringComparison.OrdinalIgnoreCase)) return "Nam";
        if (string.Equals(s, "Nu", StringComparison.OrdinalIgnoreCase) || string.Equals(s, "Nữ", StringComparison.OrdinalIgnoreCase)) return "Nu";
        return "Khac";
    }

    private static MissingPersonDto MapToDto(MissingPerson x) => new()
    {
        MaHoSoMatTich = x.MaHoSoMatTich,
        HoTen = x.HoTen,
        NgaySinh = x.NgaySinh,
        GioiTinh = x.GioiTinh,
        ThoiGianMatTich = x.ThoiGianMatTich,
        NoiMatTich = x.NoiMatTich,
        TrangThai = x.TrangThai,
        ChieuCao = x.ChieuCao,
        DacDiemNhanDang = x.DacDiemNhanDang,
        DacDiemChiTiet = MissingPersonCharacteristicsHelper.Parse(x.ChieuCao, x.DacDiemNhanDang),
        MaNguoiTao = x.MaNguoiTao,
        NguoiThans = x.NguoiThans.Select(r => new RelativeDto
        {
            MaNguoiThan = r.MaNguoiThan,
            HoTen = r.HoTen,
            QuanHe = r.QuanHe,
            SoDienThoai = r.SoDienThoai,
            DiaChi = r.DiaChi,
            MaHoSoMatTich = r.MaHoSoMatTich
        }).ToList()
    };
    public async Task<MissingPersonDetailDto?> GetByIdAsync(long maHoSoMatTich)
    {
        AccessControl.Require(ResourceMissingPerson, ActionView);

        if (maHoSoMatTich <= 0)
            throw new ArgumentException("Mã hồ sơ người mất tích không hợp lệ.", nameof(maHoSoMatTich));

        var maTaiKhoan = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceMissingPerson, ActionView);

        var coQuyenXemHinhAnh = AccessControl.Can(ResourceFile, ActionView);
        var coQuyenXemDoiSanh = AccessControl.Can(ResourceMatching, ActionView);

        var detail = await _repository.GetDetailByIdAsync(
            maHoSoMatTich,
            maTaiKhoan,
            coQuyenXemHinhAnh,
            coQuyenXemDoiSanh);

        if (detail == null)
            return null;

        // Nếu quyền có phạm vi OWN (Người dân), chỉ xem được hồ sơ do chính mình tạo
        var scope = AccessControl.ScopeOf(ResourceMissingPerson, ActionView);
        if (scope == ScopeOwn && detail.MaNguoiTao.HasValue && detail.MaNguoiTao != maTaiKhoan)
        {
            throw AccessControl.NoPermission(
                AccessControl.Principal, ResourceMissingPerson, ActionView,
                "Bạn chỉ có quyền xem chi tiết hồ sơ người mất tích do chính mình tạo.");
        }

        detail.CoQuyenXemHinhAnh = coQuyenXemHinhAnh;
        detail.CoQuyenXemDoiSanh = coQuyenXemDoiSanh;
        detail.DacDiemChiTiet ??= MissingPersonCharacteristicsHelper.Parse(detail.ChieuCao, detail.DacDiemNhanDang);

        if (!coQuyenXemHinhAnh)
            detail.HinhAnh.Clear();

        if (!coQuyenXemDoiSanh)
            detail.KetQuaDoiSanh.Clear();

        return detail;
    }

}
