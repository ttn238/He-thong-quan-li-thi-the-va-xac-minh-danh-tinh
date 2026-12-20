using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Object;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Repositories;

public class ObjectRepository : IObjectRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public ObjectRepository(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    private async Task<T> WithDbAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        if (_injectedDb != null) return await action(_injectedDb);
        await using var db = AppRuntime.NewDb();
        return await action(db);
    }

    private async Task WithDbAsync(Func<ApplicationDbContext, Task> action)
    {
        if (_injectedDb != null) { await action(_injectedDb); return; }
        await using var db = AppRuntime.NewDb();
        await action(db);
    }

    public Task<List<ObjectCategory>> GetCategoriesAsync() =>
        WithDbAsync(db => db.ObjectCategories.AsNoTracking().OrderBy(x => x.MaLoaiDoVat).ToListAsync());

    public Task<bool> CategoryExistsAsync(int maLoaiDoVat) =>
        WithDbAsync(db => db.ObjectCategories.AsNoTracking().AnyAsync(x => x.MaLoaiDoVat == maLoaiDoVat));

    public Task<bool> BodyExistsAsync(long maHoSoThiThe) =>
        WithDbAsync(db => db.Bodies.AsNoTracking().AnyAsync(x => x.MaHoSoThiThe == maHoSoThiThe));

    public Task<string?> GetBodyStatusAsync(long maHoSoThiThe) =>
        WithDbAsync(db => db.Bodies.AsNoTracking()
            .Where(x => x.MaHoSoThiThe == maHoSoThiThe)
            .Select(x => x.TrangThai)
            .FirstOrDefaultAsync());

    public Task<List<ObjectItem>> GetListAsync(ObjectFilterRequest filter) =>
        WithDbAsync(db =>
        {
            var q = db.ObjectItems
                .AsNoTracking()
                .Include(x => x.LoaiDoVat)
                .AsQueryable();

            if (filter.MaHoSoThiThe.HasValue && filter.MaHoSoThiThe.Value > 0)
                q = q.Where(x => x.MaHoSoThiThe == filter.MaHoSoThiThe.Value);

            if (filter.MaLoaiDoVat.HasValue && filter.MaLoaiDoVat.Value > 0)
                q = q.Where(x => x.MaLoaiDoVat == filter.MaLoaiDoVat.Value);

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                q = q.Where(x =>
                    x.Ten.Contains(kw) ||
                    (x.MoTa != null && x.MoTa.Contains(kw)) ||
                    (x.TinhTrang != null && x.TinhTrang.Contains(kw)) ||
                    x.MaHoSoThiThe.ToString().Contains(kw));
            }

            return q.OrderByDescending(x => x.MaDoVat).ToListAsync();
        });

    public Task<ObjectItem?> GetByIdAsync(long maDoVat) =>
        WithDbAsync(db => db.ObjectItems
            .Include(x => x.LoaiDoVat)
            .FirstOrDefaultAsync(x => x.MaDoVat == maDoVat));

    public Task<ObjectItem> CreateAsync(ObjectItem item) =>
        WithDbAsync(async db =>
        {
            db.ObjectItems.Add(item);
            await db.SaveChangesAsync();
            await db.Entry(item).Reference(x => x.LoaiDoVat).LoadAsync();
            return item;
        });

    public Task UpdateAsync(ObjectItem item) =>
        WithDbAsync(async db =>
        {
            db.ObjectItems.Update(item);
            await db.SaveChangesAsync();
            await db.Entry(item).Reference(x => x.LoaiDoVat).LoadAsync();
        });

    public Task DeleteAsync(ObjectItem item) =>
        WithDbAsync(async db =>
        {
            db.ObjectItems.Remove(item);
            await db.SaveChangesAsync();
        });
}

