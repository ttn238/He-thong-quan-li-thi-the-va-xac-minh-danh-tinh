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
public class StorageAssignTests
{
    private sealed class FakeAssignStorageRepository : IStorageRepository
    {
        public Dictionary<long, string> BodyStatuses { get; } = new();
        public Dictionary<long, int> CurrentBodySlot { get; } = new();
        public List<StorageLocation> Locations { get; } = new();
        public List<(long BodyId, int SlotId, long UserId)> AssignCalls { get; } = new();

        public Task<PagedResult<StorageLocation>> GetPagedListAsync(StorageLocationFilterRequest filter) =>
            Task.FromResult(new PagedResult<StorageLocation> { Items = Locations, TotalCount = Locations.Count, PageIndex = 1, PageSize = 20 });
        public Task<List<StorageLocation>> GetAllAsync() => Task.FromResult(Locations.ToList());
        public Task<StorageLocation?> GetByIdAsync(int id) => Task.FromResult(Locations.FirstOrDefault(x => x.MaViTri == id));
        public Task<bool> ExistsAsync(string khu, string tu, string ngan, int? excludeId = null) => Task.FromResult(false);
        public Task<bool> HasStorageHistoryAsync(int id) => Task.FromResult(false);
        public Task<StorageLocation> AddAsync(StorageLocation location) { Locations.Add(location); return Task.FromResult(location); }
        public Task UpdateAsync(StorageLocation location) => Task.CompletedTask;
        public Task DeleteAsync(StorageLocation location) { Locations.Remove(location); return Task.CompletedTask; }
        public Task<List<string>> GetDistinctKhuListAsync() => Task.FromResult(Locations.Select(x => x.Khu).Distinct().ToList());
        public Task<List<string>> GetDistinctTuListAsync(string? khu = null) => Task.FromResult(Locations.Select(x => x.Tu).Distinct().ToList());
        public Task<List<StorageZoneDto>> GetZonesSummaryAsync() => Task.FromResult(new List<StorageZoneDto>());
        public Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu) => Task.FromResult(new List<StorageCabinetDto>());
        public Task<StorageZoneDto?> GetZoneSummaryAsync(string khu) => Task.FromResult<StorageZoneDto?>(null);

        public Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null) =>
            Task.FromResult(new List<StorageLocationAvailabilityDto>());

        public Task<StorageLocationAvailabilityDto?> GetLocationAvailabilityAsync(int maViTri) =>
            Task.FromResult<StorageLocationAvailabilityDto?>(null);

        private int ActiveCountInSlot(int maViTri) =>
            CurrentBodySlot.Count(kv =>
                kv.Value == maViTri &&
                BodyStatuses.TryGetValue(kv.Key, out var st) &&
                st is not (Body.StatusDaBanGiao or Body.StatusDongHoSo));

        public Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null)
        {
            var items = Locations
                .Where(x => (string.IsNullOrWhiteSpace(khu) || x.Khu == khu)
                         && (string.IsNullOrWhiteSpace(tu) || x.Tu == tu))
                .OrderBy(x => x.Khu).ThenBy(x => x.Tu).ThenBy(x => x.Ngan)
                .Select(x =>
                {
                    var occ = ActiveCountInSlot(x.MaViTri);
                    var free = Math.Max(0, x.SucChua - occ);
                    return new AvailableStorageLocationDto
                    {
                        MaViTri = x.MaViTri,
                        Khu = x.Khu,
                        Tu = x.Tu,
                        Ngan = x.Ngan,
                        SucChua = x.SucChua,
                        DangChua = occ,
                        ConTrong = free,
                        TrangThaiViTri = free > 0 ? "Trong" : "DangLuuGiu"
                    };
                })
                .Where(x => x.ConTrong > 0)
                .ToList();

            return Task.FromResult(items);
        }

        public Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(long maHoSoThiThe, int maViTri, long maTaiKhoan)
        {
            if (!BodyStatuses.TryGetValue(maHoSoThiThe, out var oldStatus))
                throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

            if (oldStatus is Body.StatusDaBanGiao or Body.StatusDongHoSo)
                throw new InvalidOperationException($"Hồ sơ thi thể #{maHoSoThiThe} đã bàn giao hoặc đã đóng, không thể phân vị trí lưu trữ.");

            var loc = Locations.FirstOrDefault(x => x.MaViTri == maViTri)
                ?? throw new KeyNotFoundException($"Không tìm thấy vị trí lưu trữ có mã #{maViTri}.");

            if (CurrentBodySlot.TryGetValue(maHoSoThiThe, out var currentSlot) && currentSlot == maViTri)
                throw new InvalidOperationException($"Hồ sơ thi thể #{maHoSoThiThe} hiện đã đang được lưu giữ tại vị trí [{loc.Khu} - {loc.Tu} - {loc.Ngan}].");

            if (ActiveCountInSlot(maViTri) >= loc.SucChua)
                throw new InvalidOperationException($"Ngăn [{loc.Khu} - {loc.Tu} - {loc.Ngan}] đã đầy, không đủ sức chứa.");

            // Mô phỏng sp_XepViTri + trigger trg_LichSuLuuTru_KiemTra
            CurrentBodySlot[maHoSoThiThe] = maViTri;
            var newStatus = oldStatus == Body.StatusMoiTiepNhan ? Body.StatusDangLuuGiu : oldStatus;
            BodyStatuses[maHoSoThiThe] = newStatus;
            AssignCalls.Add((maHoSoThiThe, maViTri, maTaiKhoan));

            var autoChanged = oldStatus == Body.StatusMoiTiepNhan && newStatus == Body.StatusDangLuuGiu;
            return Task.FromResult(new AssignStorageLocationResultDto
            {
                MaHoSoThiThe = maHoSoThiThe,
                MaViTri = loc.MaViTri,
                Khu = loc.Khu,
                Tu = loc.Tu,
                Ngan = loc.Ngan,
                SucChua = loc.SucChua,
                TrangThaiTruoc = oldStatus,
                TrangThaiSau = newStatus,
                ThoiGianXep = DateTime.Now,
                ThongBao = autoChanged
                    ? $"Đã phân vị trí [{loc.Khu} - {loc.Tu} - {loc.Ngan}] cho hồ sơ #{maHoSoThiThe}. Trạng thái hồ sơ đã tự động chuyển sang 'Đang lưu giữ'."
                    : $"Đã phân vị trí [{loc.Khu} - {loc.Tu} - {loc.Ngan}] cho hồ sơ #{maHoSoThiThe} thành công."
            });
        }

        public Task<List<StorageLocationStatusDto>> GetLocationStatusesAsync() =>
            Task.FromResult(new List<StorageLocationStatusDto>());

        public Task<List<StorageMapCompartmentDto>> GetCompartmentMapAsync() =>
            Task.FromResult(new List<StorageMapCompartmentDto>());

        public Task<StorageLocation?> GetCurrentLocationByBodyIdAsync(long maHoSoThiThe) =>
            Task.FromResult<StorageLocation?>(null);

        public Task MoveBodyToLocationAsync(long maHoSoThiThe, int maViTriMoi, long maTaiKhoan, string lyDoDiChuyen, StorageLocation? viTriCu, StorageLocation viTriMoi) =>
            throw new NotSupportedException();    }

    private static void SetUser(long userId, string role, params string[] perms)
    {
        var claims = new List<Claim>
        {
            new("sub", userId.ToString()),
            new("role", role)
        };
        foreach (var p in perms)
            claims.Add(new Claim("perm", p));

        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private static FakeAssignStorageRepository CreateSeededRepo()
    {
        var repo = new FakeAssignStorageRepository();
        repo.Locations.AddRange(
        [
            new StorageLocation { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1 },
            new StorageLocation { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1 },
            new StorageLocation { MaViTri = 3, Khu = "B", Tu = "B01", Ngan = "N01", SucChua = 2 }
        ]);
        repo.BodyStatuses[10] = Body.StatusMoiTiepNhan;
        repo.BodyStatuses[11] = Body.StatusDangLuuGiu;
        repo.BodyStatuses[12] = Body.StatusDaBanGiao;
        repo.BodyStatuses[13] = Body.StatusDongHoSo;
        repo.CurrentBodySlot[11] = 1; // Ngăn A-A01-N01 đã đầy (1/1)
        return repo;
    }

    [Fact]
    public async Task AssignStorageLocationAsync_MoiTiepNhan_SucceedsAndAutoTransitionsToDangLuuGiu()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(4, "NHA_XAC", "STORAGE:UPDATE:ALL", "STORAGE:VIEW:ALL");
        try
        {
            var repo = CreateSeededRepo();
            var service = new StorageService(repo);

            var result = await service.AssignStorageLocationAsync(new AssignStorageLocationRequest
            {
                MaHoSoThiThe = 10,
                MaViTri = 2
            });

            Assert.Equal(10, result.MaHoSoThiThe);
            Assert.Equal(2, result.MaViTri);
            Assert.Equal("A - A01 - N02", result.ViTriDayDu);
            Assert.Equal(Body.StatusMoiTiepNhan, result.TrangThaiTruoc);
            Assert.Equal(Body.StatusDangLuuGiu, result.TrangThaiSau);
            Assert.True(result.TuDongChuyenTrangThai);
            Assert.Contains("Đang lưu giữ", result.ThongBao);
            Assert.Single(repo.AssignCalls);
            Assert.Equal((10L, 2, 4L), repo.AssignCalls[0]);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task AssignStorageLocationAsync_WithoutPermission_ThrowsForbidden()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, "NGUOI_DAN", "INCIDENT:VIEW:OWN");
        try
        {
            var service = new StorageService(CreateSeededRepo());
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = 10,
                    MaViTri = 2
                }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task AssignStorageLocationAsync_Unauthenticated_ThrowsUnauthenticated()
    {
        var previous = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => null;
        try
        {
            var service = new StorageService(CreateSeededRepo());
            await Assert.ThrowsAsync<UnauthenticatedException>(() =>
                service.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = 10,
                    MaViTri = 2
                }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(-5, 2)]
    [InlineData(10, 0)]
    [InlineData(10, -1)]
    public async Task AssignStorageLocationAsync_InvalidIds_ThrowsArgumentException(long bodyId, int slotId)
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(2, "CONG_AN", "STORAGE:UPDATE:ALL");
        try
        {
            var service = new StorageService(CreateSeededRepo());
            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = bodyId,
                    MaViTri = slotId
                }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task AssignStorageLocationAsync_SlotFull_ThrowsInvalidOperationException()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(4, "NHA_XAC", "STORAGE:UPDATE:ALL");
        try
        {
            var service = new StorageService(CreateSeededRepo());
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = 10,
                    MaViTri = 1 // Ngăn 1 đang chứa hồ sơ 11 (SucChua = 1)
                }));
            Assert.Contains("đã đầy", ex.Message);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Theory]
    [InlineData(12)] // DaBanGiao
    [InlineData(13)] // DongHoSo
    public async Task AssignStorageLocationAsync_ClosedOrHandedOverBody_ThrowsInvalidOperationException(long bodyId)
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(4, "NHA_XAC", "STORAGE:UPDATE:ALL");
        try
        {
            var service = new StorageService(CreateSeededRepo());
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = bodyId,
                    MaViTri = 2
                }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task AssignStorageLocationAsync_SameCurrentSlot_ThrowsInvalidOperationException()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(4, "NHA_XAC", "STORAGE:UPDATE:ALL");
        try
        {
            var service = new StorageService(CreateSeededRepo());
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.AssignStorageLocationAsync(new AssignStorageLocationRequest
                {
                    MaHoSoThiThe = 11,
                    MaViTri = 1 // Hồ sơ 11 đang nằm ở ngăn 1
                }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task GetAvailableLocationsForAssignmentAsync_ReturnsOnlyFreeSlotsAndFiltersByKhu()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(2, "CONG_AN", "STORAGE:VIEW:ALL");
        try
        {
            var service = new StorageService(CreateSeededRepo());

            var allFree = await service.GetAvailableLocationsForAssignmentAsync();
            Assert.Equal(2, allFree.Count);
            Assert.DoesNotContain(allFree, x => x.MaViTri == 1); // Ngăn 1 đã đầy

            var onlyZoneB = await service.GetAvailableLocationsForAssignmentAsync(khu: "B");
            Assert.Single(onlyZoneB);
            Assert.Equal(3, onlyZoneB[0].MaViTri);
            Assert.Equal(2, onlyZoneB[0].ConTrong);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task StorageController_AssignAndGetAvailable_ReturnExpectedHttpResponses()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(4, "NHA_XAC", "STORAGE:VIEW:ALL", "STORAGE:UPDATE:ALL");
        try
        {
            var service = new StorageService(CreateSeededRepo());
            var controller = new StorageController(service);

            var availRes = await controller.GetAvailable("A");
            var availOk = Assert.IsType<OkObjectResult>(availRes.Result);
            var availList = Assert.IsType<List<AvailableStorageLocationDto>>(availOk.Value);
            Assert.Single(availList);
            Assert.Equal(2, availList[0].MaViTri);

            var assignRes = await controller.Assign(new AssignStorageLocationRequest { MaHoSoThiThe = 10, MaViTri = 2 });
            var assignOk = Assert.IsType<OkObjectResult>(assignRes.Result);
            var dto = Assert.IsType<AssignStorageLocationResultDto>(assignOk.Value);
            Assert.True(dto.TuDongChuyenTrangThai);

            var notFoundRes = await controller.Assign(new AssignStorageLocationRequest { MaHoSoThiThe = 999, MaViTri = 2 });
            Assert.IsType<NotFoundObjectResult>(notFoundRes.Result);

            var badReqRes = await controller.Assign(new AssignStorageLocationRequest { MaHoSoThiThe = 12, MaViTri = 3 });
            Assert.IsType<BadRequestObjectResult>(badReqRes.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }
}
