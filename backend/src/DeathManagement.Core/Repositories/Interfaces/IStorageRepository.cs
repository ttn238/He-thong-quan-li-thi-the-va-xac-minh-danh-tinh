using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;

namespace DeathManagement.API.Repositories.Interfaces;

public interface IStorageRepository
{
    Task<PagedResult<StorageLocation>> GetPagedListAsync(StorageLocationFilterRequest filter);
    Task<List<StorageLocation>> GetAllAsync();
    Task<StorageLocation?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(string khu, string tu, string ngan, int? excludeId = null);
    Task<bool> HasStorageHistoryAsync(int id);
    Task<StorageLocation> AddAsync(StorageLocation location);
    Task UpdateAsync(StorageLocation location);
    Task DeleteAsync(StorageLocation location);
    Task<List<string>> GetDistinctKhuListAsync();
    Task<List<string>> GetDistinctTuListAsync(string? khu = null);

    /// <summary>
    /// Thống kê danh sách các Khu lưu trữ kèm sức chứa, tình trạng lấp đầy và cảnh báo (Task 7.2)
    /// </summary>
    Task<List<StorageZoneDto>> GetZonesSummaryAsync();

    /// <summary>
    /// Lấy danh sách các Tủ trong một Khu kèm thông tin sức chứa và danh sách ngăn (Task 7.2)
    /// </summary>
    Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu);

    /// <summary>
    /// Thống kê chi tiết một Khu lưu trữ cụ thể (Task 7.2)
    /// </summary>
    Task<StorageZoneDto?> GetZoneSummaryAsync(string khu);

    /// <summary>
    /// Tra cứu dòng thời gian (Timeline) các lần xếp và luân chuyển vị trí của một hồ sơ thi thể (Task 7.7)
    /// </summary>
    Task<List<StorageMovementHistoryDto>> GetMovementHistoryAsync(long maHoSoThiThe)
        => Task.FromResult(new List<StorageMovementHistoryDto>());

    /// <summary>
    /// Truy vấn view v_TinhTrangViTri lấy danh sách ngăn còn chỗ trống (ConTrong > 0) theo Khu/Tủ (Task 7.5)
    /// </summary>
    Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null);

    /// <summary>
    /// Truy vấn tình trạng sức chứa hiện tại của một ngăn từ view v_TinhTrangViTri (Task 7.5)
    /// </summary>
    Task<StorageLocationAvailabilityDto?> GetLocationAvailabilityAsync(int maViTri);

    /// <summary>
    /// Lấy danh sách các ngăn lưu trữ còn chỗ trống (ConTrong > 0) từ view v_TinhTrangViTri phục vụ phân vị trí (Task 7.4)
    /// </summary>
    Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null);

    /// <summary>
    /// Gán vị trí ngăn lưu trữ cho hồ sơ thi thể qua thủ tục sp_XepViTri (Task 7.4)
    /// </summary>
    Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(long maHoSoThiThe, int maViTri, long maTaiKhoan);


    /// <summary>
    /// Lấy danh sách tình trạng toàn bộ vị trí lưu trữ theo thời gian thực từ view v_TinhTrangViTri.
    /// </summary>
    Task<List<StorageLocationStatusDto>> GetLocationStatusesAsync();

    /// <summary>
    /// Lấy toàn bộ ngăn kèm thi thể đang lưu giữ (v_TinhTrangViTri + v_ViTriHienTai) phục vụ sơ đồ lưới.
    /// </summary>
    Task<List<StorageMapCompartmentDto>> GetCompartmentMapAsync();

    /// <summary>
    /// Lấy vị trí lưu trữ hiện tại của một hồ sơ thi thể từ view v_ViTriHienTai.
    /// </summary>
    Task<StorageLocation?> GetCurrentLocationByBodyIdAsync(long maHoSoThiThe);

    /// <summary>
    /// Điều chuyển thi thể sang ngăn lưu trữ mới bằng thủ tục sp_XepViTri và ghi nhật ký lý do điều chuyển.
    /// </summary>
    Task MoveBodyToLocationAsync(
        long maHoSoThiThe,
        int maViTriMoi,
        long maTaiKhoan,
        string lyDoDiChuyen,
        StorageLocation? viTriCu,
        StorageLocation viTriMoi);
}
