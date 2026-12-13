using DeathManagement.API.DTOs.Object;

namespace DeathManagement.API.Services.Interfaces;

public interface IObjectService
{
    Task<List<ObjectCategoryDto>> GetCategoriesAsync();
    Task<List<ObjectItemDto>> GetListAsync(ObjectFilterRequest filter);
    Task<ObjectItemDto?> GetByIdAsync(long maDoVat);
    Task<ObjectItemDto> CreateAsync(CreateObjectItemRequest request);
    Task<ObjectItemDto> UpdateAsync(long maDoVat, UpdateObjectItemRequest request);
    Task DeleteAsync(long maDoVat);
}

