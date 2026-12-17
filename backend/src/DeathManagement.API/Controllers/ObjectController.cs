using DeathManagement.API.DTOs.Object;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Controllers;

[ApiController]
[Route("api/v1/objects")]
[Authorize]
public class ObjectController : ControllerBase
{
    private readonly IObjectService _objectService;

    public ObjectController(IObjectService? objectService = null)
    {
        _objectService = objectService ?? new ObjectService();
    }

    [HttpGet]
    [RequirePermission(ResourceObject, ActionView)]
    public async Task<ActionResult<List<ObjectItemDto>>> GetList([FromQuery] ObjectFilterRequest filter)
    {
        var items = await _objectService.GetListAsync(filter);
        return Ok(items);
    }

    [HttpGet("categories")]
    [RequirePermission(ResourceObject, ActionView)]
    public async Task<ActionResult<List<ObjectCategoryDto>>> GetCategories()
    {
        var categories = await _objectService.GetCategoriesAsync();
        return Ok(categories);
    }

    [HttpGet("{id:long}")]
    [RequirePermission(ResourceObject, ActionView)]
    public async Task<ActionResult<ObjectItemDto>> GetById(long id)
    {
        var item = await _objectService.GetByIdAsync(id);
        if (item == null) return NotFound(new { message = $"Không tìm thấy đồ vật #{id}." });
        return Ok(item);
    }

    [HttpPost]
    [RequirePermission(ResourceObject, ActionCreate)]
    public async Task<ActionResult<ObjectItemDto>> Create([FromBody] CreateObjectItemRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var created = await _objectService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.MaDoVat }, created);
    }

    [HttpPut("{id:long}")]
    [RequirePermission(ResourceObject, ActionUpdate)]
    public async Task<ActionResult<ObjectItemDto>> Update(long id, [FromBody] UpdateObjectItemRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var updated = await _objectService.UpdateAsync(id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:long}")]
    [RequirePermission(ResourceObject, ActionDelete)]
    public async Task<IActionResult> Delete(long id)
    {
        await _objectService.DeleteAsync(id);
        return Ok(new { message = $"Đã xóa đồ vật #{id}." });
    }
}

