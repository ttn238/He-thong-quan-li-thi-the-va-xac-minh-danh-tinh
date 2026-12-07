using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ quản lý danh mục vị trí lưu trữ (Kho lạnh / Nhà xác)
/// </summary>
public class StorageService : IStorageService
{
    private readonly IStorageRepository _storageRepository;

    public StorageService(IStorageRepository? storageRepository = null)
    {
        _storageRepository = storageRepository ?? new StorageRepository();
    }

    public async Task<PagedResult<StorageLocationDto>> GetPagedListAsync(StorageLocationFilterRequest filter)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        var paged = await _storageRepository.GetPagedListAsync(filter);
        return new PagedResult<StorageLocationDto>
        {
            Items = paged.Items.Select(MapToDto).ToList(),
            TotalCount = paged.TotalCount,
            PageIndex = paged.PageIndex,
            PageSize = paged.PageSize
        };
    }

    public async Task<List<StorageLocationDto>> GetAllAsync()
    {
        AccessControl.Require(ResourceStorage, ActionView);

        var items = await _storageRepository.GetAllAsync();
        return items.Select(MapToDto).ToList();
    }

    public async Task<StorageLocationDto?> GetByIdAsync(int id)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        var item = await _storageRepository.GetByIdAsync(id);
        return item == null ? null : MapToDto(item);
    }

    public async Task<StorageLocationDto> CreateAsync(CreateStorageLocationRequest request)
    {
        AccessControl.Require(ResourceStorage, ActionCreate);

        var khu = request.Khu.Trim();
        var tu = request.Tu.Trim();
        var ngan = request.Ngan.Trim();

        if (string.IsNullOrWhiteSpace(khu) || string.IsNullOrWhiteSpace(tu) || string.IsNullOrWhiteSpace(ngan))
        {
            throw new InvalidOperationException("Khu, Tủ và Ngăn lưu trữ không được để trống.");
        }

        if (request.SucChua <= 0)
        {
            throw new InvalidOperationException("Sức chứa của ngăn lưu trữ phải lớn hơn 0.");
        }

        // Kiểm tra ràng buộc duy nhất UQ_ViTriLuuTru_Khu_Tu_Ngan
        if (await _storageRepository.ExistsAsync(khu, tu, ngan))
        {
            throw new InvalidOperationException($"Vị trí lưu trữ [{khu} - {tu} - {ngan}] đã tồn tại trong hệ thống.");
        }

        var entity = new StorageLocation
        {
            Khu = khu,
            Tu = tu,
            Ngan = ngan,
            SucChua = request.SucChua
        };

        var created = await _storageRepository.AddAsync(entity);
        return MapToDto(created);
    }

    public async Task<StorageLocationDto> UpdateAsync(int id, UpdateStorageLocationRequest request)
    {
        AccessControl.Require(ResourceStorage, ActionUpdate);

        var existing = await _storageRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy vị trí lưu trữ có mã {id}.");

        var khu = request.Khu.Trim();
        var tu = request.Tu.Trim();
        var ngan = request.Ngan.Trim();

        if (string.IsNullOrWhiteSpace(khu) || string.IsNullOrWhiteSpace(tu) || string.IsNullOrWhiteSpace(ngan))
        {
            throw new InvalidOperationException("Khu, Tủ và Ngăn lưu trữ không được để trống.");
        }

        if (request.SucChua <= 0)
        {
            throw new InvalidOperationException("Sức chứa của ngăn lưu trữ phải lớn hơn 0.");
        }

        // Kiểm tra không được trùng với vị trí khác
        if (await _storageRepository.ExistsAsync(khu, tu, ngan, excludeId: id))
        {
            throw new InvalidOperationException($"Vị trí lưu trữ [{khu} - {tu} - {ngan}] đã tồn tại ở mã vị trí khác.");
        }

        existing.Khu = khu;
        existing.Tu = tu;
        existing.Ngan = ngan;
        existing.SucChua = request.SucChua;

        await _storageRepository.UpdateAsync(existing);
        return MapToDto(existing);
    }

    public async Task DeleteAsync(int id)
    {
        // Cho phép xóa nếu có quyền DELETE hoặc quyền UPDATE trên tài nguyên STORAGE
        if (!AccessControl.Can(ResourceStorage, ActionDelete) && !AccessControl.Can(ResourceStorage, ActionUpdate))
        {
            AccessControl.Require(ResourceStorage, ActionDelete);
        }

        var existing = await _storageRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy vị trí lưu trữ có mã {id}.");

        // Kiểm tra ràng buộc toàn vẹn lịch sử lưu trữ (chống vi phạm khóa ngoại)
        if (await _storageRepository.HasStorageHistoryAsync(id))
        {
            throw new InvalidOperationException($"Không thể xóa vị trí [{existing.Khu} - {existing.Tu} - {existing.Ngan}] vì đã có lịch sử lưu trữ thi thể liên kết.");
        }

        await _storageRepository.DeleteAsync(existing);
    }

    public async Task<List<string>> GetDistinctKhuListAsync()
    {
        AccessControl.Require(ResourceStorage, ActionView);
        return await _storageRepository.GetDistinctKhuListAsync();
    }

    public async Task<List<string>> GetDistinctTuListAsync(string? khu = null)
    {
        AccessControl.Require(ResourceStorage, ActionView);
        return await _storageRepository.GetDistinctTuListAsync(khu);
    }

    public async Task<List<StorageZoneDto>> GetZonesAsync()
    {
        AccessControl.Require(ResourceStorage, ActionView);
        return await _storageRepository.GetZonesSummaryAsync();
    }

    public async Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        if (string.IsNullOrWhiteSpace(khu))
            throw new ArgumentException("Tên khu vực không được để trống.", nameof(khu));

        return await _storageRepository.GetCabinetsByZoneAsync(khu.Trim());
    }

    public async Task<StorageZoneDto?> GetZoneAsync(string khu)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        if (string.IsNullOrWhiteSpace(khu))
            throw new ArgumentException("Tên khu vực không được để trống.", nameof(khu));

        return await _storageRepository.GetZoneSummaryAsync(khu.Trim());
    }

    public async Task<List<StorageMovementHistoryDto>> GetMovementHistoryAsync(long maHoSoThiThe)
    {
        AccessControl.RequireAny((ResourceStorage, ActionView), (ResourceBody, ActionView));

        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        return await _storageRepository.GetMovementHistoryAsync(maHoSoThiThe);
    }

    public async Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null)
    {
        AccessControl.Require(ResourceStorage, ActionView);
        return await _storageRepository.GetAvailableLocationsAsync(khu, tu);
    }

    public async Task<StorageCapacityCheckDto> CheckCapacityAsync(int maViTri)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        if (maViTri <= 0)
            throw new ArgumentException("Mã vị trí lưu trữ không hợp lệ.", nameof(maViTri));

        var status = await _storageRepository.GetLocationAvailabilityAsync(maViTri)
            ?? throw new KeyNotFoundException($"Không tìm thấy vị trí lưu trữ #{maViTri}.");

        var conCho = status.ConTrong > 0;
        var thongBao = conCho
            ? $"Ngăn [{status.ViTriDayDu}] còn {status.ConTrong}/{status.SucChua} chỗ trống."
            : $"Ngăn [{status.ViTriDayDu}] đã đầy ({status.DangChua}/{status.SucChua}). Vui lòng chọn ngăn khác.";

        return new StorageCapacityCheckDto
        {
            MaViTri = status.MaViTri,
            Khu = status.Khu,
            Tu = status.Tu,
            Ngan = status.Ngan,
            SucChua = status.SucChua,
            DangChua = status.DangChua,
            ConTrong = status.ConTrong,
            TrangThaiViTri = status.TrangThaiViTri,
            ConCho = conCho,
            ThongBao = thongBao
        };
    }

    public async Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        var cleanKhu = string.IsNullOrWhiteSpace(khu) ? null : khu.Trim();
        var cleanTu = string.IsNullOrWhiteSpace(tu) ? null : tu.Trim();
        return await _storageRepository.GetAvailableLocationsForAssignmentAsync(cleanKhu, cleanTu);
    }

    public async Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(AssignStorageLocationRequest request)
    {
        AccessControl.Require(ResourceStorage, ActionUpdate);

        ArgumentNullException.ThrowIfNull(request);

        if (request.MaHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể phải lớn hơn 0.", nameof(request));

        if (request.MaViTri <= 0)
            throw new ArgumentException("Mã vị trí lưu trữ phải lớn hơn 0.", nameof(request));

        var maTaiKhoan = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceStorage, ActionUpdate);

        return await _storageRepository.AssignStorageLocationAsync(request.MaHoSoThiThe, request.MaViTri, maTaiKhoan);
    }

    private static StorageLocationDto MapToDto(StorageLocation x) => new()
    {
        MaViTri = x.MaViTri,
        Khu = x.Khu,
        Tu = x.Tu,
        Ngan = x.Ngan,
        SucChua = x.SucChua
    };

    public async Task<MoveStorageResultDto> MoveBodyAsync(MoveStorageRequest request)
    {
        AccessControl.Require(ResourceStorage, ActionUpdate);
        var maTaiKhoan = AccessControl.UserId ?? throw AccessControl.NotLoggedIn(ResourceStorage, ActionUpdate);

        ArgumentNullException.ThrowIfNull(request);

        if (request.MaHoSoThiThe <= 0)
            throw new InvalidOperationException("Mã hồ sơ thi thể không hợp lệ.");

        if (request.MaViTriMoi <= 0)
            throw new InvalidOperationException("Vui lòng chọn ngăn lưu trữ mới hợp lệ.");

        var lyDo = request.LyDoDiChuyen?.Trim();
        if (string.IsNullOrWhiteSpace(lyDo))
            throw new InvalidOperationException("Vui lòng nhập lý do điều chuyển thi thể.");

        var viTriMoi = await _storageRepository.GetByIdAsync(request.MaViTriMoi)
            ?? throw new KeyNotFoundException($"Không tìm thấy vị trí lưu trữ mới có mã #{request.MaViTriMoi}.");

        var viTriCu = await _storageRepository.GetCurrentLocationByBodyIdAsync(request.MaHoSoThiThe);
        if (viTriCu != null && viTriCu.MaViTri == request.MaViTriMoi)
        {
            throw new InvalidOperationException(
                $"Thi thể #{request.MaHoSoThiThe} hiện đang được lưu giữ tại [{viTriCu.Khu} - {viTriCu.Tu} - {viTriCu.Ngan}]. Vui lòng chọn ngăn lưu trữ khác.");
        }

        await _storageRepository.MoveBodyToLocationAsync(
            request.MaHoSoThiThe,
            request.MaViTriMoi,
            maTaiKhoan,
            lyDo,
            viTriCu,
            viTriMoi);

        var viTriCuHienThi = viTriCu == null ? "Chưa xếp vị trí" : $"{viTriCu.Khu} - {viTriCu.Tu} - {viTriCu.Ngan}";
        var viTriMoiHienThi = $"{viTriMoi.Khu} - {viTriMoi.Tu} - {viTriMoi.Ngan}";

        return new MoveStorageResultDto
        {
            MaHoSoThiThe = request.MaHoSoThiThe,
            MaViTriCu = viTriCu?.MaViTri,
            ViTriCuHienThi = viTriCuHienThi,
            MaViTriMoi = viTriMoi.MaViTri,
            ViTriMoiHienThi = viTriMoiHienThi,
            LyDoDiChuyen = lyDo,
            ThoiGianDiChuyen = DateTime.Now,
            Message = $"Đã điều chuyển thi thể #{request.MaHoSoThiThe} từ [{viTriCuHienThi}] sang [{viTriMoiHienThi}]."
        };
    }

    public async Task<StorageMapDto> GetStorageMapAsync(string? khu = null, string? tu = null)
    {
        AccessControl.Require(ResourceStorage, ActionView);

        var all = await _storageRepository.GetCompartmentMapAsync();
        var khuList = all.Select(x => x.Khu).Distinct().OrderBy(x => x).ToList();

        var selectedKhu = string.IsNullOrWhiteSpace(khu) ? null : khu.Trim();
        var inKhu = selectedKhu == null ? new List<StorageMapCompartmentDto>() : all.Where(x => string.Equals(x.Khu?.Trim(), selectedKhu, StringComparison.OrdinalIgnoreCase)).ToList();
        var tuList = inKhu.Select(x => x.Tu).Distinct().OrderBy(x => x).ToList();

        var selectedTu = string.IsNullOrWhiteSpace(tu) ? null : tu.Trim();
        var cells = selectedKhu == null
            ? new List<StorageMapCompartmentDto>()
            : inKhu.Where(x => selectedTu == null || string.Equals(x.Tu?.Trim(), selectedTu, StringComparison.OrdinalIgnoreCase))
                   .OrderBy(x => x.Tu).ThenBy(x => x.Ngan).ToList();

        return new StorageMapDto
        {
            DanhSachKhu = khuList,
            DanhSachTu = tuList,
            KhuDangChon = selectedKhu,
            TuDangChon = selectedTu,
            DanhSachNgan = cells,
            ThoiGianCapNhat = DateTime.Now
        };
    }
}
