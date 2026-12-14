using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

/// <summary>
/// Bộ kiểm thử cho Task 11.1 — Action Log (QLTT-111):
/// - Entity AuditLog (NhatKyHeThong) &amp; LoginHistory (LichSuDangNhap)
/// - Bộ lọc theo MaTaiKhoan, HanhDong, DoiTuongTacDong, TuNgay/DenNgay
/// - Phân quyền chỉ Quản trị viên (ADMIN + AUDIT:VIEW)
/// </summary>
[Collection("Body access")]
public sealed class AuditLogTests : IDisposable
{
    private readonly Func<ClaimsPrincipal?> _previousProvider;

    public AuditLogTests()
    {
        _previousProvider = AccessControl.PrincipalProvider;
    }

    public void Dispose()
    {
        AccessControl.PrincipalProvider = _previousProvider;
    }

    private static void SetRole(string roleCode, long userId = 1)
    {
        AccessControl.PrincipalProvider = () =>
        {
            var claims = new List<Claim>
            {
                new(JwtTokenService.ClaimSub, userId.ToString()),
                new(JwtTokenService.ClaimRole, roleCode)
            };
            foreach (var perm in AuthorizationPolicies.BuildPermissionClaims(roleCode))
                claims.Add(new Claim(JwtTokenService.ClaimPerm, perm));

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        };
    }

    private sealed class FakeAuditLogRepository : IAuditLogRepository
    {
        public List<AuditLogDto> AuditItems { get; set; } = [];
        public List<LoginHistoryDto> LoginItems { get; set; } = [];
        public AuditLogFilterOptionsDto Options { get; set; } = new();
        public List<AuditLogFilterRequest> RecordedAuditFilters { get; } = [];
        public List<LoginHistoryFilterRequest> RecordedLoginFilters { get; } = [];

        public Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter)
        {
            RecordedAuditFilters.Add(filter);
            var q = AuditItems.AsEnumerable();

            if (filter.MaTaiKhoan.HasValue)
                q = q.Where(x => x.MaTaiKhoan == filter.MaTaiKhoan.Value);
            if (!string.IsNullOrWhiteSpace(filter.HanhDong))
                q = q.Where(x => x.HanhDong.Contains(filter.HanhDong.Trim(), StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(filter.DoiTuongTacDong))
                q = q.Where(x => x.DoiTuongTacDong != null && x.DoiTuongTacDong.Contains(filter.DoiTuongTacDong.Trim(), StringComparison.OrdinalIgnoreCase));
            if (filter.TuNgay.HasValue)
                q = q.Where(x => x.ThoiGian >= filter.TuNgay.Value);
            if (filter.DenNgay.HasValue)
            {
                var end = filter.DenNgay.Value.TimeOfDay == TimeSpan.Zero
                    ? filter.DenNgay.Value.Date.AddDays(1)
                    : filter.DenNgay.Value.AddTicks(1);
                q = q.Where(x => x.ThoiGian < end);
            }

            var list = q.OrderByDescending(x => x.ThoiGian).ToList();
            return Task.FromResult(new PagedResult<AuditLogDto>
            {
                Items = list.Skip((filter.PageIndex - 1) * filter.PageSize).Take(filter.PageSize).ToList(),
                TotalCount = list.Count,
                PageIndex = filter.PageIndex,
                PageSize = filter.PageSize
            });
        }

        public Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter)
        {
            RecordedLoginFilters.Add(filter);
            var q = LoginItems.AsEnumerable();

            if (filter.MaTaiKhoan.HasValue)
                q = q.Where(x => x.MaTaiKhoan == filter.MaTaiKhoan.Value);
            if (!string.IsNullOrWhiteSpace(filter.TenDangNhap))
                q = q.Where(x => x.TenDangNhap.Contains(filter.TenDangNhap.Trim(), StringComparison.OrdinalIgnoreCase));
            if (filter.ThanhCong.HasValue)
                q = q.Where(x => x.ThanhCong == filter.ThanhCong.Value);

            var list = q.OrderByDescending(x => x.ThoiGian).ToList();
            return Task.FromResult(new PagedResult<LoginHistoryDto>
            {
                Items = list.Skip((filter.PageIndex - 1) * filter.PageSize).Take(filter.PageSize).ToList(),
                TotalCount = list.Count,
                PageIndex = filter.PageIndex,
                PageSize = filter.PageSize
            });
        }

        public Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync() => Task.FromResult(Options);

        public Task<CaseTimelineResponseDto> GetCaseHistoryTimelineAsync(long? maHoSoThiThe, long? maTinBao)
            => Task.FromResult(new CaseTimelineResponseDto { MaHoSoThiThe = maHoSoThiThe, MaTinBao = maTinBao });
    }

    [Fact]
    public void EntitiesAndDbContextMappings_MatchSchemaAndTriggers()
    {
        Assert.Equal("Thêm mới", AuditLog.GetActionLabel(AuditLog.ActionInsert));
        Assert.Equal("Từ chối truy cập", AuditLog.GetActionLabel(AuditLog.ActionAccessDenied));
        Assert.Equal("Đăng nhập thành công", AuditLog.GetActionLabel(AuditLog.ActionLoginSuccess));
        Assert.Equal("Tải ảnh lên", AuditLog.GetActionLabel("TAI_ANH#12 (ThiThe_KhuonMat)"));

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=QL_XACMINHTHITHE;Trusted_Connection=True;")
            .Options;
        using var db = new ApplicationDbContext(options);

        var auditEntity = db.Model.FindEntityType(typeof(AuditLog));
        Assert.NotNull(auditEntity);
        Assert.Equal("NhatKyHeThong", auditEntity!.GetTableName());
        Assert.Contains(auditEntity.GetDeclaredTriggers(), t => t.ModelName == "trg_NhatKy_ChiThem");

        var loginEntity = db.Model.FindEntityType(typeof(LoginHistory));
        Assert.NotNull(loginEntity);
        Assert.Equal("LichSuDangNhap", loginEntity!.GetTableName());
        Assert.NotNull(loginEntity.FindProperty(nameof(LoginHistory.MaLichSu)));
        Assert.NotNull(loginEntity.FindProperty(nameof(LoginHistory.ThanhCong)));
    }

    [Fact]
    public void RepositoryQueries_TranslateAllFilterCriteriaToSql()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=QL_XACMINHTHITHE;Trusted_Connection=True;")
            .Options;
        using var db = new ApplicationDbContext(options);

        var auditSql = AuditLogRepository.BuildAuditLogQuery(db, new AuditLogFilterRequest
        {
            MaTaiKhoan = 2,
            HanhDong = "UPDATE",
            DoiTuongTacDong = "HoSoThiThe#",
            TuNgay = new DateTime(2026, 12, 1),
            DenNgay = new DateTime(2026, 12, 10),
            Keyword = "admin"
        }).ToQueryString();

        Assert.Contains("[NhatKyHeThong]", auditSql);
        Assert.Contains("MaTaiKhoan", auditSql);
        Assert.Contains("HanhDong", auditSql);
        Assert.Contains("DoiTuongTacDong", auditSql);
        Assert.Contains("ThoiGian", auditSql);

        var loginSql = AuditLogRepository.BuildLoginHistoryQuery(db, new LoginHistoryFilterRequest
        {
            TenDangNhap = "canbo01",
            ThanhCong = false,
            TuNgay = new DateTime(2026, 12, 1),
            DenNgay = new DateTime(2026, 12, 10)
        }).ToQueryString();

        Assert.Contains("[LichSuDangNhap]", loginSql);
        Assert.Contains("TenDangNhap", loginSql);
        Assert.Contains("ThanhCong", loginSql);
        Assert.Contains("ThoiGian", loginSql);
    }

    [Fact]
    public async Task AuditLogService_AdminQueriesAndFilters_ReturnExpectedResults()
    {
        SetRole(AuthorizationPolicies.RoleAdmin, userId: 1);
        var repo = new FakeAuditLogRepository
        {
            AuditItems =
            [
                new AuditLogDto
                {
                    MaNhatKy = 1,
                    HanhDong = AuditLog.ActionInsert,
                    DoiTuongTacDong = "TinBao#1",
                    MaTaiKhoan = 2,
                    TenDangNhap = "canbo01",
                    HoTenNguoiThucHien = "Nguyễn Văn An",
                    ThoiGian = new DateTime(2026, 12, 10, 9, 0, 0)
                },
                new AuditLogDto
                {
                    MaNhatKy = 2,
                    HanhDong = AuditLog.ActionAccessDenied,
                    DoiTuongTacDong = "BODY:DELETE",
                    MaTaiKhoan = 5,
                    TenDangNhap = "dan01",
                    HoTenNguoiThucHien = "Phạm Thị Duyên",
                    ThoiGian = new DateTime(2026, 12, 10, 14, 0, 0)
                }
            ],
            LoginItems =
            [
                new LoginHistoryDto
                {
                    MaLichSu = 10,
                    TenDangNhap = "admin",
                    MaTaiKhoan = 1,
                    ThanhCong = true,
                    DiaChiIP = "127.0.0.1",
                    ThoiGian = new DateTime(2026, 12, 10, 8, 0, 0)
                },
                new LoginHistoryDto
                {
                    MaLichSu = 11,
                    TenDangNhap = "canbo01",
                    MaTaiKhoan = null,
                    ThanhCong = false,
                    LyDoThatBai = "Sai mật khẩu",
                    DiaChiIP = "127.0.0.1",
                    ThoiGian = new DateTime(2026, 12, 10, 8, 5, 0)
                }
            ]
        };
        var service = new AuditLogService(repo);

        var filteredAudit = await service.GetAuditLogsAsync(new AuditLogFilterRequest
        {
            MaTaiKhoan = 5,
            HanhDong = AuditLog.ActionAccessDenied,
            DoiTuongTacDong = "BODY:",
            TuNgay = new DateTime(2026, 12, 10),
            DenNgay = new DateTime(2026, 12, 10)
        });
        Assert.Single(filteredAudit.Items);
        Assert.Equal(2L, filteredAudit.Items.First().MaNhatKy);

        var failedLogins = await service.GetLoginHistoryAsync(new LoginHistoryFilterRequest
        {
            ThanhCong = false,
            TenDangNhap = "canbo"
        });
        Assert.Single(failedLogins.Items);
        Assert.Equal("Sai mật khẩu", failedLogins.Items.First().LyDoThatBai);
    }

    [Theory]
    [InlineData(AuthorizationPolicies.RoleOfficer)]
    [InlineData(AuthorizationPolicies.RoleApprover)]
    [InlineData(AuthorizationPolicies.RoleMorgue)]
    [InlineData(AuthorizationPolicies.RoleCitizen)]
    public async Task AuditLogService_NonAdminRoles_ThrowForbidden(string role)
    {
        SetRole(role);
        var service = new AuditLogService(new FakeAuditLogRepository());

        await Assert.ThrowsAsync<ForbiddenException>(() => service.GetAuditLogsAsync(new AuditLogFilterRequest()));
        await Assert.ThrowsAsync<ForbiddenException>(() => service.GetLoginHistoryAsync(new LoginHistoryFilterRequest()));
        await Assert.ThrowsAsync<ForbiddenException>(() => service.GetFilterOptionsAsync());
    }

    [Fact]
    public async Task AuditLogService_InvalidRangeOrPaging_ThrowsArgumentException()
    {
        SetRole(AuthorizationPolicies.RoleAdmin);
        var service = new AuditLogService(new FakeAuditLogRepository());

        await Assert.ThrowsAsync<ArgumentException>(() => service.GetAuditLogsAsync(new AuditLogFilterRequest
        {
            TuNgay = new DateTime(2026, 12, 11),
            DenNgay = new DateTime(2026, 12, 10)
        }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetAuditLogsAsync(new AuditLogFilterRequest { PageIndex = 0 }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetLoginHistoryAsync(new LoginHistoryFilterRequest { PageSize = 101 }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.GetAuditLogsAsync(new AuditLogFilterRequest { MaTaiKhoan = 0 }));
    }

    [Fact]
    public async Task AuditLogController_Endpoints_ReturnExpectedOkAndBadRequest()
    {
        SetRole(AuthorizationPolicies.RoleAdmin);
        var repo = new FakeAuditLogRepository
        {
            AuditItems = [new AuditLogDto { MaNhatKy = 1, HanhDong = "INSERT", DoiTuongTacDong = "HoSoThiThe#1" }],
            LoginItems = [new LoginHistoryDto { MaLichSu = 2, TenDangNhap = "admin", ThanhCong = true }],
            Options = new AuditLogFilterOptionsDto
            {
                Actors = [new AuditActorOptionDto { MaTaiKhoan = 1, TenDangNhap = "admin", HoTen = "Quản trị viên" }],
                Actions = ["INSERT", "UPDATE"]
            }
        };
        var controller = new AuditLogController(new AuditLogService(repo));

        var auditRes = await controller.GetAuditLogs(new AuditLogFilterRequest());
        var auditOk = Assert.IsType<OkObjectResult>(auditRes.Result);
        var auditPayload = Assert.IsType<PagedResult<AuditLogDto>>(auditOk.Value);
        Assert.Single(auditPayload.Items);

        var loginRes = await controller.GetLoginHistory(new LoginHistoryFilterRequest());
        var loginOk = Assert.IsType<OkObjectResult>(loginRes.Result);
        var loginPayload = Assert.IsType<PagedResult<LoginHistoryDto>>(loginOk.Value);
        Assert.Single(loginPayload.Items);

        var optRes = await controller.GetFilterOptions();
        var optOk = Assert.IsType<OkObjectResult>(optRes.Result);
        var optPayload = Assert.IsType<AuditLogFilterOptionsDto>(optOk.Value);
        Assert.Single(optPayload.Actors);

        var badRes = await controller.GetAuditLogs(new AuditLogFilterRequest { PageIndex = -1 });
        Assert.IsType<BadRequestObjectResult>(badRes.Result);
    }
}
