using DeathManagement.API.DTOs.Object;
using DeathManagement.API.Entities;

namespace DeathManagement.API.Repositories.Interfaces;

public interface IObjectRepository
{
    Task<List<ObjectCategory>> GetCategoriesAsync();
    Task<bool> CategoryExistsAsync(int maLoaiDoVat);
    Task<bool> BodyExistsAsync(long maHoSoThiThe);
    Task<string?> GetBodyStatusAsync(long maHoSoThiThe);
    Task<List<ObjectItem>> GetListAsync(ObjectFilterRequest filter);
    Task<ObjectItem?> GetByIdAsync(long maDoVat);
    Task<ObjectItem> CreateAsync(ObjectItem item);
    Task UpdateAsync(ObjectItem item);
    Task DeleteAsync(ObjectItem item);
}

