using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Repositories;

/// <summary>
/// Repository truy vấn NhatKyHeThong và LichSuDangNhap hỗ trợ lọc đa tiêu chí và phân trang (Task 11.1 / QLTT-111).
/// </summary>
public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public AuditLogRepository(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    private async Task<T> WithDbAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        if (_injectedDb != null)
            return await action(_injectedDb);

        await using var db = Program.NewDb();
        return await action(db);
    }

    public Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter) =>
        WithDbAsync(async db =>
        {
            var pageIndex = filter.PageIndex > 0 ? filter.PageIndex : 1;
            var pageSize = filter.PageSize is >= 1 and <= 100 ? filter.PageSize : 20;

            var q = BuildAuditLogQuery(db, filter);

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderByDescending(x => x.ThoiGian)
                .ThenByDescending(x => x.MaNhatKy)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AuditLogDto
                {
                    MaNhatKy = x.MaNhatKy,
                    HanhDong = x.HanhDong,
                    ThoiGian = x.ThoiGian,
                    DoiTuongTacDong = x.DoiTuongTacDong,
                    MaTaiKhoan = x.MaTaiKhoan,
                    TenDangNhap = x.TaiKhoan != null ? x.TaiKhoan.TenDangNhap : null,
                    HoTenNguoiThucHien = x.TaiKhoan != null ? x.TaiKhoan.HoTen : null,
                    VaiTro = x.TaiKhoan != null && x.TaiKhoan.Role != null ? x.TaiKhoan.Role.TenVaiTro : null
                })
                .ToListAsync();

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        });

    public Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter) =>
        WithDbAsync(async db =>
        {
            var pageIndex = filter.PageIndex > 0 ? filter.PageIndex : 1;
            var pageSize = filter.PageSize is >= 1 and <= 100 ? filter.PageSize : 20;

            var q = BuildLoginHistoryQuery(db, filter);

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderByDescending(x => x.ThoiGian)
                .ThenByDescending(x => x.MaLichSu)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LoginHistoryDto
                {
                    MaLichSu = x.MaLichSu,
                    TenDangNhap = x.TenDangNhap,
                    MaTaiKhoan = x.MaTaiKhoan,
                    HoTen = x.TaiKhoan != null ? x.TaiKhoan.HoTen : null,
                    ThoiGian = x.ThoiGian,
                    DiaChiIP = x.DiaChiIP,
                    UserAgent = x.UserAgent,
                    ThanhCong = x.ThanhCong,
                    LyDoThatBai = x.LyDoThatBai
                })
                .ToListAsync();

            return new PagedResult<LoginHistoryDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        });

    public Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync() =>
        WithDbAsync(async db =>
        {
            var actors = await db.Users.AsNoTracking()
                .OrderBy(u => u.HoTen)
                .Select(u => new AuditActorOptionDto
                {
                    MaTaiKhoan = u.MaTaiKhoan,
                    TenDangNhap = u.TenDangNhap,
                    HoTen = u.HoTen,
                    VaiTro = u.Role != null ? u.Role.TenVaiTro : null
                })
                .ToListAsync();

            var dbActions = await db.AuditLogs.AsNoTracking()
                .Select(x => x.HanhDong)
                .Distinct()
                .ToListAsync();

            var actions = AuditLog.StandardActions
                .Concat(dbActions)
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(a => a, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new AuditLogFilterOptionsDto
            {
                Actors = actors,
                Actions = actions
            };
        });

    public static IQueryable<AuditLog> BuildAuditLogQuery(ApplicationDbContext db, AuditLogFilterRequest filter)
    {
        var q = db.AuditLogs.AsNoTracking().AsQueryable();

        if (filter.MaTaiKhoan.HasValue && filter.MaTaiKhoan.Value > 0)
            q = q.Where(x => x.MaTaiKhoan == filter.MaTaiKhoan.Value);

        if (!string.IsNullOrWhiteSpace(filter.HanhDong))
        {
            var action = filter.HanhDong.Trim();
            q = q.Where(x => x.HanhDong.Contains(action));
        }

        if (!string.IsNullOrWhiteSpace(filter.DoiTuongTacDong))
        {
            var target = filter.DoiTuongTacDong.Trim();
            q = q.Where(x => x.DoiTuongTacDong != null && x.DoiTuongTacDong.Contains(target));
        }

        if (filter.TuNgay.HasValue)
            q = q.Where(x => x.ThoiGian >= filter.TuNgay.Value);

        if (filter.DenNgay.HasValue)
        {
            var den = filter.DenNgay.Value;
            if (den.TimeOfDay == TimeSpan.Zero)
            {
                var endExclusive = den.Date.AddDays(1);
                q = q.Where(x => x.ThoiGian < endExclusive);
            }
            else
            {
                q = q.Where(x => x.ThoiGian <= den);
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var kw = filter.Keyword.Trim();
            q = q.Where(x =>
                x.HanhDong.Contains(kw)
                || (x.DoiTuongTacDong != null && x.DoiTuongTacDong.Contains(kw))
                || (x.TaiKhoan != null && (x.TaiKhoan.HoTen.Contains(kw) || x.TaiKhoan.TenDangNhap.Contains(kw))));
        }

        return q;
    }

    public static IQueryable<LoginHistory> BuildLoginHistoryQuery(ApplicationDbContext db, LoginHistoryFilterRequest filter)
    {
        var q = db.LoginHistories.AsNoTracking().AsQueryable();

        if (filter.MaTaiKhoan.HasValue && filter.MaTaiKhoan.Value > 0)
            q = q.Where(x => x.MaTaiKhoan == filter.MaTaiKhoan.Value);

        if (!string.IsNullOrWhiteSpace(filter.TenDangNhap))
        {
            var username = filter.TenDangNhap.Trim();
            q = q.Where(x => x.TenDangNhap.Contains(username));
        }

        if (filter.ThanhCong.HasValue)
            q = q.Where(x => x.ThanhCong == filter.ThanhCong.Value);

        if (filter.TuNgay.HasValue)
            q = q.Where(x => x.ThoiGian >= filter.TuNgay.Value);

        if (filter.DenNgay.HasValue)
        {
            var den = filter.DenNgay.Value;
            if (den.TimeOfDay == TimeSpan.Zero)
            {
                var endExclusive = den.Date.AddDays(1);
                q = q.Where(x => x.ThoiGian < endExclusive);
            }
            else
            {
                q = q.Where(x => x.ThoiGian <= den);
            }
        }

        return q;
    }
}
