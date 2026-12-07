using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Forms;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[Collection("Storage access")]
public class MortuaryOverviewTests
{
    private sealed class FakeMortuaryStorageRepository : IStorageRepository
    {
        public List<StorageLocationStatusDto> ViewRows { get; } = new();

        public Task<List<StorageLocationStatusDto>> GetLocationStatusesAsync() =>
            Task.FromResult(ViewRows.ToList());

        public Task<PagedResult<StorageLocation>> GetPagedListAsync(StorageLocationFilterRequest filter) =>
            throw new NotImplementedException();
        public Task<List<StorageLocation>> GetAllAsync() => throw new NotImplementedException();
        public Task<StorageLocation?> GetByIdAsync(int id) => throw new NotImplementedException();
        public Task<bool> ExistsAsync(string khu, string tu, string ngan, int? excludeId = null) => throw new NotImplementedException();
        public Task<bool> HasStorageHistoryAsync(int id) => throw new NotImplementedException();
        public Task<StorageLocation> AddAsync(StorageLocation location) => throw new NotImplementedException();
        public Task UpdateAsync(StorageLocation location) => throw new NotImplementedException();
        public Task DeleteAsync(StorageLocation location) => throw new NotImplementedException();
        public Task<List<string>> GetDistinctKhuListAsync() => throw new NotImplementedException();
        public Task<List<string>> GetDistinctTuListAsync(string? khu = null) => throw new NotImplementedException();
        public Task<List<StorageZoneDto>> GetZonesSummaryAsync() => throw new NotImplementedException();
        public Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu) => throw new NotImplementedException();
        public Task<StorageZoneDto?> GetZoneSummaryAsync(string khu) => throw new NotImplementedException();
        public Task<List<StorageMapCompartmentDto>> GetCompartmentMapAsync() => throw new NotImplementedException();
        public Task<StorageLocation?> GetCurrentLocationByBodyIdAsync(long maHoSoThiThe) => throw new NotImplementedException();
        public Task MoveBodyToLocationAsync(long maHoSoThiThe, int maViTriMoi, long maTaiKhoan, string lyDoDiChuyen, StorageLocation? viTriCu, StorageLocation viTriMoi) => throw new NotImplementedException();

        public Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null) =>
            Task.FromResult(new List<StorageLocationAvailabilityDto>());

        public Task<StorageLocationAvailabilityDto?> GetLocationAvailabilityAsync(int maViTri) =>
            Task.FromResult<StorageLocationAvailabilityDto?>(null);

        public Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null) =>
            Task.FromResult(new List<AvailableStorageLocationDto>());

        public Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(long maHoSoThiThe, int maViTri, long maTaiKhoan) =>
            throw new NotSupportedException();    }

    private static ClaimsPrincipal BuildPrincipalForRole(string roleCode)
    {
        var claims = new List<Claim>
        {
            new(JwtTokenService.ClaimSub, "10"),
            new(JwtTokenService.ClaimRole, roleCode)
        };

        foreach (var perm in AuthorizationPolicies.BuildPermissionClaims(roleCode))
        {
            claims.Add(new Claim(JwtTokenService.ClaimPerm, perm));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    [Fact]
    public void MortuarySummaryDto_CalculatesOccupancyRateAndAlertsAccurately()
    {
        var empty = new MortuarySummaryDto();
        Assert.Equal(0, empty.TiLeLapDay);
        Assert.Equal(0, empty.SoChoConTrong);
        Assert.False(empty.DaDay);
        Assert.Equal("BinhThuong", empty.MucDoCanhBao);
        Assert.Equal("#1fa971", empty.MauCanhBao);

        var warning = new MortuarySummaryDto
        {
            TongSucChua = 10,
            SoLuongThiTheDangLuuGiu = 8
        };
        Assert.Equal(80.0, warning.TiLeLapDay);
        Assert.Equal(2, warning.SoChoConTrong);
        Assert.False(warning.DaDay);
        Assert.Equal("CanhBao", warning.MucDoCanhBao);
        Assert.Equal("#d97706", warning.MauCanhBao);

        var full = new MortuarySummaryDto
        {
            TongSucChua = 6,
            SoLuongThiTheDangLuuGiu = 6
        };
        Assert.Equal(100.0, full.TiLeLapDay);
        Assert.Equal(0, full.SoChoConTrong);
        Assert.True(full.DaDay);
        Assert.Equal("DaDay", full.MucDoCanhBao);
        Assert.Equal("#c0392b", full.MauCanhBao);
    }

    [Fact]
    public async Task MortuaryService_GetOverviewAsync_AggregatesViewRowsCorrectly()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleMorgue);
        try
        {
            var repo = new FakeMortuaryStorageRepository();
            // Khu A: Tủ A01 (2 ngăn, cả 2 đều đang giữ 1 thi thể), Tủ A02 (1 ngăn trống)
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1, DangChua = 1, ConTrong = 0, TrangThaiViTri = "DangLuuGiu" });
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1, DangChua = 1, ConTrong = 0, TrangThaiViTri = "DangLuuGiu" });
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 3, Khu = "A", Tu = "A02", Ngan = "N01", SucChua = 1, DangChua = 0, ConTrong = 1, TrangThaiViTri = "Trong" });
            // Khu B: Tủ A01 (trùng tên tủ với Khu A nhưng khác khu!), sức chứa 2, đang chứa 1
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 4, Khu = "B", Tu = "A01", Ngan = "N01", SucChua = 2, DangChua = 1, ConTrong = 1, TrangThaiViTri = "Trong" });

            var service = new MortuaryService(repo);
            var overview = await service.GetOverviewAsync();

            Assert.Equal(2, overview.TongSoKhuVuc);
            Assert.Equal(3, overview.TongSoTu);
            Assert.Equal(4, overview.TongSoNgan);
            Assert.Equal(5, overview.TongSucChua);
            Assert.Equal(3, overview.SoLuongThiTheDangLuuGiu);
            Assert.Equal(2, overview.SoNganDangDung);
            Assert.Equal(2, overview.SoNganConTrong);
            Assert.Equal(2, overview.SoChoConTrong);
            Assert.Equal(60.0, overview.TiLeLapDay);
            Assert.False(overview.DaDay);
            Assert.Equal("BinhThuong", overview.MucDoCanhBao);
            Assert.Equal(2, overview.ChiTietTheoKhu.Count);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Theory]
    [InlineData(AuthorizationPolicies.RoleMorgue)]
    [InlineData(AuthorizationPolicies.RoleOfficer)]
    [InlineData(AuthorizationPolicies.RoleApprover)]
    [InlineData(AuthorizationPolicies.RoleAdmin)]
    public async Task MortuaryService_GetOverviewAsync_AllowsAuthorizedRoles(string roleCode)
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(roleCode);
        try
        {
            var repo = new FakeMortuaryStorageRepository();
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1, DangChua = 1, ConTrong = 0, TrangThaiViTri = "DangLuuGiu" });

            var service = new MortuaryService(repo);
            var overview = await service.GetOverviewAsync();

            Assert.Equal(1, overview.TongSoNgan);
            Assert.Equal(100.0, overview.TiLeLapDay);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task MortuaryService_GetOverviewAsync_DeniesCitizenAndUnauthenticated()
    {
        var previous = AccessControl.PrincipalProvider;
        try
        {
            var repo = new FakeMortuaryStorageRepository();
            var service = new MortuaryService(repo);

            AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleCitizen);
            await Assert.ThrowsAsync<ForbiddenException>(() => service.GetOverviewAsync());

            AccessControl.PrincipalProvider = () => null;
            await Assert.ThrowsAsync<UnauthenticatedException>(() => service.GetOverviewAsync());
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task StorageController_GetOverview_ReturnsOkWithMortuarySummary()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleOfficer);
        try
        {
            var repo = new FakeMortuaryStorageRepository();
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1, DangChua = 0, ConTrong = 1, TrangThaiViTri = "Trong" });
            repo.ViewRows.Add(new StorageLocationStatusDto { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1, DangChua = 1, ConTrong = 0, TrangThaiViTri = "DangLuuGiu" });

            var storageService = new StorageService(repo);
            var mortuaryService = new MortuaryService(repo);
            var controller = new StorageController(storageService, mortuaryService);

            var actionResult = await controller.GetOverview();
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var summary = Assert.IsType<MortuarySummaryDto>(okResult.Value);

            Assert.Equal(1, summary.TongSoKhuVuc);
            Assert.Equal(1, summary.TongSoTu);
            Assert.Equal(2, summary.TongSoNgan);
            Assert.Equal(1, summary.SoNganDangDung);
            Assert.Equal(1, summary.SoNganConTrong);
            Assert.Equal(50.0, summary.TiLeLapDay);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public void MortuaryKpiStrip_BindsSummaryWithoutThrowing()
    {
        using var strip = new MortuaryKpiStrip();
        var summary = new MortuarySummaryDto
        {
            TongSoKhuVuc = 2,
            TongSoTu = 4,
            TongSoNgan = 10,
            TongSucChua = 10,
            SoLuongThiTheDangLuuGiu = 8,
            SoNganDangDung = 8,
            SoNganConTrong = 2
        };

        strip.Bind(summary);
        strip.SetError();
    }
}
