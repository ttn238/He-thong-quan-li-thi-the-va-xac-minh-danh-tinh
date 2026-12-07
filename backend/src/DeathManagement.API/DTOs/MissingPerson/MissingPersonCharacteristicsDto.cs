using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace DeathManagement.API.DTOs.MissingPerson;

/// <summary>
/// Bộ trường đặc điểm nhận dạng chuẩn hóa cho hồ sơ người mất tích (Task 8.6).
/// Giúp dữ liệu đầu vào đồng bộ giữa WinForms, React và chuỗi tìm kiếm/đối sánh trong CSDL.
/// </summary>
public class MissingPersonCharacteristicsDto
{
    [Range(0.01, 300, ErrorMessage = "Chiều cao ước tính phải lớn hơn 0 và không vượt quá 300 cm.")]
    public decimal? ChieuCao { get; set; }

    [MaxLength(100, ErrorMessage = "Màu da không được vượt quá 100 ký tự.")]
    public string? MauDa { get; set; }

    [MaxLength(100, ErrorMessage = "Màu tóc không được vượt quá 100 ký tự.")]
    public string? MauToc { get; set; }

    /// <summary>Các dấu vết đặc biệt chọn nhanh dạng tags/checkbox (Vết sẹo, Nốt ruồi, Vết xăm, Dị tật, Răng giả...).</summary>
    public List<string> DauVetDacBiet { get; set; } = new();

    [MaxLength(500, ErrorMessage = "Mô tả chi tiết dấu vết không được vượt quá 500 ký tự.")]
    public string? MoTaDauVet { get; set; }

    [MaxLength(500, ErrorMessage = "Trang phục / vật dụng không được vượt quá 500 ký tự.")]
    public string? TrangPhucVatDung { get; set; }

    [MaxLength(1000, ErrorMessage = "Ghi chú thêm không được vượt quá 1000 ký tự.")]
    public string? GhiChuThem { get; set; }
}

/// <summary>
/// Payload cập nhật riêng đặc điểm nhận dạng của hồ sơ người mất tích (Task 8.6).
/// </summary>
public class UpdateMissingPersonCharacteristicsRequest
{
    [Range(0.01, 300, ErrorMessage = "Chiều cao ước tính phải lớn hơn 0 và không vượt quá 300 cm.")]
    public decimal? ChieuCao { get; set; }

    public string? DacDiemNhanDang { get; set; }

    public MissingPersonCharacteristicsDto? DacDiemChiTiet { get; set; }
}

/// <summary>
/// Danh mục giá trị chuẩn hóa dùng cho dropdown &amp; tags/checkbox chọn nhanh trên UI.
/// </summary>
public class MissingPersonCharacteristicsCatalogDto
{
    public IReadOnlyList<string> MauDaOptions { get; init; } = MissingPersonCharacteristicsHelper.MauDaOptions;
    public IReadOnlyList<string> MauTocOptions { get; init; } = MissingPersonCharacteristicsHelper.MauTocOptions;
    public IReadOnlyList<string> DauVetDacBietOptions { get; init; } = MissingPersonCharacteristicsHelper.DauVetDacBietOptions;
}

/// <summary>
/// Chuẩn hóa, tạo chuỗi tổng hợp và phân tích ngược đặc điểm nhận dạng người mất tích (Task 8.6).
/// </summary>
public static class MissingPersonCharacteristicsHelper
{
    public static readonly IReadOnlyList<string> MauDaOptions =
    [
        "Sáng",
        "Trung bình / Vàng",
        "Ngăm đen",
        "Tái nhợt",
        "Khác"
    ];

    public static readonly IReadOnlyList<string> MauTocOptions =
    [
        "Đen",
        "Đen bạc / Hoa râm",
        "Bạc trắng",
        "Nâu",
        "Vàng / Nhuộm",
        "Hói / Ít tóc",
        "Khác"
    ];

    public static readonly IReadOnlyList<string> DauVetDacBietOptions =
    [
        "Vết sẹo",
        "Nốt ruồi",
        "Vết xăm",
        "Vết bớt",
        "Dị tật",
        "Răng giả",
        "Khác"
    ];

    private const string PrefixChieuCao = "Chiều cao:";
    private const string PrefixMauDa = "Màu da:";
    private const string PrefixMauToc = "Màu tóc:";
    private const string PrefixDauVet = "Dấu vết đặc biệt:";
    private const string PrefixMoTaDauVet = "Mô tả dấu vết:";
    private const string PrefixTrangPhuc = "Trang phục/Vật dụng:";
    private const string PrefixGhiChu = "Ghi chú:";

    public static (decimal? ChieuCao, string? NormalizedText) Resolve(
        decimal? requestHeight,
        string? rawText,
        MissingPersonCharacteristicsDto? structured)
    {
        var effectiveHeight = structured?.ChieuCao ?? requestHeight;
        if (effectiveHeight.HasValue && (effectiveHeight.Value <= 0 || effectiveHeight.Value > 300))
        {
            throw new ArgumentException("Chiều cao ước tính phải lớn hơn 0 và không vượt quá 300 cm.");
        }

        if (structured == null)
        {
            var cleanRaw = string.IsNullOrWhiteSpace(rawText) ? null : rawText.Trim();
            return (effectiveHeight, cleanRaw);
        }

        var normalized = Normalize(structured, effectiveHeight);
        var formatted = FormatText(normalized);

        if (string.IsNullOrWhiteSpace(formatted) && !string.IsNullOrWhiteSpace(rawText))
        {
            formatted = rawText.Trim();
        }

        return (effectiveHeight, formatted);
    }

    public static MissingPersonCharacteristicsDto Normalize(MissingPersonCharacteristicsDto input, decimal? overrideHeight = null)
    {
        var marks = (input.DauVetDacBiet ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => NormalizeMarkTag(x.Trim()))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new MissingPersonCharacteristicsDto
        {
            ChieuCao = overrideHeight ?? input.ChieuCao,
            MauDa = CleanOptional(input.MauDa),
            MauToc = CleanOptional(input.MauToc),
            DauVetDacBiet = marks,
            MoTaDauVet = CleanOptional(input.MoTaDauVet),
            TrangPhucVatDung = CleanOptional(input.TrangPhucVatDung),
            GhiChuThem = CleanOptional(input.GhiChuThem)
        };
    }

    public static string? FormatText(MissingPersonCharacteristicsDto dto)
    {
        var parts = new List<string>();

        if (dto.ChieuCao.HasValue)
            parts.Add($"{PrefixChieuCao} {dto.ChieuCao.Value.ToString("0.##", CultureInfo.InvariantCulture)} cm");
        if (!string.IsNullOrWhiteSpace(dto.MauDa))
            parts.Add($"{PrefixMauDa} {dto.MauDa.Trim()}");
        if (!string.IsNullOrWhiteSpace(dto.MauToc))
            parts.Add($"{PrefixMauToc} {dto.MauToc.Trim()}");
        if (dto.DauVetDacBiet is { Count: > 0 })
            parts.Add($"{PrefixDauVet} {string.Join(", ", dto.DauVetDacBiet)}");
        if (!string.IsNullOrWhiteSpace(dto.MoTaDauVet))
            parts.Add($"{PrefixMoTaDauVet} {dto.MoTaDauVet.Trim()}");
        if (!string.IsNullOrWhiteSpace(dto.TrangPhucVatDung))
            parts.Add($"{PrefixTrangPhuc} {dto.TrangPhucVatDung.Trim()}");
        if (!string.IsNullOrWhiteSpace(dto.GhiChuThem))
            parts.Add($"{PrefixGhiChu} {dto.GhiChuThem.Trim()}");

        return parts.Count == 0 ? null : string.Join(" | ", parts);
    }

    public static MissingPersonCharacteristicsDto Parse(decimal? chieuCao, string? dacDiemNhanDang)
    {
        var dto = new MissingPersonCharacteristicsDto { ChieuCao = chieuCao };
        if (string.IsNullOrWhiteSpace(dacDiemNhanDang))
            return dto;

        var segments = dacDiemNhanDang.Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var unmatched = new List<string>();

        foreach (var seg in segments)
        {
            if (TryMatchPrefix(seg, PrefixChieuCao, out var heightStr))
            {
                if (!dto.ChieuCao.HasValue)
                {
                    var numeric = heightStr.Replace("cm", "", StringComparison.OrdinalIgnoreCase).Trim();
                    if (decimal.TryParse(numeric, NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed)
                        && parsed > 0 && parsed <= 300)
                    {
                        dto.ChieuCao = parsed;
                    }
                }
            }
            else if (TryMatchPrefix(seg, PrefixMauDa, out var mauDa))
            {
                dto.MauDa = CleanOptional(mauDa);
            }
            else if (TryMatchPrefix(seg, PrefixMauToc, out var mauToc))
            {
                dto.MauToc = CleanOptional(mauToc);
            }
            else if (TryMatchPrefix(seg, PrefixDauVet, out var dauVet))
            {
                dto.DauVetDacBiet = dauVet
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .Select(NormalizeMarkTag)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            else if (TryMatchPrefix(seg, PrefixMoTaDauVet, out var moTa))
            {
                dto.MoTaDauVet = CleanOptional(moTa);
            }
            else if (TryMatchPrefix(seg, PrefixTrangPhuc, out var trangPhuc))
            {
                dto.TrangPhucVatDung = CleanOptional(trangPhuc);
            }
            else if (TryMatchPrefix(seg, PrefixGhiChu, out var ghiChu))
            {
                dto.GhiChuThem = CleanOptional(ghiChu);
            }
            else
            {
                unmatched.Add(seg);
            }
        }

        if (unmatched.Count > 0)
        {
            var extra = string.Join(" | ", unmatched);
            dto.GhiChuThem = string.IsNullOrWhiteSpace(dto.GhiChuThem) ? extra : $"{dto.GhiChuThem}; {extra}";
        }

        return dto;
    }

    private static string NormalizeMarkTag(string raw)
    {
        foreach (var canonical in DauVetDacBietOptions)
        {
            if (string.Equals(canonical, raw, StringComparison.OrdinalIgnoreCase))
                return canonical;
        }
        return raw;
    }

    private static bool TryMatchPrefix(string segment, string prefix, out string value)
    {
        if (segment.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            value = segment[prefix.Length..].Trim();
            return true;
        }
        value = string.Empty;
        return false;
    }

    private static string? CleanOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
