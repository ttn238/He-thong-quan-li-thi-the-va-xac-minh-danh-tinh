using System.Data;
using System.Globalization;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ tính điểm tương đồng tổng hợp (Task 9.2 — QLTT-86).
/// Đồng bộ 100% logic với dbo.fn_TongDiem và dbo.fn_MucDo trong SQL Server:
/// - Trọng số động: MATCH_W_BASIC (50), MATCH_W_LOCATION (30), MATCH_W_TIME (20).
/// - Tự động bỏ qua tiêu chí NULL và chuẩn hóa lại mẫu số.
/// - Phân loại ngưỡng: MATCH_T_PRIORITY (90), MATCH_T_VERIFY (75), MATCH_T_POSSIBLE (50).
/// </summary>
public class IdentificationService : IIdentificationService
{
    private readonly ApplicationDbContext? _injectedDb;
    private readonly Func<Task<MatchingParametersDto>>? _customParamLoader;

    public IdentificationService(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    public IdentificationService(Func<Task<MatchingParametersDto>> customParamLoader)
    {
        _customParamLoader = customParamLoader;
    }

    public async Task<MatchingParametersDto> GetMatchingParametersAsync()
    {
        if (_customParamLoader != null)
            return await _customParamLoader();

        if (_injectedDb != null)
            return await LoadParametersFromDbAsync(_injectedDb);

        await using var db = Program.NewDb();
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
            db = Program.NewDb();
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
}
