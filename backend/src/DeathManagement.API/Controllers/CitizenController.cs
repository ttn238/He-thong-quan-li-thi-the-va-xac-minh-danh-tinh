using DeathManagement.API.DTOs.Citizen;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.API.Controllers;

[ApiController]
[Route("api/v1/citizens")]
[Authorize]
public class CitizenController(ICitizenService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? keyword, [FromQuery] string? gioiTinh, [FromQuery] string? trangThai)
        => Ok(await service.GetAllAsync(keyword, gioiTinh, trangThai));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var item = await service.GetByIdAsync(id);
        return item is null ? NotFound(new { message = "Không tìm thấy hồ sơ công dân." }) : Ok(item);
    }

    [HttpGet("cccd/{cccd}")]
    public async Task<IActionResult> GetByCccd(string cccd)
    {
        var item = await service.GetByCccdAsync(cccd);
        return item is null ? NotFound(new { message = "Không tìm thấy công dân theo số CCCD này." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCitizenRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var created = await service.CreateAsync(req);
            return CreatedAtAction(nameof(GetById), new { id = created.MaCongDan }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateCitizenRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            return Ok(await service.UpdateAsync(id, req));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            await service.DeleteAsync(id);
            return NoContent();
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

    [HttpPatch("{id:long}/status")]
    public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateCitizenStatusRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var updated = await service.UpdateStatusAsync(id, req.TrangThai);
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
    }

    [HttpGet("match-body/{bodyId:long}")]
    public async Task<IActionResult> MatchBody(long bodyId)
        => Ok(await service.MatchBodyWithCitizensAsync(bodyId));

    [HttpGet("{id:long}/photo")]
    public async Task<IActionResult> GetPhoto(long id)
    {
        var item = await service.GetByIdAsync(id);
        if (item is null || string.IsNullOrWhiteSpace(item.AnhChanDung))
            return NotFound();

        var root = AppRuntime.Config["Storage:RootPath"] ?? @"D:\DeathManagementStorage";
        var rel = item.AnhChanDung.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.IsPathRooted(item.AnhChanDung) && System.IO.File.Exists(item.AnhChanDung)
            ? item.AnhChanDung
            : Path.Combine(root, rel);

        if (!System.IO.File.Exists(fullPath))
            return NotFound();

        var ext = Path.GetExtension(fullPath).ToLowerInvariant();
        var contentType = ext == ".png" ? "image/png" : "image/jpeg";
        return PhysicalFile(fullPath, contentType);
    }
}

