using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Body;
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
public class StorageReceiveTests
{
    private sealed class FakeReceiveStorageRepo : IStorageRepository
    {
        public List<StorageLocation> Locations { get; } =
        [
            new StorageLocation { MaViTri = 1, Khu = "A", Tu = "A01", Ngan = "N01", SucChua = 1 },
            new StorageLocation { MaViTri = 2, Khu = "A", Tu = "A01", Ngan = "N02", SucChua = 1 }
        ];

        public Dictionary<int, int> OccupiedCount { get; } = new() { [1] = 0, [2] = 1 };
        public Dictionary<long, int> BodyCurrentSlot { get; } = new();
        public List<(long BodyId, int SlotId, long UserId)> AssignCalls { get; } = new();

        public Task<PagedResult<StorageLocation>> GetPagedListAsync(StorageLocationFilterRequest filter) => throw new NotSupportedException();
        public Task<List<StorageLocation>> GetAllAsync() => Task.FromResult(Locations.ToList());
        public Task<StorageLocation?> GetByIdAsync(int id) => Task.FromResult(Locations.FirstOrDefault(x => x.MaViTri == id));
        public Task<bool> ExistsAsync(string khu, string tu, string ngan, int? excludeId = null) => Task.FromResult(false);
        public Task<bool> HasStorageHistoryAsync(int id) => Task.FromResult(false);
        public Task<StorageLocation> AddAsync(StorageLocation location) => throw new NotSupportedException();
        public Task UpdateAsync(StorageLocation location) => throw new NotSupportedException();
        public Task DeleteAsync(StorageLocation location) => throw new NotSupportedException();
        public Task<List<string>> GetDistinctKhuListAsync() => Task.FromResult(new List<string> { "A" });
        public Task<List<string>> GetDistinctTuListAsync(string? khu = null) => Task.FromResult(new List<string> { "A01" });
        public Task<List<StorageZoneDto>> GetZonesSummaryAsync() => Task.FromResult(new List<StorageZoneDto>());
        public Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu) => Task.FromResult(new List<StorageCabinetDto>());
        public Task<StorageZoneDto?> GetZoneSummaryAsync(string khu) => Task.FromResult<StorageZoneDto?>(null);
        public Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null) => Task.FromResult(new List<StorageLocationAvailabilityDto>());
        public Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null) => Task.FromResult(new List<AvailableStorageLocationDto>());
        public Task<List<StorageLocationStatusDto>> GetLocationStatusesAsync() => Task.FromResult(new List<StorageLocationStatusDto>());
        public Task<List<StorageMapCompartmentDto>> GetCompartmentMapAsync() => Task.FromResult(new List<StorageMapCompartmentDto>());
        public Task MoveBodyToLocationAsync(long maHoSoThiThe, int maViTriMoi, long maTaiKhoan, string lyDoDiChuyen, StorageLocation? viTriCu, StorageLocation viTriMoi) => throw new NotSupportedException();

        public Task<StorageLocationAvailabilityDto?> GetLocationAvailabilityAsync(int maViTri)
        {
            var loc = Locations.FirstOrDefault(x => x.MaViTri == maViTri);
            if (loc == null) return Task.FromResult<StorageLocationAvailabilityDto?>(null);
            var dangChua = OccupiedCount.GetValueOrDefault(maViTri, 0);
            return Task.FromResult<StorageLocationAvailabilityDto?>(new StorageLocationAvailabilityDto
            {
                MaViTri = loc.MaViTri,
                Khu = loc.Khu,
                Tu = loc.Tu,
                Ngan = loc.Ngan,
                SucChua = loc.SucChua,
                DangChua = dangChua,
                ConTrong = Math.Max(0, loc.SucChua - dangChua)
            });
        }

        public Task<StorageLocation?> GetCurrentLocationByBodyIdAsync(long maHoSoThiThe)
        {
            if (!BodyCurrentSlot.TryGetValue(maHoSoThiThe, out var slotId))
                return Task.FromResult<StorageLocation?>(null);
            return Task.FromResult(Locations.FirstOrDefault(x => x.MaViTri == slotId));
        }

        public Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(long maHoSoThiThe, int maViTri, long maTaiKhoan)
        {
            var loc = Locations.First(x => x.MaViTri == maViTri);
            AssignCalls.Add((maHoSoThiThe, maViTri, maTaiKhoan));
            BodyCurrentSlot[maHoSoThiThe] = maViTri;
            OccupiedCount[maViTri] = OccupiedCount.GetValueOrDefault(maViTri, 0) + 1;

            return Task.FromResult(new AssignStorageLocationResultDto
            {
                MaHoSoThiThe = maHoSoThiThe,
                MaViTri = loc.MaViTri,
                Khu = loc.Khu,
                Tu = loc.Tu,
                Ngan = loc.Ngan,
                SucChua = loc.SucChua,
                TrangThaiTruoc = Body.StatusMoiTiepNhan,
                TrangThaiSau = Body.StatusDangLuuGiu,
                ThoiGianXep = DateTime.Now,
                ThongBao = "OK"
            });
        }
    }

    private sealed class FakeReceiveBodyRepo : IBodyRepository
    {
        private long _nextId = 100;
        public Dictionary<long, Body> Bodies { get; } = new()
        {
            [10] = new Body { MaHoSoThiThe = 10, TrangThai = Body.StatusMoiTiepNhan, DiaDiem = "Quận 1", ThoiGianPhatHien = DateTime.Now.AddHours(-2) },
            [11] = new Body { MaHoSoThiThe = 11, TrangThai = Body.StatusDaBanGiao, DiaDiem = "Quận 3", ThoiGianPhatHien = DateTime.Now.AddDays(-2) }
        };

        public Task<long> TaoHoSoAsync(CreateBodyRequest request, long maTaiKhoan)
        {
            var id = _nextId++;
            Bodies[id] = new Body
            {
                MaHoSoThiThe = id,
                TrangThai = Body.StatusMoiTiepNhan,
                DiaDiem = request.DiaDiem,
                ThoiGianPhatHien = request.ThoiGianPhatHien,
                GioiTinh = request.GioiTinh,
                TuoiUocLuong = request.TuoiUocLuong,
                ChieuCao = request.ChieuCao,
                DacDiemCoThe = request.DacDiemCoThe
            };
            return Task.FromResult(id);
        }

        public Task<Body?> LayTheoMaAsync(long maHoSoThiThe) => Task.FromResult(Bodies.GetValueOrDefault(maHoSoThiThe));
        public Task<BodyDto?> LayChiTietDtoAsync(long maHoSoThiThe, bool nhaXac) => throw new NotSupportedException();
        public Task<BodyDetailDto?> LayChiTietDayDuAsync(long maHoSoThiThe, long maTaiKhoan, bool nhaXac, bool coQuyenXemDoVat, bool coQuyenXemHinhAnh, bool coQuyenXemDoiSanh) => throw new NotSupportedException();
        public Task<(List<BodyDto> Items, int Total)> LayDanhSachAsync(string? tuKhoa, string? trangThai, int trang, int soLuong) => throw new NotSupportedException();
        public Task<(List<BodyDto> Items, int Total)> LayDanhSachAsync(BodyFilterRequest filter, bool nhaXac) => throw new NotSupportedException();
        public Task CapNhatAsync(long maHoSoThiThe, UpdateBodyRequest request, long maTaiKhoan) => throw new NotSupportedException();
        public Task ChuyenTrangThaiAsync(long maHoSoThiThe, string trangThaiMoi, string? lyDo, long maTaiKhoan) => throw new NotSupportedException();
        public Task<List<BodyStatusHistoryDto>> LayLichSuTrangThaiAsync(long maHoSoThiThe) => throw new NotSupportedException();
    }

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

    [Fact]
    public async Task ReceiveBody_ExistingBody_SucceedsAndAssignsSlot()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, AuthorizationPolicies.RoleMorgue, "STORAGE:UPDATE:ALL", "STORAGE:VIEW:ALL");
        try
        {
            var storageRepo = new FakeReceiveStorageRepo();
            var bodyRepo = new FakeReceiveBodyRepo();
            var service = new StorageService(storageRepo, bodyRepo);

            var res = await service.ReceiveBodyAsync(new ReceiveBodyRequest
            {
                MaHoSoThiThe = 10,
                MaViTri = 1,
                GhiChu = "Tiếp nhận từ công an quận 1"
            });

            Assert.False(res.DaTaoHoSoMoi);
            Assert.Equal(10, res.MaHoSoThiThe);
            Assert.Equal(1, res.MaViTri);
            Assert.Equal("A - A01 - N01", res.ViTriHienThi);
            Assert.Equal(Body.StatusDangLuuGiu, res.TrangThaiHoSo);
            Assert.Equal("Tiếp nhận từ công an quận 1", res.GhiChu);
            Assert.Single(storageRepo.AssignCalls);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task ReceiveBody_NewProfile_CreatesBodyAndAssignsSlot()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(6, AuthorizationPolicies.RoleMorgue, "STORAGE:UPDATE:ALL", "BODY:CREATE:ALL");
        try
        {
            var storageRepo = new FakeReceiveStorageRepo();
            var bodyRepo = new FakeReceiveBodyRepo();
            var service = new StorageService(storageRepo, bodyRepo);

            var res = await service.ReceiveBodyAsync(new ReceiveBodyRequest
            {
                MaViTri = 1,
                HoSoMoi = new CreateBodyRequest
                {
                    ThoiGianPhatHien = DateTime.Now.AddHours(-1),
                    DiaDiem = "Bờ sông Sài Gòn",
                    GioiTinh = "Nam",
                    TuoiUocLuong = 35,
                    ChieuCao = 170
                }
            });

            Assert.True(res.DaTaoHoSoMoi);
            Assert.Equal(100, res.MaHoSoThiThe);
            Assert.Equal("A - A01 - N01", res.ViTriHienThi);
            Assert.True(bodyRepo.Bodies.ContainsKey(100));
            Assert.Single(storageRepo.AssignCalls);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task ReceiveBody_FullCompartment_ThrowsInvalidOperation()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, AuthorizationPolicies.RoleMorgue, "STORAGE:UPDATE:ALL");
        try
        {
            var storageRepo = new FakeReceiveStorageRepo();
            var bodyRepo = new FakeReceiveBodyRepo();
            var service = new StorageService(storageRepo, bodyRepo);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ReceiveBodyAsync(new ReceiveBodyRequest { MaHoSoThiThe = 10, MaViTri = 2 }));

            Assert.Contains("đã đầy", ex.Message);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task ReceiveBody_AlreadyAssignedBody_ThrowsInvalidOperation()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, AuthorizationPolicies.RoleMorgue, "STORAGE:UPDATE:ALL");
        try
        {
            var storageRepo = new FakeReceiveStorageRepo();
            storageRepo.BodyCurrentSlot[10] = 2;
            var bodyRepo = new FakeReceiveBodyRepo();
            var service = new StorageService(storageRepo, bodyRepo);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ReceiveBodyAsync(new ReceiveBodyRequest { MaHoSoThiThe = 10, MaViTri = 1 }));

            Assert.Contains("điều chuyển", ex.Message);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task ReceiveBody_HandedOverBody_ThrowsInvalidOperation()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, AuthorizationPolicies.RoleMorgue, "STORAGE:UPDATE:ALL");
        try
        {
            var storageRepo = new FakeReceiveStorageRepo();
            var bodyRepo = new FakeReceiveBodyRepo();
            var service = new StorageService(storageRepo, bodyRepo);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ReceiveBodyAsync(new ReceiveBodyRequest { MaHoSoThiThe = 11, MaViTri = 1 }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task ReceiveBody_MissingPermission_ThrowsForbidden()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, AuthorizationPolicies.RoleCitizen, "STORAGE:VIEW:ALL");
        try
        {
            var service = new StorageService(new FakeReceiveStorageRepo(), new FakeReceiveBodyRepo());

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.ReceiveBodyAsync(new ReceiveBodyRequest { MaHoSoThiThe = 10, MaViTri = 1 }));
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task Controller_ReceiveBody_ReturnsOkAndNotFoundAppropriately()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(5, AuthorizationPolicies.RoleMorgue, "STORAGE:UPDATE:ALL");
        try
        {
            var service = new StorageService(new FakeReceiveStorageRepo(), new FakeReceiveBodyRepo());
            var controller = new StorageController(service);

            var okResult = await controller.ReceiveBody(new ReceiveBodyRequest { MaHoSoThiThe = 10, MaViTri = 1 });
            var okObj = Assert.IsType<OkObjectResult>(okResult.Result);
            var dto = Assert.IsType<ReceiveBodyResultDto>(okObj.Value);
            Assert.Equal(10, dto.MaHoSoThiThe);

            var notFoundController = new StorageController(new StorageService(new FakeReceiveStorageRepo(), new FakeReceiveBodyRepo()));
            var notFoundResult = await notFoundController.ReceiveBody(new ReceiveBodyRequest { MaHoSoThiThe = 999, MaViTri = 1 });
            Assert.IsType<NotFoundObjectResult>(notFoundResult.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }
}
