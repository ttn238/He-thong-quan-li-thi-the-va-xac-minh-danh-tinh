using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using DeathManagement.API.DTOs.Ai;

namespace DeathManagement.API.Services;

/// <summary>
/// Tiện ích chuẩn hóa & tách dữ liệu kết quả AI (đồng bộ 100% quy tắc với frontend aiResultUtils.ts):
/// - Phân tích mã hồ sơ liên kết (Body#id / TinBao#id)
/// - Tách biển số xe (1 dòng & 2 dòng) khỏi văn bản OCR giấy tờ
/// - Bóc tách có cấu trúc các trường CCCD/CMND/GPLX (Số, Họ tên, Ngày sinh, Giới tính, Quê quán, Thường trú...)
/// </summary>
public static partial class AiResultTextHelper
{
    private static readonly Regex BodyCodeRegex = new(@"^Body#?(\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex IncidentCodeRegex = new(@"^(?:TinBao|Incident)#?(\d+)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex SinglePlateRegex = new(@"^\d{2}[-\s]?[A-Z]{1,2}\d?[-\s.]?\d{3,5}(?:\.\d{2})?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex PlatePrefixRegex = new(@"^\d{2}[-\s]?[A-Z]{1,2}\d?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex PlateNumberRegex = new(@"^\d{3}\.?\d{2}$|^\d{4,5}$", RegexOptions.Compiled);

    private static readonly Regex DocBoilerplateRegex = new(
        @"^(CONG HOA|XA HOI CHU NGHIA|DOC LAP|TU DO|SOCIALIST REPUBLIC|INDEPENDENCE|CAN\s*C[UO]OC|IDENTITY\s*CARD|CHUNG\s*MINH|GIAY\s*PHEP\s*LAI\s*XE|DRIVER'?S\s*LICENSE)",
        RegexOptions.Compiled);

    private static readonly (string Key, string Label, Regex Pattern)[] DocAnchors =
    {
        ("id", "Số CCCD/CMND", new Regex(@"(?:SO\s*(?:DINH\s*DANH|CCCD|CMND|GPLX|CAN\s*C[UO]OC|THE)|PERSONAL\s*IDENTIFICAT|ID\s*NO|\bSO\s*\/\s*NO)", RegexOptions.Compiled)),
        ("name", "Họ tên", new Regex(@"(?:\bHO[\s,]*(?:CHU\s*DEM[\s,]*)?(?:VA\s*)?TEN|FULL\s*NAME)", RegexOptions.Compiled)),
        ("dob", "Ngày sinh", new Regex(@"(?:NGAY[\s,]*(?:THANG[\s,]*NAM[\s,]*)?SINH|DATE\s*OF\s*BIRTH|\bDOB\b)", RegexOptions.Compiled)),
        ("gender", "Giới tính", new Regex(@"(?:(?:GIOI|GIDI)\s*TINH|\bSEX\b)", RegexOptions.Compiled)),
        ("nation", "Quốc tịch", new Regex(@"(?:QUOC\s*TICH|NATIONALITY)", RegexOptions.Compiled)),
        ("origin", "Quê quán", new Regex(@"(?:QUE\s*QUAN|NGUYEN\s*QUAN|PLACE\s*OF\s*ORIGIN)", RegexOptions.Compiled)),
        ("residence", "Thường trú", new Regex(@"(?:THUONG\s*TRU|NOI\s*CU\s*TRU|PLACE\s*OF\s*RESIDENCE)", RegexOptions.Compiled)),
        ("expiry", "Giá trị đến", new Regex(@"(?:GIA\s*TRI\s*DEN|DATE\s*OF\s*EXPIRY)", RegexOptions.Compiled)),
    };

    private static readonly Regex DateValRegex = new(@"\b\d{1,2}[\/.-]\d{1,2}[\/.-]\d{2,4}\b", RegexOptions.Compiled);
    private static readonly Regex GenderValRegex = new(@"^(?:NAM|NU|MALE|FEMALE|M|F)(?:\s*\/\s*(?:NAM|NU|MALE|FEMALE))?$", RegexOptions.Compiled);
    private static readonly Regex IdFallbackRegex = new(@"\b\d{12}\b|\b\d{9}\b", RegexOptions.Compiled);
    private static readonly Regex MultiSpaceRegex = new(@"\s+", RegexOptions.Compiled);

    public sealed record LinkedRecordInfo(long? BodyId, int? IncidentId)
    {
        public bool HasAttachment => (BodyId.HasValue && BodyId.Value > 0) || (IncidentId.HasValue && IncidentId.Value > 0);
        public string? RawCode => BodyId is > 0 ? $"Body#{BodyId.Value}" : IncidentId is > 0 ? $"TinBao#{IncidentId.Value}" : null;
    }

    public sealed record SplitOcrResult(List<string> Plates, List<AiOcrItem> OtherItems);

    public static LinkedRecordInfo ParseLinkedRecord(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return new LinkedRecordInfo(null, null);

        var cleaned = raw.Trim().TrimStart('#');
        var bodyMatch = BodyCodeRegex.Match(cleaned);
        if (bodyMatch.Success && long.TryParse(bodyMatch.Groups[1].Value, out var bodyId) && bodyId > 0)
            return new LinkedRecordInfo(bodyId, null);

        var incMatch = IncidentCodeRegex.Match(cleaned);
        if (incMatch.Success && int.TryParse(incMatch.Groups[1].Value, out var incId) && incId > 0)
            return new LinkedRecordInfo(null, incId);

        return new LinkedRecordInfo(null, null);
    }

    public static string FormatLinkedRecordLabel(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return "Chưa gắn hồ sơ (chỉ phân tích tham khảo)";

        var parsed = ParseLinkedRecord(raw);
        if (parsed.BodyId is > 0) return $"Hồ sơ thi thể #{parsed.BodyId.Value}";
        if (parsed.IncidentId is > 0) return $"Tin báo #{parsed.IncidentId.Value}";
        return raw.Trim().TrimStart('#');
    }

    public static SplitOcrResult SplitOcrPlatesAndDocs(IReadOnlyList<AiOcrItem>? items)
    {
        var plates = new List<string>();
        var otherItems = new List<AiOcrItem>();
        if (items == null || items.Count == 0)
            return new SplitOcrResult(plates, otherItems);

        var used = new HashSet<int>();
        for (int i = 0; i < items.Count; i++)
        {
            if (used.Contains(i)) continue;
            var curr = (items[i].Text ?? string.Empty).Trim();
            if (curr.Length == 0)
            {
                used.Add(i);
                continue;
            }

            if (string.Equals(items[i].Kind, "license_plate", StringComparison.OrdinalIgnoreCase)
                || SinglePlateRegex.IsMatch(curr))
            {
                plates.Add(curr);
                used.Add(i);
                continue;
            }

            // Biển số xe máy Việt Nam 2 dòng: dòng trên "50-CA" / "29-B1", dòng dưới "5874" / "123.45"
            if (PlatePrefixRegex.IsMatch(curr) && i + 1 < items.Count && !used.Contains(i + 1))
            {
                var next = (items[i + 1].Text ?? string.Empty).Trim();
                if (PlateNumberRegex.IsMatch(next))
                {
                    plates.Add($"{curr} {next}");
                    used.Add(i);
                    used.Add(i + 1);
                }
            }
        }

        for (int i = 0; i < items.Count; i++)
        {
            if (!used.Contains(i) && !string.IsNullOrWhiteSpace(items[i].Text))
                otherItems.Add(items[i]);
        }

        return new SplitOcrResult(plates, otherItems);
    }

    public static string FormatDocumentOcrSummary(IReadOnlyList<AiOcrItem>? input)
    {
        if (input == null || input.Count == 0) return string.Empty;

        var items = input
            .Where(x => !string.IsNullOrWhiteSpace(x.Text))
            .Select(x => (Text: x.Text.Trim(), Bbox: x.Bbox))
            .ToList();
        if (items.Count == 0) return string.Empty;

        var folded = items.Select(x => FoldVn(x.Text)).ToList();
        int markerCount = folded.Count(f => DocBoilerplateRegex.IsMatch(f) || DocAnchors.Any(a => a.Pattern.IsMatch(f)));

        if (markerCount < 2)
            return string.Join(" | ", items.Select(x => x.Text));

        var extracted = new Dictionary<string, (string Label, string Value)>();
        var used = new HashSet<int>();

        bool IsAnchorOrBoilerplate(int idx) =>
            DocBoilerplateRegex.IsMatch(folded[idx]) || DocAnchors.Any(a => a.Pattern.IsMatch(folded[idx]));

        for (int i = 0; i < items.Count; i++)
        {
            if (DocBoilerplateRegex.IsMatch(folded[i]))
                used.Add(i);
        }

        for (int i = 0; i < items.Count; i++)
        {
            var anchor = DocAnchors.FirstOrDefault(a => a.Pattern.IsMatch(folded[i]));
            if (anchor.Key == null) continue;
            used.Add(i);

            int colonIdx = items[i].Text.LastIndexOf(':');
            var sameLineVal = colonIdx >= 0 ? items[i].Text[(colonIdx + 1)..].Trim() : string.Empty;
            if (!string.IsNullOrEmpty(sameLineVal) && !DocAnchors.Any(a => a.Pattern.IsMatch(FoldVn(sameLineVal))))
            {
                extracted[anchor.Key] = (anchor.Label, sameLineVal);
                continue;
            }

            var anchorBox = items[i].Bbox;
            int bestIdx = -1;
            double bestScore = double.PositiveInfinity;

            for (int j = 0; j < items.Count; j++)
            {
                if (used.Contains(j) || IsAnchorOrBoilerplate(j)) continue;
                if (!MatchesFieldValueType(anchor.Key, folded[j])) continue;

                var candBox = items[j].Bbox;
                if (anchorBox is { Length: 4 } && candBox is { Length: 4 })
                {
                    // Bbox trong C# DTO là [x, y, width, height]
                    int axMin = anchorBox[0], ayMin = anchorBox[1], aw = Math.Max(1, anchorBox[2]), ah = Math.Max(10, anchorBox[3]);
                    int axMax = axMin + aw;
                    double acy = ayMin + ah / 2.0;

                    int cxMin = candBox[0], cyMin = candBox[1], ch = Math.Max(1, candBox[3]);
                    double ccy = cyMin + ch / 2.0;

                    double dy = ccy - acy;
                    double dx = Math.Abs(cxMin - axMin);

                    bool isBelow = dy >= 0 && dy <= ah * 3.5 && dx <= Math.Max(120, aw * 1.2);
                    bool isRight = Math.Abs(dy) <= ah * 0.75 && cxMin >= axMax - 12;
                    if (!isBelow && !isRight) continue;

                    double dist = isBelow ? dy + dx * 0.8 : (cxMin - axMax) + Math.Abs(dy);
                    if (dist < bestScore)
                    {
                        bestScore = dist;
                        bestIdx = j;
                    }
                }
                else if (bestIdx == -1)
                {
                    bestIdx = j;
                }
            }

            if (bestIdx >= 0)
            {
                extracted[anchor.Key] = (anchor.Label, items[bestIdx].Text);
                used.Add(bestIdx);
            }
        }

        if (!extracted.ContainsKey("id"))
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (used.Contains(i)) continue;
                var m = IdFallbackRegex.Match(items[i].Text);
                if (m.Success)
                {
                    extracted["id"] = ("Số CCCD/CMND", m.Value);
                    if (items[i].Text == m.Value) used.Add(i);
                    break;
                }
            }
        }

        var summaryParts = new List<string>();
        foreach (var anchor in DocAnchors)
        {
            if (extracted.TryGetValue(anchor.Key, out var item))
                summaryParts.Add($"{item.Label}: {item.Value}");
        }

        var leftover = items.Where((_, idx) => !used.Contains(idx)).Select(x => x.Text).ToList();
        if (leftover.Count > 0)
            summaryParts.Add($"Khác: {string.Join(" | ", leftover)}");

        return summaryParts.Count > 0
            ? string.Join(" | ", summaryParts)
            : string.Join(" | ", items.Select(x => x.Text));
    }

    public static List<(string Id, string Label)> BuildReviewGroups(AiResultDto? data)
    {
        var groups = new List<(string Id, string Label)>();
        if (data == null) return groups;

        if (data.Ocr.Count > 0)
            groups.Add(("group-ocr", $"Thông tin chữ / giấy tờ (OCR) khớp thực tế ({data.Ocr.Count} dòng)"));
        if (data.Objects.Count > 0)
            groups.Add(("group-objects", $"Đối tượng / phương tiện nhận diện đúng ({data.Objects.Count} mục)"));
        if (data.Locations.Count > 0)
            groups.Add(("group-locations", $"Địa điểm gợi ý phù hợp thực tế ({data.Locations.Count} gợi ý)"));

        return groups;
    }

    private static bool MatchesFieldValueType(string key, string valFolded) => key switch
    {
        "dob" or "expiry" => DateValRegex.IsMatch(valFolded),
        "gender" => GenderValRegex.IsMatch(valFolded),
        "id" => Regex.IsMatch(valFolded, @"\d{2,}") && !DateValRegex.IsMatch(valFolded),
        "name" or "nation" => !DateValRegex.IsMatch(valFolded) && !GenderValRegex.IsMatch(valFolded),
        _ => !DateValRegex.IsMatch(valFolded)
    };

    private static string FoldVn(string s)
    {
        var replaced = s.Replace('Đ', 'D').Replace('đ', 'd').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(replaced.Length);
        foreach (var ch in replaced)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return MultiSpaceRegex.Replace(sb.ToString().ToUpperInvariant(), " ").Trim();
    }
}
