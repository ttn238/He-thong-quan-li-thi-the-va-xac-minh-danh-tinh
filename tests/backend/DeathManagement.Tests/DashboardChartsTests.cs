using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

[Collection("Body access")]
public class DashboardChartsTests
{
    private sealed class FakeReportService : IReportService
    {
        private readonly OfficerDashboardSummaryDto? _officerSummary;
        public FakeReportService(OfficerDashboardSummaryDto? officerSummary = null)
            => _officerSummary = officerSummary;

        public Task<OfficerDashboardSummaryDto> GetOfficerDashboardAsync()
        {
            if (!AccessControl.IsAuthenticated)
                throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceReport, AuthorizationPolicies.ActionView);
            if (string.Equals(AccessControl.RoleCode, AuthorizationPolicies.RoleCitizen, StringComparison.OrdinalIgnoreCase))
                throw new ForbiddenException("Forbidden", AuthorizationPolicies.ResourceReport, AuthorizationPolicies.ActionView);
            return Task.FromResult(_officerSummary ?? new OfficerDashboardSummaryDto());
        }

        public Task<ExportFileResultDto> ExportToExcelCsvAsync(
            string dataset, string format = "csv", int? year = null, DateTime? fromDate = null, DateTime? toDate = null)
            => Task.FromResult(new ExportFileResultDto { Dataset = dataset, Format = format });

        public Task<ExportFileResultDto> ExportSummaryReportAsync(
            string dataset = ReportDatasets.ThongKe, int? year = null, DateTime? fromDate = null, DateTime? toDate = null, string? preparedBy = null)
            => Task.FromResult(new ExportFileResultDto { Dataset = dataset, Format = "pdf-html" });

        public Task<ThematicStatisticsDto> GetThematicStatisticsAsync(ThematicStatisticsFilterRequest? filter = null)
            => Task.FromResult(new ThematicStatisticsDto());

        public Task<DashboardChartsDto> GetDashboardChartsAsync(int? year = null)
        {
            AccessControl.RequireAny(
                (AuthorizationPolicies.ResourceReport, AuthorizationPolicies.ActionView),
                (AuthorizationPolicies.ResourceVerification, AuthorizationPolicies.ActionApprove));

            var y = year ?? 2026;
            if (y < 2000 || y > 2100)
                throw new ArgumentException("Năm không hợp lệ.", nameof(year));

            var months = Enumerable.Range(1, 12).Select(m => new MonthlyTrendPointDto
            {
                Thang = m,
                SoTinBao = m == 9 ? 5 : 0,
                SoThiTheTiepNhan = m == 9 ? 3 : 0,
                SoXacMinhThanhCong = m == 9 ? 2 : 0
            }).ToList();

            return Task.FromResult(new DashboardChartsDto
            {
                Nam = y,
                ThongKeTheoThang = months,
                PhanBoTrangThaiThiThe = ReportService.BuildStatusSlices(new Dictionary<string, int>
                {
                    ["DangXacMinh"] = 2,
                    ["DaXacDinh"] = 3,
                    ["DaBanGiao"] = 1,
                    ["DangLuuGiu"] = 4
                }),
                CongSuatTheoKhu =
                [
                    new ZoneOccupancyBarDto { Khu = "A", TongSucChua = 10, DangChua = 8, ConTrong = 2, TyLeLapDay = 80m },
                    new ZoneOccupancyBarDto { Khu = "B", TongSucChua = 8, DangChua = 2, ConTrong = 6, TyLeLapDay = 25m }
                ]
            });
        }
    }

    private static IDisposable WithPrincipal(string? role, params string[] perms)
    {
        var previous = AccessControl.PrincipalProvider;
        if (role == null)
        {
            AccessControl.PrincipalProvider = () => null;
        }
        else
        {
            var claims = new List<Claim> { new("sub", "1"), new("role", role) };
            claims.AddRange(perms.Select(p => new Claim("perm", p)));
            AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        }
        return new RestoreScope(previous);
    }

    private sealed class RestoreScope(Func<ClaimsPrincipal?> previous) : IDisposable
    {
        public void Dispose() => AccessControl.PrincipalProvider = previous;
    }

    [Fact]
    public void BuildStatusSlicesComputesCoreStatusesAndPercentagesAccurately()
    {
        var slices = ReportService.BuildStatusSlices(new Dictionary<string, int>
        {
            ["DangXacMinh"] = 2,
            ["DaXacDinh"] = 3,
            ["DaBanGiao"] = 1,
            ["DangLuuGiu"] = 4
        });

        Assert.Equal(4, slices.Count);
        Assert.Equal(20m, slices.First(s => s.TrangThai == "DangXacMinh").TyLePhanTram);
        Assert.Equal(30m, slices.First(s => s.TrangThai == "DaXacDinh").TyLePhanTram);
        Assert.Equal(10m, slices.First(s => s.TrangThai == "DaBanGiao").TyLePhanTram);
        Assert.Equal(40m, slices.First(s => s.TrangThai == "DangLuuGiu").TyLePhanTram);
    }

    [Fact]
    public async Task ReportControllerEnforcesRbacAndValidatesYear()
    {
        var controller = new ReportController(new FakeReportService());

        using (WithPrincipal("ADMIN", "REPORT:VIEW:ALL"))
        {
            var res = await controller.GetDashboardCharts(2026);
            var ok = Assert.IsType<OkObjectResult>(res.Result);
            var dto = Assert.IsType<DashboardChartsDto>(ok.Value);
            Assert.Equal(2026, dto.Nam);
            Assert.Equal(12, dto.ThongKeTheoThang.Count);
            Assert.Equal(5, dto.TongTinBaoNam);
            Assert.Equal(3, dto.TongThiTheNam);
            Assert.Equal(2, dto.TongXacMinhThanhCongNam);
            Assert.Equal(2, dto.CongSuatTheoKhu.Count);

            Assert.IsType<BadRequestObjectResult>((await controller.GetDashboardCharts(1999)).Result);
        }

        using (WithPrincipal("NGUOI_DUYET", "VERIFICATION:APPROVE:ALL"))
        {
            Assert.IsType<OkObjectResult>((await controller.GetDashboardCharts(2026)).Result);
        }

        using (WithPrincipal("NGUOI_DAN", "INCIDENT:CREATE:OWN"))
        {
            var res = await controller.GetDashboardCharts(2026);
            var forbidden = Assert.IsType<ObjectResult>(res.Result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        using (WithPrincipal(null))
        {
            Assert.IsType<UnauthorizedObjectResult>((await controller.GetDashboardCharts(2026)).Result);
        }
    }

    [Fact]
    [Trait("Category", "LocalDatabase")]
    public async Task SqlServerGetDashboardChartsLoadsRealDatabaseMetrics()
    {
        var connection = Environment.GetEnvironmentVariable("QLTT_TEST_DB");
        if (connection == null) return;

        using var _ = WithPrincipal("ADMIN", "REPORT:VIEW:ALL");
        await using var db = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connection).Options);

        var service = new ReportService(db);
        var data = await service.GetDashboardChartsAsync(DateTime.Now.Year);

        Assert.Equal(12, data.ThongKeTheoThang.Count);
        Assert.True(data.PhanBoTrangThaiThiThe.Count >= 4);
        Assert.NotNull(data.CongSuatTheoKhu);
    }

    [Fact]
    public async Task OfficerDashboard_AllowsOfficerAndAdmin_DeniesCitizenAndAnonymous()
    {
        var controller = new ReportController(new FakeReportService(new OfficerDashboardSummaryDto
        {
            TinBaoChoTiepNhan = 3,
            ThiTheDangXuLy = 4,
            MatTichDangTim = 5,
            ThiTheDaXacDinh = 2,
            TongThiThe = 6,
            ViTriTrong = 10,
            XacMinhChoDuyet = 1
        }));

        using (WithPrincipal("CONG_AN", "BODY:VIEW:ALL"))
        {
            var ok = Assert.IsType<OkObjectResult>((await controller.GetOfficerDashboard()).Result);
            var dto = Assert.IsType<OfficerDashboardSummaryDto>(ok.Value);
            Assert.Equal(3, dto.TinBaoChoTiepNhan);
            Assert.Equal(10, dto.ViTriTrong);
            Assert.Equal(1, dto.XacMinhChoDuyet);
        }

        using (WithPrincipal("ADMIN", "REPORT:VIEW:ALL"))
        {
            Assert.IsType<OkObjectResult>((await controller.GetOfficerDashboard()).Result);
        }

        var realService = new ReportService();
        using (WithPrincipal("NGUOI_DAN", "INCIDENT:CREATE:OWN"))
        {
            await Assert.ThrowsAsync<ForbiddenException>(() => realService.GetOfficerDashboardAsync());
            var forbidden = Assert.IsType<ObjectResult>((await controller.GetOfficerDashboard()).Result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        using (WithPrincipal(null))
        {
            await Assert.ThrowsAsync<UnauthenticatedException>(() => realService.GetOfficerDashboardAsync());
            Assert.IsType<UnauthorizedObjectResult>((await controller.GetOfficerDashboard()).Result);
        }
    }
}
