using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Repositories.Interfaces;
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
public sealed class IdentificationController : ControllerBase
{
    private readonly IIdentificationService _service;
    private readonly ApplicationDbContext? _db;

    public IdentificationController(
        IIdentificationService? service = null,
        ApplicationDbContext? db = null)
    {
        _service = service ?? new IdentificationService(repository: null, db: db);
        _db = db;
    }

    /// <summary>Chạy đối sánh cho một hồ sơ thi thể qua sp_ChayDoiSanh (Task 9.1).</summary>
    [HttpPost("match")]
    [RequirePermission(ResourceMatching, ActionCreate)]
    public async Task<ActionResult<IdentificationMatchResultDto>> RunMatch(
        [FromBody] IdentificationMatchRequest request)
    {
        try
        {
            var result = await _service.RunMatchingAsync(request);
            return Ok(result);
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

    /// <summary>Tính trực tiếp 3 điểm thành phần (fn_DiemCoBan, fn_DiemDiaDiem, fn_DiemThoiGian) cho một cặp hồ sơ (Task 9.1).</summary>
    [HttpGet("component-scores")]
    [RequirePermission(ResourceMatching, ActionView)]
    public async Task<ActionResult<ComponentMatchScores>> GetComponentScores(
        [FromQuery] long maHoSoThiThe,
        [FromQuery] long maHoSoMatTich)
    {
        try
        {
            var scores = await _service.EvaluateComponentScoresAsync(maHoSoThiThe, maHoSoMatTich);
            return Ok(scores);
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

    /// <summary>Tạo/cập nhật danh sách ứng viên đối sánh cho một hồ sơ thi thể và truy vấn từ v_DoiSanhChiTiet (Task 9.3).</summary>
    [HttpPost("bodies/{maHoSoThiThe:long}/candidates")]
    [RequirePermission(ResourceMatching, ActionCreate)]
    public async Task<ActionResult<List<CandidateDetailDto>>> GenerateCandidates(
        long maHoSoThiThe,
        [FromQuery] decimal diemToiThieu = 50)
    {
        try
        {
            var candidates = await _service.GenerateCandidatesAsync(maHoSoThiThe, diemToiThieu);
            return Ok(candidates);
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

    /// <summary>Lấy danh sách ứng viên đối sánh của một hồ sơ thi thể từ v_DoiSanhChiTiet (Task 9.3).</summary>
    [HttpGet("bodies/{maHoSoThiThe:long}/candidates")]
    [RequirePermission(ResourceMatching, ActionView)]
    public async Task<ActionResult<List<CandidateDetailDto>>> GetCandidatesByBodyId(
        long maHoSoThiThe,
        [FromQuery] decimal? diemToiThieu = null)
    {
        try
        {
            var candidates = await _service.GetCandidatesByBodyIdAsync(maHoSoThiThe, diemToiThieu);
            return Ok(candidates);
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
    [RequirePermission(ResourceVerification, ActionCreate)]
    public async Task<ActionResult<CreateVerificationResultDto>> CreateVerification(
        long maDoiSanh,
        [FromBody] CreateVerificationFromMatchRequest? request)
    {
        AccessControl.Require(ResourceVerification, ActionCreate);
        if (maDoiSanh <= 0)
            return BadRequest(new { message = "Mã ứng viên đối sánh không hợp lệ." });

        await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
        var db = _db ?? ownedDb!;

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

    /// <summary>So sánh trực tiếp ảnh thi thể và ảnh người mất tích qua AI ArcFace ONNX / Embedding (Task 9.4, 9.5 &amp; 15.4).</summary>
    [HttpPost("compare-images")]
    [RequireAnyPermission("MATCHING:VIEW", "MATCHING:CREATE")]
    public async Task<ActionResult<object>> CompareImages(
        [FromBody] CompareProfileImagesRequest request,
        CancellationToken ct = default)
    {
        AccessControl.RequireAny((ResourceMatching, ActionView), (ResourceMatching, ActionCreate));
        if (request.MaHoSoThiThe <= 0 || request.MaHoSoMatTich <= 0)
            return BadRequest(new { message = "Mã hồ sơ thi thể và người mất tích phải hợp lệ." });

        await using var ownedDb = _db == null ? AppRuntime.NewDb() : null;
        var db = _db ?? ownedDb!;

        var bodyImgId = await db.Images
            .Where(x => x.MaHoSoThiThe == request.MaHoSoThiThe && x.TrangThai == "HoatDong")
            .OrderByDescending(x => x.ThoiGianTaiLen)
            .Select(x => (long?)x.MaHinhAnh)
            .FirstOrDefaultAsync(ct);

        var missingImgId = await db.Images
            .Where(x => x.MaHoSoMatTich == request.MaHoSoMatTich && x.TrangThai == "HoatDong")
            .OrderByDescending(x => x.ThoiGianTaiLen)
            .Select(x => (long?)x.MaHinhAnh)
            .FirstOrDefaultAsync(ct);

        if (!bodyImgId.HasValue || !missingImgId.HasValue)
        {
            return BadRequest(new
            {
                message = !bodyImgId.HasValue && !missingImgId.HasValue
                    ? "Cả hai hồ sơ đều chưa có hình ảnh để đối sánh AI."
                    : !bodyImgId.HasValue
                        ? "Hồ sơ thi thể chưa có hình ảnh để đối sánh AI."
                        : "Hồ sơ người mất tích chưa có hình ảnh để đối sánh AI."
            });
        }

        var imageService = new ImageService(db);
        var bytesA = await imageService.DocDuLieuHinhAnhAsync(bodyImgId.Value, coQuyenXemNhayCam: true);
        var bytesB = await imageService.DocDuLieuHinhAnhAsync(missingImgId.Value, coQuyenXemNhayCam: true);
        if (bytesA == null || bytesB == null)
            return NotFound(new { message = "Không đọc được tệp ảnh từ kho lưu trữ." });

        try
        {
            var aiRes = await AiResultClient.CompareFacesAsync(
                bytesA, $"body_{bodyImgId.Value}.jpg",
                bytesB, $"missing_{missingImgId.Value}.jpg",
                threshold: 75.0,
                preferFace: true,
                ct: ct);

            return Ok(new
            {
                maHoSoThiThe = request.MaHoSoThiThe,
                maHoSoMatTich = request.MaHoSoMatTich,
                bodyImageId = bodyImgId.Value,
                missingImageId = missingImgId.Value,
                aiRes.SimilarityScore,
                aiRes.CosineSimilarity,
                aiRes.EuclideanDistance,
                aiRes.IsMatch,
                aiRes.Confidence,
                aiRes.MatchLevel,
                aiRes.RecommendedCosineThreshold,
                aiRes.FaceDetectedA,
                aiRes.FaceDetectedB,
                aiRes.AlignedA,
                aiRes.AlignedB,
                aiRes.EmbeddingDim,
                aiRes.ModelName,
                aiRes.IsAdvisoryOnly,
                aiRes.AdvisoryLabel,
                aiRes.Disclaimer,
                aiRes.Warnings
            });
        }
        catch (AiServiceException ex)
        {
            return StatusCode(503, new { message = ex.Message, code = ex.Code });
        }
    }
}

public sealed class CompareProfileImagesRequest
{
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
}
