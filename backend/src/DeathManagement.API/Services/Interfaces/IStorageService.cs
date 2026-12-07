using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;

namespace DeathManagement.API.Services.Interfaces;

public interface IStorageService
{
    Task<PagedResult<StorageLocationDto>> GetPagedListAsync(StorageLocationFilterRequest filter);
    Task<List<StorageLocationDto>> GetAllAsync();
    Task<StorageLocationDto?> GetByIdAsync(int id);
    Task<StorageLocationDto> CreateAsync(CreateStorageLocationRequest request);
    Task<StorageLocationDto> UpdateAsync(int id, UpdateStorageLocationRequest request);
    Task DeleteAsync(int id);
    Task<List<string>> GetDistinctKhuListAsync();
    Task<List<string>> GetDistinctTuListAsync(string? khu = null);

    /// <summary>
    /// Thống kê danh sách Khu lưu trữ kèm sức chứa và cảnh báo 100% (Task 7.2)
    /// </summary>
    Task<List<StorageZoneDto>> GetZonesAsync();

    /// <summary>
    /// Thống kê danh sách Tủ lưu trữ trong một Khu (Task 7.2)
    /// </summary>
    Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu);

    /// <summary>
    /// Lấy chi tiết thống kê một Khu lưu trữ (Task 7.2)
    /// </summary>
    Task<StorageZoneDto?> GetZoneAsync(string khu);

    /// <summary>
    /// Lấy dòng thời gian lịch sử di chuyển vị trí lưu trữ của hồ sơ thi thể (Task 7.7)
    /// </summary>
    Task<List<StorageMovementHistoryDto>> GetMovementHistoryAsync(long maHoSoThiThe);

    /// <summary>
    /// Lấy danh sách các ngăn đang còn chỗ trống (ConTrong > 0) từ view v_TinhTrangViTri theo Khu/Tủ (Task 7.5)
    /// </summary>
    Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null);

    /// <summary>
    /// Kiểm tra sức chứa của một ngăn lưu trữ trước khi tiếp nhận / điều chuyển (Task 7.5)
    /// </summary>
    Task<StorageCapacityCheckDto> CheckCapacityAsync(int maViTri);

    /// <summary>
    /// Lấy danh sách các ngăn lưu trữ còn trống phục vụ hộp thoại chọn ngăn (Task 7.4)
    /// </summary>
    Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null);

    /// <summary>
    /// Phân vị trí ngăn lưu trữ cho hồ sơ thi thể qua sp_XepViTri (yêu cầu quyền STORAGE:UPDATE - Task 7.4)
    /// </summary>
    Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(AssignStorageLocationRequest request);


    /// <summary>
    /// Điều chuyển thi thể từ ngăn lưu trữ hiện tại sang ngăn lưu trữ mới (Task 7.6).
    /// </summary>
    Task<MoveStorageResultDto> MoveBodyAsync(MoveStorageRequest request);

    /// <summary>
    /// Sơ đồ lưới ngăn lạnh phân tầng Khu -> Tủ -> Ngăn theo thời gian thực (Task 7.8).
    /// </summary>
    Task<StorageMapDto> GetStorageMapAsync(string? khu = null, string? tu = null);

    /// <summary>
    /// Tiếp nhận thi thể vào nhà tang lễ / kho lưu trữ (Task 7.9).
    /// Hỗ trợ tiếp nhận hồ sơ đã có hoặc lập hồ sơ mới kèm xếp ngăn lưu trữ còn trống.
    /// </summary>
    Task<ReceiveBodyResultDto> ReceiveBodyAsync(ReceiveBodyRequest request);
}
