using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[CollectionDefinition("Report statistics tests", DisableParallelization = true)]
public class ReportStatisticsCollection { }

[Collection("Report statistics tests")]
public class ReportStatisticsTests
{
    private static void SetUser(string userId, string role, string perm)
    {
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim("sub", userId),
                new Claim("role", role),
                new Claim("perm", perm)
            }, "test"));
    }

    [Fact]
    public async Task GetThematicStatistics_WithoutPermission_ThrowsForbidden()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("99", "NGUOI_DAN", "MISSING_PERSON:VIEW:OWN");
        try
        {
            var svc = new ReportService(_ => Task.FromResult(new ThematicStatisticsDto()));
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.GetThematicStatisticsAsync());
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public async Task GetThematicStatistics_InvalidDateRange_ThrowsArgumentException()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "REPORT:VIEW:ALL");
        try
        {
            var svc = new ReportService(_ => Task.FromResult(new ThematicStatisticsDto()));
            var filter = new ThematicStatisticsFilterRequest
            {
                TuNgay = new DateTime(2026, 12, 10),
                DenNgay = new DateTime(2026, 12, 01)
            };
            await Assert.ThrowsAsync<ArgumentException>(() => svc.GetThematicStatisticsAsync(filter));
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }

    [Fact]
    public void ThematicStatisticsDto_ComputesRatesAccurately()
    {
        var dto = new ThematicStatisticsDto
        {
            TongThiThe = 20,
            ThiTheDaXacDinh = 15,
            ThiTheChuaXacDinh = 5,
            TongNguoiMatTich = 40,
            MatTichDaTimThay = 10,
            TongCapDoiSanh = 10,
            CapDoiSanhChuyenXacMinh = 6,
            TongPhienXacMinh = 8,
            XacMinhKhop = 6
        };

        Assert.Equal(75.0m, dto.TyLeXacDinhDanhTinh);
        Assert.Equal(25.0m, dto.TyLeTimThay);
        Assert.Equal(60.0m, dto.TyLeDoiSanhThanhCong);
        Assert.Equal(75.0m, dto.TyLeXacMinhThanhCong);
    }

    [Fact]
    public async Task Controller_GetThematicStatistics_ReturnsOkWithData()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "REPORT:VIEW:ALL");
        try
        {
            var expected = new ThematicStatisticsDto
            {
                DiaBan = "Hà Nội",
                TongTinBao = 12,
                TongThiThe = 8,
                ThiTheChuaXacDinh = 3,
                ThiTheDaXacDinh = 5,
                TongPhienXacMinh = 4,
                XacMinhKhop = 3
            };
            var svc = new ReportService(f =>
            {
                Assert.Equal("Hà Nội", f.DiaBan);
                return Task.FromResult(expected);
            });
            var ctrl = new ReportController(svc);
            var res = await ctrl.GetThematicStatistics(new ThematicStatisticsFilterRequest { DiaBan = "Hà Nội" });
            var ok = Assert.IsType<OkObjectResult>(res.Result);
            var dto = Assert.IsType<ThematicStatisticsDto>(ok.Value);
            Assert.Equal(12, dto.TongTinBao);
            Assert.Equal(62.5m, dto.TyLeXacDinhDanhTinh);
        }
        finally { AccessControl.PrincipalProvider = prev; }
    }
}
