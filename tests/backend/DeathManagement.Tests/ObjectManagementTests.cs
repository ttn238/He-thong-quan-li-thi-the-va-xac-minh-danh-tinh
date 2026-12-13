using System.Security.Claims;
using DeathManagement.API.DTOs.Object;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;

namespace DeathManagement.Tests;

[Collection("Body access")]
public class ObjectManagementTests
{
    private sealed class FakeObjectRepository : IObjectRepository
    {
        public readonly List<ObjectCategory> Categories =
        [
            new() { MaLoaiDoVat = 1, TenLoai = "Giấy tờ tùy thân" },
            new() { MaLoaiDoVat = 2, TenLoai = "Trang sức / Đồng hồ" }
        ];
        public readonly List<ObjectItem> Items = new();
        public string BodyStatus = "DangLuuGiu";
        public bool BodyFound = true;
        private long _nextId = 1;

        public Task<List<ObjectCategory>> GetCategoriesAsync() => Task.FromResult(Categories);
        public Task<bool> CategoryExistsAsync(int maLoaiDoVat) => Task.FromResult(Categories.Any(c => c.MaLoaiDoVat == maLoaiDoVat));
        public Task<bool> BodyExistsAsync(long maHoSoThiThe) => Task.FromResult(BodyFound);
        public Task<string?> GetBodyStatusAsync(long maHoSoThiThe) => Task.FromResult(BodyFound ? BodyStatus : null);

        public Task<List<ObjectItem>> GetListAsync(ObjectFilterRequest filter)
        {
            var q = Items.AsEnumerable();
            if (filter.MaHoSoThiThe.HasValue) q = q.Where(x => x.MaHoSoThiThe == filter.MaHoSoThiThe.Value);
            if (filter.MaLoaiDoVat.HasValue) q = q.Where(x => x.MaLoaiDoVat == filter.MaLoaiDoVat.Value);
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
                q = q.Where(x => x.Ten.Contains(filter.Keyword, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(q.ToList());
        }

        public Task<ObjectItem?> GetByIdAsync(long maDoVat) => Task.FromResult(Items.FirstOrDefault(x => x.MaDoVat == maDoVat));

        public Task<ObjectItem> CreateAsync(ObjectItem item)
        {
            item.MaDoVat = _nextId++;
            item.LoaiDoVat = Categories.First(c => c.MaLoaiDoVat == item.MaLoaiDoVat);
            Items.Add(item);
            return Task.FromResult(item);
        }

        public Task UpdateAsync(ObjectItem item)
        {
            item.LoaiDoVat = Categories.First(c => c.MaLoaiDoVat == item.MaLoaiDoVat);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(ObjectItem item)
        {
            Items.Remove(item);
            return Task.CompletedTask;
        }
    }

    private static IDisposable WithOfficerPrincipal(params string[] perms)
    {
        var previous = AccessControl.PrincipalProvider;
        var claims = new List<Claim> { new("sub", "1"), new("role", "CONG_AN") };
        claims.AddRange(perms.Select(p => new Claim("perm", p)));
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        return new ScopeRestore(previous);
    }

    private sealed class ScopeRestore(Func<ClaimsPrincipal?> prev) : IDisposable
    {
        public void Dispose() => AccessControl.PrincipalProvider = prev;
    }

    [Fact]
    public async Task CreateAndListObjectItem_SucceedsWithPermission()
    {
        using var _ = WithOfficerPrincipal("OBJECT:VIEW:ALL", "OBJECT:CREATE:ALL", "OBJECT:UPDATE:ALL");
        var repo = new FakeObjectRepository();
        var svc = new ObjectService(repo);

        var created = await svc.CreateAsync(new CreateObjectItemRequest
        {
            MaHoSoThiThe = 10,
            Ten = "Ví da nâu",
            MaLoaiDoVat = 1,
            TinhTrang = "Nguyên vẹn",
            MoTa = "Có thẻ ngân hàng bên trong"
        });

        Assert.Equal(1, created.MaDoVat);
        Assert.Equal("Giấy tờ tùy thân", created.TenLoaiDoVat);

        var list = await svc.GetListAsync(new ObjectFilterRequest { MaHoSoThiThe = 10 });
        Assert.Single(list);

        var updated = await svc.UpdateAsync(created.MaDoVat, new UpdateObjectItemRequest
        {
            Ten = "Ví da nâu sẫm",
            MaLoaiDoVat = 2,
            TinhTrang = "Hơi sờn"
        });
        Assert.Equal("Trang sức / Đồng hồ", updated.TenLoaiDoVat);
    }

    [Fact]
    public async Task ClosedBody_RejectsObjectModification()
    {
        using var _ = WithOfficerPrincipal("OBJECT:CREATE:ALL");
        var repo = new FakeObjectRepository { BodyStatus = "DongHoSo" };
        var svc = new ObjectService(repo);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.CreateAsync(new CreateObjectItemRequest
        {
            MaHoSoThiThe = 10,
            Ten = "Đồng hồ đeo tay",
            MaLoaiDoVat = 2
        }));
    }

    [Fact]
    public async Task MissingPermission_IsRejected()
    {
        using var _ = WithOfficerPrincipal();
        var svc = new ObjectService(new FakeObjectRepository());
        await Assert.ThrowsAsync<ForbiddenException>(() => svc.GetListAsync(new ObjectFilterRequest()));
    }
}

