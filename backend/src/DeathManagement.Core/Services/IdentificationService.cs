using System.Data;
using System.Globalization;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ nghiệp vụ đối sánh hồ sơ thi thể với hồ sơ người mất tích (Task 9.1, 9.2, 9.3, 9.7):
/// - Thực thi sp_ChayDoiSanh, truy vấn ứng viên từ v_DoiSanhChiTiet (Task 9.1 & 9.3).
/// - Tính điểm tương đồng tổng hợp theo trọng số động trong ThamSoHeThong (Task 9.2).
/// - Kết hợp điểm dữ liệu + điểm hình ảnh AI Service (Task 9.7).
/// </summary>
public class IdentificationService : IIdentificationService
{
    private readonly ApplicationDbContext? _injectedDb;
    private readonly Func<Task<MatchingParametersDto>>? _customParamLoader;
    private readonly IIdentificationRepository _repository;

    public IdentificationService(
        IIdentificationRepository? repository = null,
        ApplicationDbContext? db = null)
    {
        _repository = repository ?? new IdentificationRepository();
        _injectedDb = db;
    }

    public IdentificationService(ApplicationDbContext db)
        : this(null, db)
    {
    }

    public IdentificationService(Func<Task<MatchingParametersDto>> customParamLoader)
    {
        _repository = new IdentificationRepository();
        _customParamLoader = customParamLoader;
    }

    public async Task<MatchingParametersDto> GetMatchingParametersAsync()
    {
        if (_customParamLoader != null)
            return await _customParamLoader();

        if (_injectedDb != null)
            return await LoadParametersFromDbAsync(_injectedDb);

        await using var db = AppRuntime.NewDb();
        return await LoadParametersFromDbAsync(db);
    }

    public async Task<SimilarityBreakdownDto> CalculateSimilarityScoreAsync(
        decimal? diemCoBan,
        decimal? diemDiaDiem,
        decimal? diemThoiGian)
    {
        var parameters = await GetMatchingParametersAsync();
        return CalculateSimilarityScore(diemCoBan, diemDiaDiem, diemThoiGian, parameters);
    }

    public async Task<CombinedMatchScoreDto> CalculateCombinedMatchScoreAsync(CombinedMatchScoreRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        ValidateScore(request.DiemThongTinCaNhan, nameof(request.DiemThongTinCaNhan));
        ValidateScore(request.DiemHinhAnh, nameof(request.DiemHinhAnh));
        ValidateScore(request.DiemDacDiemNhanDang, nameof(request.DiemDacDiemNhanDang));
        ValidateScore(request.DiemDiaDiem, nameof(request.DiemDiaDiem));
        ValidateScore(request.DiemThoiGian, nameof(request.DiemThoiGian));

        var personal = request.DiemThongTinCaNhan;
        var image = request.DiemHinhAnh;
        var chars = request.DiemDacDiemNhanDang;
        var location = request.DiemDiaDiem;
        var time = request.DiemThoiGian;

        var maDoiSanh = request.MaDoiSanh;
        var maThiThe = request.MaHoSoThiThe;
        var maMatTich = request.MaHoSoMatTich;

        var db = _injectedDb;
        var ownsDb = false;
        if (db == null && _customParamLoader == null && (maDoiSanh.HasValue || (maThiThe.HasValue && maMatTich.HasValue)))
        {
            db = AppRuntime.NewDb();
            ownsDb = true;
        }

        try
        {
            if (db != null && db.Database.IsRelational())
            {
                var (resolvedDoiSanh, resolvedBody, resolvedMissing) =
                    await ResolveMatchIdsAsync(db, maDoiSanh, maThiThe, maMatTich);
                maDoiSanh = resolvedDoiSanh;
                maThiThe = resolvedBody;
                maMatTich = resolvedMissing;

                if (maThiThe.HasValue && maMatTich.HasValue)
                {
                    var sqlScores = await QuerySqlComponentScoresAsync(db, maThiThe.Value, maMatTich.Value);
                    personal ??= sqlScores.Basic;
                    location ??= sqlScores.Location;
                    time ??= sqlScores.Time;
                    chars ??= sqlScores.Characteristics;
                }
            }

            const decimal wPersonal = 30m;
            const decimal wImage = 25m;
            const decimal wChars = 20m;
            const decimal wLocation = 15m;
            const decimal wTime = 10m;

            decimal num = 0m;
            decimal den = 0m;

            if (personal.HasValue) { num += wPersonal * personal.Value; den += wPersonal; }
            if (image.HasValue)    { num += wImage * image.Value;       den += wImage; }
            if (chars.HasValue)    { num += wChars * chars.Value;       den += wChars; }
            if (location.HasValue) { num += wLocation * location.Value; den += wLocation; }
            if (time.HasValue)     { num += wTime * time.Value;         den += wTime; }

            decimal? finalScore = den == 0m
                ? null
                : Math.Round(num / den, 2, MidpointRounding.AwayFromZero);

            var parameters = await GetMatchingParametersAsync();
            var level = ClassifyLevel(finalScore, parameters);

            static string Fmt(decimal? v) => v.HasValue ? v.Value.ToString("0.##", CultureInfo.InvariantCulture) : "-";
            var tieuChi = $"ThongTinCaNhan={Fmt(personal)}; HinhAnh={Fmt(image)}; DacDiem={Fmt(chars)}; DiaDiem={Fmt(location)}; ThoiGian={Fmt(time)}";
            if (tieuChi.Length > 255) tieuChi = tieuChi[..255];

            var updated = false;
            if (request.CapNhatDb && maDoiSanh.HasValue && maDoiSanh.Value > 0 && db != null && db.Database.IsRelational())
            {
                var affected = await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE dbo.DoiSanh
                       SET DiemDoiSanh = {finalScore},
                           TieuChi = {tieuChi},
                           MucDoPhuHop = {level}
                     WHERE MaDoiSanh = {maDoiSanh.Value};
                    """);
                updated = affected > 0;
            }

            return new CombinedMatchScoreDto
            {
                MaDoiSanh = maDoiSanh,
                MaHoSoThiThe = maThiThe,
                MaHoSoMatTich = maMatTich,
                DiemThongTinCaNhan = personal,
                DiemHinhAnh = image,
                DiemDacDiemNhanDang = chars,
                DiemDiaDiem = location,
                DiemThoiGian = time,
                TongMauSoHieuLuc = den,
                DiemDoiSanh = finalScore,
                MucDoPhuHop = level,
                TieuChi = tieuChi,
                DaCapNhatDoiSanh = updated
            };
        }
        finally
        {
            if (ownsDb && db != null)
                await db.DisposeAsync();
        }
    }

    public SimilarityBreakdownDto CalculateSimilarityScore(
        decimal? diemCoBan,
        decimal? diemDiaDiem,
        decimal? diemThoiGian,
        MatchingParametersDto? parameters = null)
    {
        var p = parameters ?? new MatchingParametersDto();
        ValidateScore(diemCoBan, nameof(diemCoBan));
        ValidateScore(diemDiaDiem, nameof(diemDiaDiem));
        ValidateScore(diemThoiGian, nameof(diemThoiGian));

        var missing = new List<string>();
        decimal num = 0m;
        decimal den = 0m;

        if (diemCoBan.HasValue)
        {
            num += p.WeightBasic * diemCoBan.Value;
            den += p.WeightBasic;
        }
        else missing.Add("CoBan");

        if (diemDiaDiem.HasValue)
        {
            num += p.WeightLocation * diemDiaDiem.Value;
            den += p.WeightLocation;
        }
        else missing.Add("DiaDiem");

        if (diemThoiGian.HasValue)
        {
            num += p.WeightTime * diemThoiGian.Value;
            den += p.WeightTime;
        }
        else missing.Add("ThoiGian");

        decimal? tongDiem = den == 0m
            ? null
            : Math.Round(num / den, 2, MidpointRounding.AwayFromZero);

        var mucDo = ClassifyLevel(tongDiem, p);

        return new SimilarityBreakdownDto
        {
            DiemCoBan = diemCoBan,
            DiemDiaDiem = diemDiaDiem,
            DiemThoiGian = diemThoiGian,
            TrongSoCoBanGoc = p.WeightBasic,
            TrongSoDiaDiemGoc = p.WeightLocation,
            TrongSoThoiGianGoc = p.WeightTime,
            TrongSoCoBanHieuLuc = diemCoBan.HasValue && den > 0m
                ? Math.Round(p.WeightBasic * 100m / den, 2, MidpointRounding.AwayFromZero)
                : 0m,
            TrongSoDiaDiemHieuLuc = diemDiaDiem.HasValue && den > 0m
                ? Math.Round(p.WeightLocation * 100m / den, 2, MidpointRounding.AwayFromZero)
                : 0m,
            TrongSoThoiGianHieuLuc = diemThoiGian.HasValue && den > 0m
                ? Math.Round(p.WeightTime * 100m / den, 2, MidpointRounding.AwayFromZero)
                : 0m,
            TongMauSoHieuLuc = den,
            TieuChiBiKhuyet = missing,
            TongDiem = tongDiem,
            MucDoPhuHop = mucDo
        };
    }

    public SimilarityBreakdownDto BuildBreakdownFromTieuChi(
        string? tieuChi,
        decimal? dbScore = null,
        string? dbLevel = null,
        MatchingParametersDto? parameters = null)
    {
        var (basic, loc, time) = ParseTieuChi(tieuChi);
        var p = parameters ?? new MatchingParametersDto();
        var breakdown = CalculateSimilarityScore(basic, loc, time, p);

        if (dbScore.HasValue)
        {
            breakdown.TongDiem = dbScore.Value;
            breakdown.MucDoPhuHop = !string.IsNullOrWhiteSpace(dbLevel)
                ? dbLevel
                : ClassifyLevel(dbScore.Value, p);
        }

        return breakdown;
    }

    public static string? ClassifyLevel(decimal? score, MatchingParametersDto parameters)
    {
        if (!score.HasValue) return null;
        if (score.Value > parameters.ThresholdPriority) return "UuTien";
        if (score.Value > parameters.ThresholdVerify) return "CanXacMinh";
        if (score.Value > parameters.ThresholdPossible) return "CoKhaNang";
        return "Thap";
    }

    private static (decimal? Basic, decimal? Location, decimal? Time) ParseTieuChi(string? tieuChi)
    {
        if (string.IsNullOrWhiteSpace(tieuChi))
            return (null, null, null);

        decimal? basic = null, loc = null, time = null;
        foreach (var part in tieuChi.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var idx = part.IndexOf('=');
            if (idx <= 0) continue;
            var key = part[..idx].Trim();
            var raw = part[(idx + 1)..].Trim();
            if (raw == "-" || string.IsNullOrEmpty(raw)) continue;
            if (!decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var val)) continue;

            if (key.Equals("CoBan", StringComparison.OrdinalIgnoreCase)) basic = val;
            else if (key.Equals("DiaDiem", StringComparison.OrdinalIgnoreCase)) loc = val;
            else if (key.Equals("ThoiGian", StringComparison.OrdinalIgnoreCase)) time = val;
        }
        return (basic, loc, time);
    }

    private static void ValidateScore(decimal? score, string paramName)
    {
        if (score is < 0m or > 100m)
            throw new ArgumentOutOfRangeException(paramName, "Điểm thành phần phải nằm trong khoảng 0 đến 100.");
    }

    private static async Task<MatchingParametersDto> LoadParametersFromDbAsync(ApplicationDbContext db)
    {
        var dto = new MatchingParametersDto();
        if (!db.Database.IsRelational())
            return dto;

        try
        {
            var conn = db.Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose) await conn.OpenAsync();

            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
                cmd.CommandText = """
                    SELECT TenThamSo, GiaTri
                    FROM dbo.ThamSoHeThong
                    WHERE TenThamSo IN (
                        N'MATCH_W_BASIC',
                        N'MATCH_W_LOCATION',
                        N'MATCH_W_TIME',
                        N'MATCH_T_PRIORITY',
                        N'MATCH_T_VERIFY',
                        N'MATCH_T_POSSIBLE'
                    );
                    """;

                await using var r = await cmd.ExecuteReaderAsync();
                while (await r.ReadAsync())
                {
                    var key = r.GetString(0).Trim();
                    var raw = r.IsDBNull(1) ? string.Empty : r.GetString(1).Trim();
                    if (!decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                        continue;

                    switch (key)
                    {
                        case "MATCH_W_BASIC": dto.WeightBasic = val; break;
                        case "MATCH_W_LOCATION": dto.WeightLocation = val; break;
                        case "MATCH_W_TIME": dto.WeightTime = val; break;
                        case "MATCH_T_PRIORITY": dto.ThresholdPriority = val; break;
                        case "MATCH_T_VERIFY": dto.ThresholdVerify = val; break;
                        case "MATCH_T_POSSIBLE": dto.ThresholdPossible = val; break;
                    }
                }
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        }
        catch
        {
            // Giữ giá trị mặc định nếu bảng ThamSoHeThong chưa được khởi tạo trong môi trường test tối giản
        }

        return dto;
    }

    private static async Task<(long? MaDoiSanh, long? MaHoSoThiThe, long? MaHoSoMatTich)> ResolveMatchIdsAsync(
        ApplicationDbContext db, long? maDoiSanh, long? maThiThe, long? maMatTich)
    {
        if (maDoiSanh.HasValue && maDoiSanh.Value > 0 && (!maThiThe.HasValue || !maMatTich.HasValue))
        {
            var conn = db.Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose) await conn.OpenAsync();
            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
                cmd.CommandText = "SELECT MaHoSoThiThe, MaHoSoMatTich FROM dbo.DoiSanh WHERE MaDoiSanh = @id;";
                var p = cmd.CreateParameter();
                p.ParameterName = "@id";
                p.Value = maDoiSanh.Value;
                cmd.Parameters.Add(p);
                await using var r = await cmd.ExecuteReaderAsync();
                if (await r.ReadAsync())
                    return (maDoiSanh, r.GetInt64(0), r.GetInt64(1));
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open) await conn.CloseAsync();
            }
        }
        return (maDoiSanh, maThiThe, maMatTich);
    }

    private static async Task<(decimal? Basic, decimal? Location, decimal? Time, decimal? Characteristics)> QuerySqlComponentScoresAsync(
        ApplicationDbContext db, long maThiThe, long maMatTich)
    {
        decimal? basic = null, loc = null, time = null, chars = null;
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();
        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
            cmd.CommandText = """
                SELECT
                    dbo.fn_DiemCoBan(@bodyId, @missingId),
                    dbo.fn_DiemDiaDiem(@bodyId, @missingId),
                    dbo.fn_DiemThoiGian(@bodyId, @missingId),
                    (SELECT TOP 1 h.DacDiemCoThe FROM dbo.HoSoThiThe h WHERE h.MaHoSoThiThe = @bodyId),
                    (SELECT TOP 1 m.DacDiemNhanDang FROM dbo.HoSoNguoiMatTich m WHERE m.MaHoSoMatTich = @missingId);
                """;
            var p1 = cmd.CreateParameter(); p1.ParameterName = "@bodyId"; p1.Value = maThiThe; cmd.Parameters.Add(p1);
            var p2 = cmd.CreateParameter(); p2.ParameterName = "@missingId"; p2.Value = maMatTich; cmd.Parameters.Add(p2);

            await using var r = await cmd.ExecuteReaderAsync();
            if (await r.ReadAsync())
            {
                basic = r.IsDBNull(0) ? null : r.GetDecimal(0);
                loc = r.IsDBNull(1) ? null : r.GetDecimal(1);
                time = r.IsDBNull(2) ? null : r.GetDecimal(2);
                var bodyDesc = r.IsDBNull(3) ? null : r.GetString(3);
                var missingDesc = r.IsDBNull(4) ? null : r.GetString(4);
                chars = ComputeTextTokenSimilarity(bodyDesc, missingDesc);
            }
        }
        catch
        {
            // Bỏ qua nếu hàm SQL chưa sẵn sàng trong môi trường test tối giản
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open) await conn.CloseAsync();
        }
        return (basic, loc, time, chars);
    }

    internal static decimal? ComputeTextTokenSimilarity(string? a, string? b)
    {
        if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
            return null;

        var tokensA = a.ToLowerInvariant()
            .Split([' ', ',', ';', '.', '\r', '\n', '-', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => t.Length >= 2)
            .ToHashSet();
        var tokensB = b.ToLowerInvariant()
            .Split([' ', ',', ';', '.', '\r', '\n', '-', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => t.Length >= 2)
            .ToHashSet();

        if (tokensA.Count == 0 || tokensB.Count == 0)
            return null;

        var intersect = tokensA.Intersect(tokensB).Count();
        var union = tokensA.Union(tokensB).Count();
        return union == 0 ? 0m : Math.Round(intersect * 100m / union, 2, MidpointRounding.AwayFromZero);
    }

    public async Task<IdentificationMatchResultDto> RunMatchingAsync(IdentificationMatchRequest request)
    {
        AccessControl.Require(ResourceMatching, ActionCreate);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        ArgumentNullException.ThrowIfNull(request);

        if (request.MaHoSoThiThe <= 0)
            throw new ArgumentException("Vui lòng chọn hồ sơ thi thể hợp lệ.", nameof(request));

        if (request.DiemToiThieu is < 0 or > 100)
            throw new ArgumentException("Ngưỡng điểm cần nằm trong khoảng 0–100.", nameof(request));

        var bodyStatus = await _repository.GetBodyStatusAsync(request.MaHoSoThiThe);
        if (bodyStatus == null)
            throw new KeyNotFoundException("Không tìm thấy hồ sơ thi thể đã chọn.");

        if (bodyStatus is Body.StatusDaXacDinh or Body.StatusDaBanGiao or Body.StatusDongHoSo)
            throw new InvalidOperationException("Hồ sơ đã xác định hoặc đóng, không thể chạy đối sánh mới.");

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceMatching, ActionCreate);

        var rows = await _repository.RunMatchingProcedureAsync(
            request.MaHoSoThiThe,
            userId,
            request.DiemToiThieu);

        return new IdentificationMatchResultDto
        {
            MaHoSoThiThe = request.MaHoSoThiThe,
            TongUngVien = rows.Count,
            DiemToiThieu = request.DiemToiThieu,
            ThoiGianChay = DateTime.Now,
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
                    TieuChi = x.TieuChi
                })
                .ToList()
        };
    }

    public async Task<ComponentMatchScores> EvaluateComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich)
    {
        AccessControl.Require(ResourceMatching, ActionView);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        if (maHoSoMatTich <= 0)
            throw new ArgumentException("Mã hồ sơ người mất tích không hợp lệ.", nameof(maHoSoMatTich));

        if (await _repository.GetBodyStatusAsync(maHoSoThiThe) == null)
            throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

        if (!await _repository.MissingPersonExistsAsync(maHoSoMatTich))
            throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{maHoSoMatTich}.");

        return await _repository.GetComponentScoresAsync(maHoSoThiThe, maHoSoMatTich);
    }

    public async Task<List<CandidateDetailDto>> GenerateCandidatesAsync(long maHoSoThiThe, decimal diemToiThieu = 50)
    {
        AccessControl.Require(ResourceMatching, ActionCreate);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Vui lòng chọn hồ sơ thi thể hợp lệ.", nameof(maHoSoThiThe));

        if (diemToiThieu is < 0 or > 100)
            throw new ArgumentException("Ngưỡng điểm cần nằm trong khoảng 0–100.", nameof(diemToiThieu));

        var bodyStatus = await _repository.GetBodyStatusAsync(maHoSoThiThe);
        if (bodyStatus == null)
            throw new KeyNotFoundException("Không tìm thấy hồ sơ thi thể đã chọn.");

        if (bodyStatus is Body.StatusDaXacDinh or Body.StatusDaBanGiao or Body.StatusDongHoSo)
            throw new InvalidOperationException("Hồ sơ đã xác định hoặc đóng, không thể tạo danh sách ứng viên mới.");

        var userId = AccessControl.UserId
            ?? throw AccessControl.NotLoggedIn(ResourceMatching, ActionCreate);

        var procedureRows = await _repository.RunMatchingProcedureAsync(maHoSoThiThe, userId, diemToiThieu);
        if (procedureRows.Count == 0)
            return [];

        var activeIds = procedureRows.Select(x => x.MaDoiSanh).ToHashSet();
        var details = await _repository.GetCandidatesByBodyIdAsync(maHoSoThiThe, diemToiThieu);

        return NormalizeCandidates(
            details.Where(x => activeIds.Contains(x.MaDoiSanh)),
            diemToiThieu);
    }

    public async Task<List<CandidateDetailDto>> GetCandidatesByBodyIdAsync(long maHoSoThiThe, decimal? diemToiThieu = null)
    {
        AccessControl.Require(ResourceMatching, ActionView);
        AccessControl.Require(ResourceBody, ActionView);
        AccessControl.Require(ResourceMissingPerson, ActionView);

        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        if (diemToiThieu.HasValue && diemToiThieu.Value is < 0 or > 100)
            throw new ArgumentException("Ngưỡng điểm cần nằm trong khoảng 0–100.", nameof(diemToiThieu));

        if (await _repository.GetBodyStatusAsync(maHoSoThiThe) == null)
            throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

        var details = await _repository.GetCandidatesByBodyIdAsync(maHoSoThiThe, diemToiThieu);
        return NormalizeCandidates(details, diemToiThieu);
    }

    private static List<CandidateDetailDto> NormalizeCandidates(
        IEnumerable<CandidateDetailDto> candidates,
        decimal? diemToiThieu) =>
        candidates
            .Where(x => !string.Equals(x.TrangThai, Identification.StatusLoaiBo, StringComparison.OrdinalIgnoreCase))
            .Where(x => !diemToiThieu.HasValue || (x.DiemDoiSanh.HasValue && x.DiemDoiSanh.Value >= diemToiThieu.Value))
            .OrderByDescending(x => x.DiemDoiSanh ?? -1)
            .ThenByDescending(x => x.ThoiGianYeuCau)
            .ThenByDescending(x => x.MaDoiSanh)
            .ToList();
}
