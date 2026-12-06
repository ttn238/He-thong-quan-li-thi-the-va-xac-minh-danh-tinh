using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[Collection("Storage access")]
public class MoveStorageTests
{
    private sealed class FakeMoveStorageRepository : IStorageRepository
    {
        public List<StorageLocation> Locations { get; } = new();
        public List<(long MaHoSoThiThe, int MaViTri, DateTime ThoiGian, string? LyDo)> History { get; } = new();
        public List<(long MaTaiKhoan, string HanhDong, string DoiTuong)> AuditLogs { get; } = new();

        public Task<StorageLocation?> GetByIdAsync(int id) =>
            Task.FromResult(Locations.FirstOrDefault(x => x.MaViTri == id));

        public Task<StorageLocation?> GetCurrentLocationByBodyIdAsync(long maHoSoThiThe)
        {
            var latest = History
                .Where(h => h.MaHoSoThiThe == maHoSoThiThe)
                .OrderByDescending(h => h.ThoiGian)
                .FirstOrDefault();

            if (latest.MaHoSoThiThe == 0)
                return Task.FromResult<StorageLocation?>(null);

            return Task.FromResult(Locations.FirstOrDefault(x => x.MaViTri == latest.MaViTri));
        }

        public Task MoveBodyToLocationAsync(
            long maHoSoThiThe,
            int maViTriMoi,
            long maTaiKhoan,
            string lyDoDiChuyen,
            StorageLocation? viTriCu,
            StorageLocation viTriMoi)
        {
            // Mô phỏng hành vi sp_XepViTri + trg_LichSuLuuTru_KiemTra + v_ViTriHienTai
            var currentStatuses = GetStatusesSnapshot();
            var targetStatus = currentStatuses.First(x => x.MaViTri == maViTriMoi);
            if (targetStatus.DangChua >= targetStatus.SucChua)
                throw new InvalidOperationException("Ngăn đã đầy, không đủ sức chứa.");

            History.Add((maHoSoThiThe, maViTriMoi, DateTime.Now.AddMilliseconds(History.Count + 1), lyDoDiChuyen));
            AuditLogs.Add((maTaiKhoan, "DieuChuyenViTri", $"HoSoThiThe#{maHoSoThiThe}: {viTriCu?.MaViTri} -> {maViTriMoi} | LyDo: {lyDoDiChuyen}"));
            return Task.CompletedTask;
        }

        public Task<List<StorageLocationStatusDto>> GetLocationStatusesAsync() =>
            Task.FromResult(GetStatusesSnapshot());

        private List<StorageLocationStatusDto> GetStatusesSnapshot()
        {
            var currentByBody = History
                .GroupBy(h => h.MaHoSoThiThe)
                .Select(g => g.OrderByDescending(x => x.ThoiGian).First())
                .ToList();

            return Locations.Select(loc =>
            {
                var dangChua = currentByBody.Count(x => x.MaViTri == loc.MaViTri);
                return new StorageLocationStatusDto
                {
                    MaViTri = loc.MaViTri,
                    Khu = loc.Khu,
                    Tu = loc.Tu,
                    Ngan = loc.Ngan,
                    SucChua = loc.SucChua,
                    DangChua = dangChua,
                    ConTrong = loc.SucChua - dangChua,
                    TrangThaiViTri = dangChua >= loc.SucChua ? "DangLuuGiu" : "Trong"
                };
            }).ToList();
        }

        public Task<List<StorageMapCompartmentDto>> GetCompartmentMapAsync()
        {
            var currentByBody = History
                .GroupBy(h => h.MaHoSoThiThe)
                .Select(g => g.OrderByDescending(x => x.ThoiGian).First())
                .ToList();
            return Task.FromResult(Locations.Select(loc =>
            {
                var occ = currentByBody.Where(x => x.MaViTri == loc.MaViTri).ToList();
                return new StorageMapCompartmentDto
                {
                    MaViTri = loc.MaViTri, Khu = loc.Khu, Tu = loc.Tu, Ngan = loc.Ngan,
                    SucChua = loc.SucChua, DangChua = occ.Count, ConTrong = loc.SucChua - occ.Count,
                    ThiTheDangLuuGiu = occ.Select(o => new StorageMapOccupantDto
                        { MaHoSoThiThe = o.MaHoSoThiThe, ThoiGianTiepNhan = o.ThoiGian }).ToList()
                };
            }).ToList());
        }

        public Task<PagedResult<StorageLocation>> GetPagedListAsync(StorageLocationFilterRequest filter) => throw new NotImplementedException();
        public Task<List<StorageLocation>> GetAllAsync() => throw new NotImplementedException();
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
            new(JwtTokenService.ClaimSub, "7"),
            new(JwtTokenService.ClaimRole, roleCode)
        };

        foreach (var perm in AuthorizationPolicies.BuildPermissionClaims(roleCode))
        {
            claims.Add(new Claim(JwtTokenService.ClaimPerm, perm));
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    [Fact]
    public async Task MoveBodyAsync_UpdatesOldAndNewCompartmentCapacityAndLogsReason()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleMorgue);
        try
        {
            var repo = new FakeMoveStorageRepository();
            repo.Locations.Add(new StorageLocation { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1 });
            repo.Locations.Add(new StorageLocation { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1 });
            // Thi thể #100 đang ở ngăn #1
            repo.History.Add((100, 1, DateTime.Now.AddMinutes(-10), null));

            var service = new StorageService(repo);
            var result = await service.MoveBodyAsync(new MoveStorageRequest
            {
                MaHoSoThiThe = 100,
                MaViTriMoi = 2,
                LyDoDiChuyen = "Bảo trì ngăn lạnh"
            });

            Assert.Equal(100, result.MaHoSoThiThe);
            Assert.Equal(1, result.MaViTriCu);
            Assert.Equal("A - A01 - N01", result.ViTriCuHienThi);
            Assert.Equal(2, result.MaViTriMoi);
            Assert.Equal("A - A01 - N02", result.ViTriMoiHienThi);
            Assert.Equal("Bảo trì ngăn lạnh", result.LyDoDiChuyen);

            // Kiểm tra v_ViTriHienTai & v_TinhTrangViTri sau điều chuyển
            var currentLoc = await repo.GetCurrentLocationByBodyIdAsync(100);
            Assert.NotNull(currentLoc);
            Assert.Equal(2, currentLoc!.MaViTri);

            var statuses = await repo.GetLocationStatusesAsync();
            var oldSlot = statuses.First(x => x.MaViTri == 1);
            var newSlot = statuses.First(x => x.MaViTri == 2);

            Assert.Equal(0, oldSlot.DangChua);
            Assert.Equal(1, oldSlot.ConTrong); // Ngăn cũ tự động tăng chỗ trống lên 1
            Assert.Equal("Trong", oldSlot.TrangThaiViTri);

            Assert.Equal(1, newSlot.DangChua); // Ngăn mới ghi nhận thi thể chuyển đến
            Assert.Equal(0, newSlot.ConTrong);
            Assert.Equal("DangLuuGiu", newSlot.TrangThaiViTri);

            // Lịch sử lưu trữ + nhật ký ghi vết đầy đủ kèm lý do
            Assert.Equal(2, repo.History.Count);
            Assert.Single(repo.AuditLogs);
            Assert.Contains("Bảo trì ngăn lạnh", repo.AuditLogs[0].DoiTuong);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task MoveBodyAsync_RequiresReasonAndValidDifferentTarget()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleOfficer);
        try
        {
            var repo = new FakeMoveStorageRepository();
            repo.Locations.Add(new StorageLocation { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1 });
            repo.Locations.Add(new StorageLocation { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1 });
            repo.History.Add((100, 1, DateTime.Now.AddMinutes(-5), null));

            var service = new StorageService(repo);

            // Thiếu lý do điều chuyển
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.MoveBodyAsync(new MoveStorageRequest
            {
                MaHoSoThiThe = 100,
                MaViTriMoi = 2,
                LyDoDiChuyen = "   "
            }));

            // Điều chuyển vào chính ngăn hiện tại
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.MoveBodyAsync(new MoveStorageRequest
            {
                MaHoSoThiThe = 100,
                MaViTriMoi = 1,
                LyDoDiChuyen = "Chuyển khu chuyên biệt"
            }));

            // Ngăn mới không tồn tại
            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.MoveBodyAsync(new MoveStorageRequest
            {
                MaHoSoThiThe = 100,
                MaViTriMoi = 999,
                LyDoDiChuyen = "Chuyển khu chuyên biệt"
            }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task GetStorageMapAsync_ColorsAndSelectionReflectViewData_AndUpdateAfterMove()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleOfficer);
        try
        {
            var repo = new FakeMoveStorageRepository();
            repo.Locations.Add(new StorageLocation { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1 });
            repo.Locations.Add(new StorageLocation { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 2 });
            repo.Locations.Add(new StorageLocation { MaViTri = 3, Khu = "A", Tu = "A02", Ngan = "N01", SucChua = 1 });
            repo.Locations.Add(new StorageLocation { MaViTri = 4, Khu = "B", Tu = "B01", Ngan = "N01", SucChua = 1 });
            repo.History.Add((100, 1, DateTime.Now.AddMinutes(-10), null));
            repo.History.Add((101, 2, DateTime.Now.AddMinutes(-9), null));

            var service = new StorageService(repo);

            var none = await service.GetStorageMapAsync();
            Assert.Equal(new[] { "A", "B" }, none.DanhSachKhu);
            Assert.Empty(none.DanhSachNgan);

            var map = await service.GetStorageMapAsync("A", "A01");
            Assert.Equal(new[] { "A01", "A02" }, map.DanhSachTu);
            Assert.Equal(2, map.DanhSachNgan.Count);
            var n1 = map.DanhSachNgan.First(x => x.MaViTri == 1);
            var n2 = map.DanhSachNgan.First(x => x.MaViTri == 2);
            Assert.Equal("DaDay", n1.MucDo);
            Assert.Equal("#c0392b", n1.MauSac);
            Assert.Equal(100, n1.ThiTheDangLuuGiu.Single().MaHoSoThiThe);
            Assert.Equal("MotPhan", n2.MucDo);

            var allA = await service.GetStorageMapAsync("A");
            Assert.Equal("Trong", allA.DanhSachNgan.First(x => x.MaViTri == 3).MucDo);

            // Sau khi chuyển ngăn, sơ đồ phản ánh ngay
            await service.MoveBodyAsync(new MoveStorageRequest { MaHoSoThiThe = 100, MaViTriMoi = 3, LyDoDiChuyen = "Bảo trì" });
            var after = await service.GetStorageMapAsync("A");
            Assert.Equal("Trong", after.DanhSachNgan.First(x => x.MaViTri == 1).MucDo);
            Assert.Equal("DaDay", after.DanhSachNgan.First(x => x.MaViTri == 3).MucDo);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task MoveBodyAsync_DeniesUnauthorizedRoles()
    {
        var previous = AccessControl.PrincipalProvider;
        try
        {
            var repo = new FakeMoveStorageRepository();
            var service = new StorageService(repo);

            AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleCitizen);
            await Assert.ThrowsAsync<ForbiddenException>(() => service.MoveBodyAsync(new MoveStorageRequest
            {
                MaHoSoThiThe = 1,
                MaViTriMoi = 2,
                LyDoDiChuyen = "Bảo trì"
            }));

            AccessControl.PrincipalProvider = () => null;
            await Assert.ThrowsAsync<UnauthenticatedException>(() => service.MoveBodyAsync(new MoveStorageRequest
            {
                MaHoSoThiThe = 1,
                MaViTriMoi = 2,
                LyDoDiChuyen = "Bảo trì"
            }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task StorageController_MoveBody_ReturnsExpectedHttpResults()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => BuildPrincipalForRole(AuthorizationPolicies.RoleMorgue);
        try
        {
            var repo = new FakeMoveStorageRepository();
            repo.Locations.Add(new StorageLocation { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1 });
            repo.Locations.Add(new StorageLocation { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1 });
            repo.History.Add((100, 1, DateTime.Now.AddMinutes(-5), null));

            var service = new StorageService(repo);
            var controller = new StorageController(service, new MortuaryService(repo));

            var ok = await controller.MoveBody(new MoveStorageRequest
            {
                MaHoSoThiThe = 100,
                MaViTriMoi = 2,
                LyDoDiChuyen = "Chuyển khu chuyên biệt"
            });
            var okResult = Assert.IsType<OkObjectResult>(ok.Result);
            var dto = Assert.IsType<MoveStorageResultDto>(okResult.Value);
            Assert.Equal(2, dto.MaViTriMoi);

            var notFound = await controller.MoveBody(new MoveStorageRequest
            {
                MaHoSoThiThe = 100,
                MaViTriMoi = 999,
                LyDoDiChuyen = "Chuyển khu chuyên biệt"
            });
            Assert.IsType<NotFoundObjectResult>(notFound.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }
}
