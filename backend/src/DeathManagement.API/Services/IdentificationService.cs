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
}
