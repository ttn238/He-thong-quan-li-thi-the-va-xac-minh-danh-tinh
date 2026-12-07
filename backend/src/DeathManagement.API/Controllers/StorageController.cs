using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.API.Controllers;

[ApiController]
[Route("api/v1/storage-locations")]
[Route("api/v1/storage")]
public class StorageController : ControllerBase
{
    private readonly IStorageService _storageService;
    private readonly IMortuaryService _mortuaryService;

    public StorageController(IStorageService? storageService = null, IMortuaryService? mortuaryService = null)
    {
        _storageService = storageService ?? new StorageService();
        _mortuaryService = mortuaryService ?? new MortuaryService();
    }

    /// <summary>
    /// Báo cáo tổng quan công suất kho lưu trữ nhà tang lễ / nhà xác theo thời gian thực từ view v_TinhTrangViTri.
    /// GET /api/v1/storage/overview
    /// </summary>
    [HttpGet("overview")]
    [Authorize]
    public async Task<ActionResult<MortuarySummaryDto>> GetOverview()
    {
        var overview = await _mortuaryService.GetOverviewAsync();
        return Ok(overview);
    }

    /// <summary>
    /// Sơ đồ lưới ngăn lạnh theo Khu -> Tủ -> Ngăn (màu theo v_TinhTrangViTri).
    /// GET /api/v1/storage/map?khu=A&amp;tu=A01
    /// </summary>
    [HttpGet("map")]
    [Authorize]
    public async Task<ActionResult<StorageMapDto>> GetMap([FromQuery] string? khu = null, [FromQuery] string? tu = null)
    {
        var map = await _storageService.GetStorageMapAsync(khu, tu);
        return Ok(map);
    }

    /// <summary>
    /// Điều chuyển thi thể từ ngăn lưu trữ hiện tại sang ngăn lưu trữ mới qua thủ tục sp_XepViTri (Task 7.6).
    /// POST /api/v1/storage/move
    /// </summary>
    [HttpPost("move")]
    [Authorize]
    public async Task<ActionResult<MoveStorageResultDto>> MoveBody([FromBody] MoveStorageRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _storageService.MoveBodyAsync(request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy dòng thời gian lịch sử xếp và luân chuyển vị trí của một hồ sơ thi thể (Task 7.7)
    /// GET /api/v1/storage/history/{maHoSoThiThe}
    /// </summary>
    [HttpGet("history/{maHoSoThiThe:long}")]
    [Authorize]
    public async Task<ActionResult<List<StorageMovementHistoryDto>>> GetMovementHistory(long maHoSoThiThe)
    {
        try
        {
            var history = await _storageService.GetMovementHistoryAsync(maHoSoThiThe);
            return Ok(history);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Thống kê nhanh danh sách các Khu lưu trữ (Khu A, Khu B...), sức chứa, tỉ lệ lấp đầy và cảnh báo khi đầy 100%
    /// GET /api/v1/storage/zones
    /// </summary>
    [HttpGet("zones")]
    [Authorize]
    public async Task<ActionResult<List<StorageZoneDto>>> GetZones()
    {
        var zones = await _storageService.GetZonesAsync();
        return Ok(zones);
    }

    /// <summary>
    /// Lấy danh sách các Tủ trong một Khu lưu trữ và danh sách các ngăn kèm trạng thái sức chứa
    /// GET /api/v1/storage/zones/{khu}/cabinets
    /// </summary>
    [HttpGet("zones/{khu}/cabinets")]
    [Authorize]
    public async Task<ActionResult<List<StorageCabinetDto>>> GetCabinetsByZone(string khu)
    {
        if (string.IsNullOrWhiteSpace(khu))
            return BadRequest(new { message = "Vui lòng chỉ định tên Khu lưu trữ." });

        var cabinets = await _storageService.GetCabinetsByZoneAsync(khu);
        return Ok(cabinets);
    }

    /// <summary>
    /// Lấy thông tin thống kê chi tiết của một Khu lưu trữ
    /// GET /api/v1/storage/zones/{khu}
    /// </summary>
    [HttpGet("zones/{khu}")]
    [Authorize]
    public async Task<ActionResult<StorageZoneDto>> GetZone(string khu)
    {
        if (string.IsNullOrWhiteSpace(khu))
            return BadRequest(new { message = "Vui lòng chỉ định tên Khu lưu trữ." });

        var zone = await _storageService.GetZoneAsync(khu);
        if (zone == null)
            return NotFound(new { message = $"Không tìm thấy khu lưu trữ '{khu}'." });

        return Ok(zone);
    }

    /// <summary>
    /// Lấy danh sách các ngăn còn chỗ trống (ConTrong > 0) từ view v_TinhTrangViTri theo Khu/Tủ (Task 7.5)
    /// GET /api/v1/storage/available-locations?khu=...&tu=...
    /// </summary>
    [HttpGet("available-locations")]
    [Authorize]
    public async Task<ActionResult<List<StorageLocationAvailabilityDto>>> GetAvailableLocations(
        [FromQuery] string? khu = null,
        [FromQuery] string? tu = null)
    {
        var items = await _storageService.GetAvailableLocationsAsync(khu, tu);
        return Ok(items);
    }

    /// <summary>
    /// Kiểm tra sức chứa của một ngăn lưu trữ trước khi tiếp nhận / điều chuyển (Task 7.5)
    /// GET /api/v1/storage/{id}/capacity
    /// </summary>
    [HttpGet("{id:int}/capacity")]
    [Authorize]
    public async Task<ActionResult<StorageCapacityCheckDto>> CheckCapacity(int id)
    {
        try
        {
            var result = await _storageService.CheckCapacityAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy danh sách vị trí lưu trữ có phân trang và lọc theo Khu, Tủ, từ khóa
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<PagedResult<StorageLocationDto>>> GetPaged([FromQuery] StorageLocationFilterRequest filter)
    {
        var result = await _storageService.GetPagedListAsync(filter);
        return Ok(result);
    }

    /// <summary>
    /// Lấy chi tiết thông tin một vị trí lưu trữ theo mã định danh
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<StorageLocationDto>> GetById(int id)
    {
        var location = await _storageService.GetByIdAsync(id);
        if (location == null)
            return NotFound(new { message = $"Không tìm thấy vị trí lưu trữ với mã #{id}." });

        return Ok(location);
    }

    /// <summary>
    /// Lấy danh sách các Khu lưu trữ hiện có để nạp vào bộ lọc dropdown
    /// </summary>
    [HttpGet("areas")]
    [Authorize]
    public async Task<ActionResult<List<string>>> GetAreas()
    {
        var areas = await _storageService.GetDistinctKhuListAsync();
        return Ok(areas);
    }

    /// <summary>
    /// Thêm mới một vị trí ngăn lưu trữ (Yêu cầu quyền STORAGE:CREATE)
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<StorageLocationDto>> Create([FromBody] CreateStorageLocationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var created = await _storageService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.MaViTri }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Cập nhật thông tin vị trí lưu trữ (Yêu cầu quyền STORAGE:UPDATE)
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<StorageLocationDto>> Update(int id, [FromBody] UpdateStorageLocationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var updated = await _storageService.UpdateAsync(id, request);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Xóa một vị trí lưu trữ (Chỉ khi chưa có lịch sử lưu trữ thi thể)
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _storageService.DeleteAsync(id);
            return Ok(new { message = $"Đã xóa thành công vị trí lưu trữ #{id}." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy danh sách các ngăn lưu trữ còn chỗ trống phục vụ phân vị trí cho thi thể (Task 7.4)
    /// GET /api/v1/storage/available?khu=...&amp;tu=...
    /// </summary>
    [HttpGet("available")]
    [Authorize]
    public async Task<ActionResult<List<AvailableStorageLocationDto>>> GetAvailable(
        [FromQuery] string? khu = null,
        [FromQuery] string? tu = null)
    {
        var items = await _storageService.GetAvailableLocationsForAssignmentAsync(khu, tu);
        return Ok(items);
    }

    /// <summary>
    /// Gán vị trí ngăn lưu trữ cho hồ sơ thi thể bằng thủ tục sp_XepViTri (Yêu cầu quyền STORAGE:UPDATE - Task 7.4)
    /// POST /api/v1/storage/assign
    /// </summary>
    [HttpPost("assign")]
    [Authorize]
    public async Task<ActionResult<AssignStorageLocationResultDto>> Assign([FromBody] AssignStorageLocationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _storageService.AssignStorageLocationAsync(request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Tiếp nhận thi thể vào nhà tang lễ / kho lưu trữ (Task 7.9).
    /// POST /api/v1/storage/receive
    /// </summary>
    [HttpPost("receive")]
    [Authorize]
    public async Task<ActionResult<ReceiveBodyResultDto>> ReceiveBody([FromBody] ReceiveBodyRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var result = await _storageService.ReceiveBodyAsync(request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
