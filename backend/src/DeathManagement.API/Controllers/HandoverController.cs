using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.API.Controllers;

/// <summary>
/// API quản lý quy trình bàn giao thi thể nhiều bước:
/// Lập phiếu (sp_LapBanGiao) -> KIEMTRA -> GIAO -> XACNHAN | HUY (sp_BuocBanGiao) (Task 7.10 — QLTT-76).
/// </summary>
[ApiController]
[Route("api/handovers")]
[Route("api/v1/handovers")]
public class HandoverController : ControllerBase
{
    private readonly IHandoverService _handoverService;

    public HandoverController(IHandoverService? handoverService = null)
    {
        _handoverService = handoverService ?? new HandoverService();
    }

    /// <summary>
    /// Lấy danh mục trạng thái và quy tắc chuyển bước hợp lệ của quy trình bàn giao
    /// </summary>
    [HttpGet("status-rules")]
    public IActionResult GetStatusRules()
    {
        var rules = Handover.ValidStatuses.Select(s => new
        {
            TrangThai = s,
            NhanTrangThai = Handover.GetStatusLabel(s),
            MauNen = Handover.GetStatusColorHex(s),
            MauChu = Handover.GetStatusTextColorHex(s),
            BuocTiepTheoHopLe = Handover.GetAllowedNextSteps(s).Select(step => new
            {
                Buoc = step,
                NhanBuoc = Handover.GetStepLabel(step),
                TrangThaiDich = Handover.GetTargetStatusForStep(step)
            })
        });
        return Ok(rules);
    }

    /// <summary>
    /// Lấy danh sách phiếu bàn giao có phân trang và lọc (Yêu cầu quyền HANDOVER:VIEW)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<HandoverDto>>> GetPaged([FromQuery] HandoverFilterRequest filter)
    {
        try
        {
            var result = await _handoverService.GetPagedListAsync(filter);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy danh sách các ca đã duyệt xác minh (v_CapDaXacDinh) và đủ điều kiện lập bàn giao (DaXacDinh)
    /// </summary>
    [HttpGet("eligible")]
    public async Task<ActionResult<List<HandoverEligibleCaseDto>>> GetEligibleCases()
    {
        var items = await _handoverService.GetEligibleCasesAsync();
        return Ok(items);
    }

    /// <summary>
    /// Lấy chi tiết một phiếu bàn giao theo mã định danh (Yêu cầu quyền HANDOVER:VIEW)
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<ActionResult<HandoverDto>> GetById(long id)
    {
        try
        {
            var handover = await _handoverService.GetByIdAsync(id);
            if (handover == null)
                return NotFound(new { message = $"Không tìm thấy phiếu bàn giao #{id}." });

            return Ok(handover);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lấy danh sách phiếu bàn giao gắn với một hồ sơ thi thể (Yêu cầu quyền HANDOVER:VIEW)
    /// </summary>
    [HttpGet("body/{maHoSoThiThe:long}")]
    public async Task<ActionResult<List<HandoverDto>>> GetByBodyId(long maHoSoThiThe)
    {
        try
        {
            var items = await _handoverService.GetByBodyIdAsync(maHoSoThiThe);
            return Ok(items);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Lập phiếu bàn giao thi thể mới qua sp_LapBanGiao (Yêu cầu quyền HANDOVER:CREATE)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<HandoverDto>> Create([FromBody] CreateHandoverRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var created = await _handoverService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.MaBanGiao }, created);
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
    /// Thực hiện một bước trong quy trình bàn giao qua sp_BuocBanGiao (KIEMTRA / GIAO / XACNHAN / HUY)
    /// </summary>
    [HttpPost("{id:long}/step")]
    public async Task<ActionResult<HandoverDto>> ExecuteStep(long id, [FromBody] HandoverStepRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        return await RunStepAsync(() => _handoverService.ExecuteStepAsync(id, request));
    }

    /// <summary>
    /// Bước 1: Kiểm tra hồ sơ bàn giao (ChoBanGiao -> DangKiemTra, yêu cầu HANDOVER:UPDATE)
    /// </summary>
    [HttpPost("{id:long}/inspect")]
    public Task<ActionResult<HandoverDto>> Inspect(long id) =>
        RunStepAsync(() => _handoverService.InspectAsync(id));

    /// <summary>
    /// Bước 2: Giao thi thể cho thân nhân (DangKiemTra -> DaGiao, yêu cầu HANDOVER:HANDOVER)
    /// </summary>
    [HttpPost("{id:long}/deliver")]
    public Task<ActionResult<HandoverDto>> Deliver(long id, [FromBody] HandoverStepRequest? request = null) =>
        RunStepAsync(() => _handoverService.DeliverAsync(id, request?.DiaDiem));

    /// <summary>
    /// Bước 3: Xác nhận hoàn tất bàn giao (DaGiao -> DaXacNhan, trigger tự chuyển thi thể sang DaBanGiao &amp; giải phóng ngăn lạnh, yêu cầu HANDOVER:CONFIRM)
    /// </summary>
    [HttpPost("{id:long}/confirm")]
    public Task<ActionResult<HandoverDto>> Confirm(long id) =>
        RunStepAsync(() => _handoverService.ConfirmAsync(id));

    /// <summary>
    /// Hủy phiếu bàn giao (ChoBanGiao / DangKiemTra -> Huy, yêu cầu HANDOVER:CREATE)
    /// </summary>
    [HttpPost("{id:long}/cancel")]
    public Task<ActionResult<HandoverDto>> Cancel(long id) =>
        RunStepAsync(() => _handoverService.CancelAsync(id));

    private async Task<ActionResult<HandoverDto>> RunStepAsync(Func<Task<HandoverDto>> action)
    {
        try
        {
            var updated = await action();
            return Ok(updated);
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
