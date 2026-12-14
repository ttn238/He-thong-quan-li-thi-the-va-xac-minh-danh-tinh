namespace DeathManagement.API.DTOs.Report;

/// <summary>
/// Kết quả tệp xuất báo cáo (CSV UTF-8 BOM, Excel .xlsx, hoặc mẫu báo cáo in ấn / PDF).
/// </summary>
public class ExportFileResultDto
{
    public byte[] Content { get; set; } = [];
    public string ContentType { get; set; } = "text/csv; charset=utf-8";
    public string FileName { get; set; } = "bao-cao.csv";
    public string Dataset { get; set; } = ReportDatasets.ThongKe;
    public string Format { get; set; } = "csv";
    public int RowCount { get; set; }
}

/// <summary>
/// Các tập dữ liệu hỗ trợ kết xuất trong Task 11.4.
/// </summary>
public static class ReportDatasets
{
    public const string ThongKe = "ThongKe";
    public const string HoSoThiThe = "HoSoThiThe";
    public const string HoSoNguoiMatTich = "HoSoNguoiMatTich";
    public const string XacMinh = "XacMinh";
    public const string NhatKyHeThong = "NhatKyHeThong";

    public static string Normalize(string? dataset)
    {
        if (string.IsNullOrWhiteSpace(dataset)) return ThongKe;
        return dataset.Trim().ToLowerInvariant() switch
        {
            "thongke" or "thong-ke" or "dashboard" or "summary" => ThongKe,
            "hosothithe" or "ho-so-thi-the" or "bodies" => HoSoThiThe,
            "hosonguoimattich" or "ho-so-nguoi-mat-tich" or "missing" or "missing-persons" => HoSoNguoiMatTich,
            "xacminh" or "xac-minh" or "verifications" => XacMinh,
            "nhatkyhethong" or "nhat-ky-he-thong" or "audit" or "audit-logs" => NhatKyHeThong,
            _ => throw new ArgumentException(
                $"Loại dữ liệu '{dataset}' không hợp lệ. Hỗ trợ: ThongKe, HoSoThiThe, HoSoNguoiMatTich, XacMinh, NhatKyHeThong.",
                nameof(dataset))
        };
    }
}

/// <summary>
/// Một bảng dữ liệu con trong báo cáo tổng hợp / bảng xuất CSV-Excel.
/// </summary>
public sealed class ReportSectionData
{
    public string Heading { get; init; } = string.Empty;
    public IReadOnlyList<string> Headers { get; init; } = [];
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; init; } = [];
}
