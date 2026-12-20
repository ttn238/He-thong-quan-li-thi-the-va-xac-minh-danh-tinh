using DeathManagement.API.DTOs.Object;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ quản lý đồ vật cá nhân / di vật kèm theo hồ sơ thi thể (Task 6.7).
/// </summary>
public class ObjectService : IObjectService
{
    private readonly IObjectRepository _repo;

    public ObjectService(IObjectRepository? repo = null)
    {
        _repo = repo ?? new ObjectRepository();
    }

    public async Task<List<ObjectCategoryDto>> GetCategoriesAsync()
    {
        AccessControl.Require(ResourceObject, ActionView);
        var cats = await _repo.GetCategoriesAsync();
        return cats.Select(x => new ObjectCategoryDto
        {
            MaLoaiDoVat = x.MaLoaiDoVat,
            TenLoai = x.TenLoai
        }).ToList();
    }

    public async Task<List<ObjectItemDto>> GetListAsync(ObjectFilterRequest filter)
    {
        AccessControl.Require(ResourceObject, ActionView);
        var items = await _repo.GetListAsync(filter);
        return items.Select(MapToDto).ToList();
    }

    public async Task<ObjectItemDto?> GetByIdAsync(long maDoVat)
    {
        AccessControl.Require(ResourceObject, ActionView);
        var item = await _repo.GetByIdAsync(maDoVat);
        return item == null ? null : MapToDto(item);
    }

    public async Task<ObjectItemDto> CreateAsync(CreateObjectItemRequest request)
    {
        AccessControl.Require(ResourceObject, ActionCreate);

        var ten = request.Ten?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(ten))
            throw new ArgumentException("Tên đồ vật không được để trống.");
        if (ten.Length > 150)
            throw new ArgumentException("Tên đồ vật tối đa 150 ký tự.");

        var status = await _repo.GetBodyStatusAsync(request.MaHoSoThiThe)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{request.MaHoSoThiThe}.");
        if (status == "DongHoSo")
            throw new InvalidOperationException("Hồ sơ thi thể đã đóng. Vui lòng mở lại hồ sơ trước khi thêm đồ vật.");

        if (!await _repo.CategoryExistsAsync(request.MaLoaiDoVat))
            throw new ArgumentException($"Loại đồ vật #{request.MaLoaiDoVat} không tồn tại.");

        var entity = new ObjectItem
        {
            Ten = ten,
            MoTa = string.IsNullOrWhiteSpace(request.MoTa) ? null : request.MoTa.Trim(),
            TinhTrang = string.IsNullOrWhiteSpace(request.TinhTrang) ? null : request.TinhTrang.Trim(),
            MaHoSoThiThe = request.MaHoSoThiThe,
            MaLoaiDoVat = request.MaLoaiDoVat
        };

        var created = await _repo.CreateAsync(entity);
        return MapToDto(created);
    }

    public async Task<ObjectItemDto> UpdateAsync(long maDoVat, UpdateObjectItemRequest request)
    {
        AccessControl.Require(ResourceObject, ActionUpdate);

        var existing = await _repo.GetByIdAsync(maDoVat)
            ?? throw new KeyNotFoundException($"Không tìm thấy đồ vật #{maDoVat}.");

        var status = await _repo.GetBodyStatusAsync(existing.MaHoSoThiThe);
        if (status == "DongHoSo")
            throw new InvalidOperationException("Hồ sơ thi thể đã đóng. Không thể chỉnh sửa đồ vật.");

        var ten = request.Ten?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(ten))
            throw new ArgumentException("Tên đồ vật không được để trống.");
        if (ten.Length > 150)
            throw new ArgumentException("Tên đồ vật tối đa 150 ký tự.");

        if (!await _repo.CategoryExistsAsync(request.MaLoaiDoVat))
            throw new ArgumentException($"Loại đồ vật #{request.MaLoaiDoVat} không tồn tại.");

        existing.Ten = ten;
        existing.MoTa = string.IsNullOrWhiteSpace(request.MoTa) ? null : request.MoTa.Trim();
        existing.TinhTrang = string.IsNullOrWhiteSpace(request.TinhTrang) ? null : request.TinhTrang.Trim();
        existing.MaLoaiDoVat = request.MaLoaiDoVat;

        await _repo.UpdateAsync(existing);
        return MapToDto(existing);
    }

    public async Task DeleteAsync(long maDoVat)
    {
        if (!AccessControl.Can(ResourceObject, ActionDelete) && !AccessControl.Can(ResourceObject, ActionUpdate))
            AccessControl.Require(ResourceObject, ActionDelete);

        var existing = await _repo.GetByIdAsync(maDoVat)
            ?? throw new KeyNotFoundException($"Không tìm thấy đồ vật #{maDoVat}.");

        var status = await _repo.GetBodyStatusAsync(existing.MaHoSoThiThe);
        if (status == "DongHoSo")
            throw new InvalidOperationException("Hồ sơ thi thể đã đóng. Không thể xóa đồ vật.");

        await _repo.DeleteAsync(existing);
    }

    private static ObjectItemDto MapToDto(ObjectItem x) => new()
    {
        MaDoVat = x.MaDoVat,
        Ten = x.Ten,
        MoTa = x.MoTa,
        TinhTrang = x.TinhTrang,
        MaHoSoThiThe = x.MaHoSoThiThe,
        MaLoaiDoVat = x.MaLoaiDoVat,
        TenLoaiDoVat = x.LoaiDoVat?.TenLoai ?? string.Empty
    };
}

