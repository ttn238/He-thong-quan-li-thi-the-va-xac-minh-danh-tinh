using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/identification")]
[Route("api/identification")]
public sealed class IdentificationController(ApplicationDbContext db, IIdentificationService? identificationService = null) : ControllerBase
{
    private readonly IIdentificationService _service = identificationService ?? new IdentificationService(db);
    /// <summary>Chạy đối sánh cho một hồ sơ thi thể qua sp_ChayDoiSanh.</summary>
    [HttpPost("match")]
    public async Task<ActionResult<IdentificationMatchResultDto>> RunMatch(
        [FromBody] IdentificationMatchRequest request)
    {
        AccessControl.Require(ResourceMatching, ActionCreate);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        if (request.MaHoSoThiThe <= 0)
            return BadRequest(new { message = "Vui lòng chọn hồ sơ thi thể hợp lệ." });
        if (request.DiemToiThieu is < 0 or > 100)
            return BadRequest(new { message = "Ngưỡng điểm cần nằm trong khoảng 0–100." });

        var bodyStatus = await db.Bodies.AsNoTracking()
            .Where(x => x.MaHoSoThiThe == request.MaHoSoThiThe)
            .Select(x => x.TrangThai)
            .FirstOrDefaultAsync();
        if (bodyStatus == null)
            return NotFound(new { message = "Không tìm thấy hồ sơ thi thể đã chọn." });
        if (bodyStatus is "DaXacDinh" or "DaBanGiao" or "DongHoSo")
            return BadRequest(new { message = "Hồ sơ đã xác định hoặc đóng, không thể chạy đối sánh mới." });

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceMatching, ActionCreate);

        var parameters = await _service.GetMatchingParametersAsync();
        var rows = await db.Database.SqlQuery<MatchProcedureRow>($"""
            EXEC dbo.sp_ChayDoiSanh {request.MaHoSoThiThe}, {userId}, {request.DiemToiThieu}
            """).ToListAsync();

        return Ok(new IdentificationMatchResultDto
        {
            MaHoSoThiThe = request.MaHoSoThiThe,
            TongUngVien = rows.Count,
            DiemToiThieu = request.DiemToiThieu,
            ThoiGianChay = DateTime.Now,
            ThamSoApDung = parameters,
            UngVien = rows
                .OrderByDescending(x => x.DiemDoiSanh ?? -1)
                .Select(x => new IdentificationCandidateDto
                {
                    MaDoiSanh = x.MaDoiSanh,
                    MaHoSoThiThe = request.MaHoSoThiThe,
                    MaHoSoMatTich = x.MaHoSoMatTich,
                    HoTen = x.HoTen,
                    DiemDoiSanh = x.DiemDoiSanh,
                    MucDoPhuHop = x.MucDoPhuHop,
                    TrangThai = x.TrangThai,
                    TieuChi = x.TieuChi,
                    PhanRaDiem = _service.BuildBreakdownFromTieuChi(x.TieuChi, x.DiemDoiSanh, x.MucDoPhuHop, parameters)
                }).ToList()
        });
    }

    /// <summary>Tính và phân rã điểm tương đồng theo trọng số động trong ThamSoHeThong (Task 9.2).</summary>
    [HttpPost("similarity-score")]
    public async Task<ActionResult<SimilarityBreakdownDto>> CalculateSimilarityScore(
        [FromBody] SimilarityScoreRequest request)
    {
        AccessControl.Require(ResourceMatching, ActionView);
        try
        {
            var result = await _service.CalculateSimilarityScoreAsync(
                request.DiemCoBan,
                request.DiemDiaDiem,
                request.DiemThoiGian);
            return Ok(result);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Kết hợp điểm dữ liệu SQL + điểm hình ảnh AI theo tỷ trọng chuẩn 30/25/20/15/10 và cập nhật bảng DoiSanh (Task 9.7).
    /// </summary>
    [HttpPost("combined-score")]
    public async Task<ActionResult<CombinedMatchScoreDto>> CalculateCombinedScore(
        [FromBody] CombinedMatchScoreRequest request)
    {
        AccessControl.Require(ResourceMatching, ActionCreate);
        try
        {
            var result = await _service.CalculateCombinedMatchScoreAsync(request);
            return Ok(result);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Tạo phiên thẩm tra từ một ứng viên đối sánh.</summary>
    [HttpPost("matches/{maDoiSanh:long}/verification")]
    public async Task<ActionResult<CreateVerificationResultDto>> CreateVerification(
        long maDoiSanh,
        [FromBody] CreateVerificationFromMatchRequest? request)
    {
        AccessControl.Require(ResourceVerification, ActionCreate);
        if (maDoiSanh <= 0)
            return BadRequest(new { message = "Mã ứng viên đối sánh không hợp lệ." });

        var match = await db.Database.SqlQuery<MatchLinkRow>($"""
            SELECT MaHoSoThiThe, MaHoSoMatTich, TrangThai
            FROM dbo.DoiSanh
            WHERE MaDoiSanh = {maDoiSanh}
            """).FirstOrDefaultAsync();
        if (match == null) return NotFound(new { message = "Không tìm thấy ứng viên đối sánh." });
        if (match.TrangThai != "ChoXuLy")
            return Conflict(new { message = "Ứng viên này đã có phiên thẩm tra đang thực hiện." });

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceVerification, ActionCreate);
        var output = new SqlParameter("@MaXacMinh", SqlDbType.BigInt)
        {
            Direction = ParameterDirection.Output
        };
        var method = string.IsNullOrWhiteSpace(request?.PhuongPhap)
            ? "Đối chiếu hồ sơ và hình ảnh"
            : request!.PhuongPhap!.Trim();
        if (method.Length > 100)
            return BadRequest(new { message = "Phương pháp thẩm tra tối đa 100 ký tự." });

        await db.Database.ExecuteSqlInterpolatedAsync($"""
            EXEC dbo.sp_TaoXacMinh
                @MaDoiSanh = {maDoiSanh},
                @MaTaiKhoan = {userId},
                @PhuongPhap = {method},
                @MaXacMinh = {output} OUT
            """);

        var created = new CreateVerificationResultDto
        {
            MaXacMinh = Convert.ToInt64(output.Value),
            MaDoiSanh = maDoiSanh,
            MaHoSoThiThe = match.MaHoSoThiThe,
            MaHoSoMatTich = match.MaHoSoMatTich,
            Message = "Đã tạo phiên thẩm tra xác minh. Cán bộ cần đối chiếu chứng cứ và tự đưa ra kết luận."
        };
        return Created($"/api/v1/verifications/history?maHoSoThiThe={match.MaHoSoThiThe}&maHoSoMatTich={match.MaHoSoMatTich}", created);
    }
}
