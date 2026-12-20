using System.Data;
using System.Data.Common;
using System.Globalization;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ truy vấn số liệu thống kê thực tế cho Dashboard biểu đồ (Task 10.14)
/// và kết xuất báo cáo Excel/CSV/In-PDF (Task 11.4).
/// </summary>
public class ReportService : IReportService
{
    private readonly ApplicationDbContext? _injectedDb;
    private readonly Func<int, Task<DashboardChartsDto>>? _customLoader;
    private readonly Func<Task<OfficerDashboardSummaryDto>>? _customOfficerLoader;
    private readonly Func<string, int?, DateTime?, DateTime?, Task<IReadOnlyList<ReportSectionData>>>? _customExportLoader;
    private readonly Func<ThematicStatisticsFilterRequest, Task<ThematicStatisticsDto>>? _customStatsLoader;

    public ReportService(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    internal ReportService(Func<int, Task<DashboardChartsDto>> customLoader)
    {
        _customLoader = customLoader;
    }

    internal ReportService(Func<Task<OfficerDashboardSummaryDto>> customOfficerLoader)
    {
        _customOfficerLoader = customOfficerLoader;
    }

    public ReportService(Func<string, int?, DateTime?, DateTime?, Task<IReadOnlyList<ReportSectionData>>> customExportLoader)
    {
        _customExportLoader = customExportLoader;
    }

    public ReportService(Func<ThematicStatisticsFilterRequest, Task<ThematicStatisticsDto>> customStatsLoader)
    {
        _customStatsLoader = customStatsLoader;
    }

    public async Task<OfficerDashboardSummaryDto> GetOfficerDashboardAsync()
    {
        if (!AccessControl.IsAuthenticated)
            throw AccessControl.NotLoggedIn(ResourceReport, ActionView);

        if (string.Equals(AccessControl.RoleCode, RoleCitizen, StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenException(
                "Chức năng bàn làm việc điều hành chỉ dành cho Cán bộ và Quản trị viên.",
                ResourceReport,
                ActionView);

        if (_customOfficerLoader != null)
            return await _customOfficerLoader();

        if (_injectedDb != null)
            return await QueryOfficerDashboardAsync(_injectedDb);

        await using var db = AppRuntime.NewDb();
        return await QueryOfficerDashboardAsync(db);
    }

    public async Task<DashboardChartsDto> GetDashboardChartsAsync(int? year = null)
    {
        AccessControl.RequireAny(
            (ResourceReport, ActionView),
            (ResourceVerification, ActionApprove));

        var targetYear = year ?? DateTime.Now.Year;
        if (targetYear < 2000 || targetYear > 2100)
            throw new ArgumentException("Năm thống kê phải nằm trong khoảng 2000–2100.", nameof(year));

        if (_customLoader != null)
            return await _customLoader(targetYear);

        if (_injectedDb != null)
            return await QueryDatabaseAsync(_injectedDb, targetYear);

        await using var db = AppRuntime.NewDb();
        return await QueryDatabaseAsync(db, targetYear);
    }

    public async Task<ThematicStatisticsDto> GetThematicStatisticsAsync(ThematicStatisticsFilterRequest? filter = null)
    {
        AccessControl.RequireAny(
            (ResourceReport, ActionView),
            (ResourceVerification, ActionApprove));

        filter ??= new ThematicStatisticsFilterRequest();
        if (filter.TuNgay.HasValue && filter.DenNgay.HasValue && filter.TuNgay.Value.Date > filter.DenNgay.Value.Date)
            throw new ArgumentException("Từ ngày không được lớn hơn Đến ngày.", nameof(filter));

        if (_customStatsLoader != null)
            return await _customStatsLoader(filter);

        if (_injectedDb != null)
            return await QueryThematicStatisticsAsync(_injectedDb, filter);

        await using var db = AppRuntime.NewDb();
        return await QueryThematicStatisticsAsync(db, filter);
    }

    private static async Task<DashboardChartsDto> QueryDatabaseAsync(ApplicationDbContext db, int year)
    {
        var monthly = Enumerable.Range(1, 12)
            .Select(m => new MonthlyTrendPointDto { Thang = m })
            .ToList();

        var statusCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var zoneBars = new List<ZoneOccupancyBarDto>();

        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();

        try
        {
            var tx = db.Database.CurrentTransaction?.GetDbTransaction();

            // 1A. Số lượng tin báo theo tháng trong năm
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT MONTH(ThoiGianXayRa) AS Thang, COUNT(*) AS SoLuong
                FROM dbo.TinBao
                WHERE YEAR(ThoiGianXayRa) = @Year
                GROUP BY MONTH(ThoiGianXayRa);
                """, year))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var m = r.GetInt32(0);
                    if (m is >= 1 and <= 12) monthly[m - 1].SoTinBao = r.GetInt32(1);
                }
            }

            // 1B. Số lượng thi thể tiếp nhận theo tháng trong năm
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT MONTH(ThoiGianPhatHien) AS Thang, COUNT(*) AS SoLuong
                FROM dbo.HoSoThiThe
                WHERE YEAR(ThoiGianPhatHien) = @Year
                GROUP BY MONTH(ThoiGianPhatHien);
                """, year))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var m = r.GetInt32(0);
                    if (m is >= 1 and <= 12) monthly[m - 1].SoThiTheTiepNhan = r.GetInt32(1);
                }
            }

            // 1C. Số ca xác minh thành công (DaDuyet) theo tháng trong năm
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT MONTH(ThoiGian) AS Thang, COUNT(*) AS SoLuong
                FROM dbo.XacMinh
                WHERE YEAR(ThoiGian) = @Year AND TrangThai = N'DaDuyet'
                GROUP BY MONTH(ThoiGian);
                """, year))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var m = r.GetInt32(0);
                    if (m is >= 1 and <= 12) monthly[m - 1].SoXacMinhThanhCong = r.GetInt32(1);
                }
            }

            // 2. Phân bổ trạng thái hồ sơ thi thể theo năm thống kê
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TrangThai, COUNT(*) AS SoLuong
                FROM dbo.HoSoThiThe
                WHERE YEAR(ThoiGianPhatHien) = @Year
                GROUP BY TrangThai;
                """, year))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var status = r.IsDBNull(0) ? "Khac" : r.GetString(0);
                    statusCounts[status] = r.GetInt32(1);
                }
            }

            // 3. Tỷ lệ lấp đầy công suất kho lưu trữ theo từng Khu vực trong năm thống kê
            await using (var cmd = CreateCmd(conn, tx, """
                WITH LatestInYear AS (
                    SELECT
                        ls.MaHoSoThiThe,
                        ls.MaViTri,
                        ROW_NUMBER() OVER (
                            PARTITION BY ls.MaHoSoThiThe
                            ORDER BY ls.ThoiGian DESC, ls.MaLichSu DESC
                        ) AS rn
                    FROM dbo.LichSuLuuTru ls
                    INNER JOIN dbo.HoSoThiThe tt ON tt.MaHoSoThiThe = ls.MaHoSoThiThe
                    WHERE YEAR(ls.ThoiGian) = @Year
                      AND tt.TrangThai NOT IN (N'DaBanGiao', N'DongHoSo')
                )
                SELECT
                    v.Khu,
                    SUM(v.SucChua) AS TongSucChua,
                    ISNULL(SUM(occ.SoLuong), 0) AS DangChua,
                    CASE
                        WHEN SUM(v.SucChua) - ISNULL(SUM(occ.SoLuong), 0) < 0 THEN 0
                        ELSE SUM(v.SucChua) - ISNULL(SUM(occ.SoLuong), 0)
                    END AS ConTrong
                FROM dbo.ViTriLuuTru v
                LEFT JOIN (
                    SELECT MaViTri, COUNT(*) AS SoLuong
                    FROM LatestInYear
                    WHERE rn = 1
                    GROUP BY MaViTri
                ) occ ON occ.MaViTri = v.MaViTri
                GROUP BY v.Khu
                ORDER BY v.Khu;
                """, year))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var khu = r.IsDBNull(0) ? "Khác" : r.GetString(0);
                    var sucChua = r.IsDBNull(1) ? 0 : r.GetInt32(1);
                    var dangChua = r.IsDBNull(2) ? 0 : r.GetInt32(2);
                    var conTrong = r.IsDBNull(3) ? 0 : r.GetInt32(3);
                    var tyLe = sucChua > 0 ? Math.Round((decimal)dangChua * 100m / sucChua, 1) : 0m;

                    zoneBars.Add(new ZoneOccupancyBarDto
                    {
                        Khu = khu,
                        TongSucChua = sucChua,
                        DangChua = dangChua,
                        ConTrong = conTrong,
                        TyLeLapDay = tyLe
                    });
                }
            }
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open)
                await conn.CloseAsync();
        }

        return new DashboardChartsDto
        {
            Nam = year,
            ThongKeTheoThang = monthly,
            PhanBoTrangThaiThiThe = BuildStatusSlices(statusCounts),
            CongSuatTheoKhu = zoneBars
        };
    }

    public static List<BodyStatusSliceDto> BuildStatusSlices(IReadOnlyDictionary<string, int> rawCounts)
    {
        var total = rawCounts.Values.Sum();
        var definitions = new (string Code, string Label, string Color)[]
        {
            ("DangXacMinh",   "Đang xác minh",    "#f59e0b"),
            ("DaXacDinh",     "Đã xác định",      "#10b981"),
            ("DaBanGiao",     "Đã bàn giao",      "#6366f1"),
            ("DangLuuGiu",    "Đang lưu giữ",     "#2563eb"),
            ("MoiTiepNhan",   "Mới tiếp nhận",    "#0ea5e9"),
            ("TiepTucLuuGiu", "Tiếp tục lưu giữ", "#8b5cf6"),
            ("DongHoSo",      "Đã đóng hồ sơ",    "#64748b"),
        };

        var slices = new List<BodyStatusSliceDto>();
        var handled = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var (code, label, color) in definitions)
        {
            rawCounts.TryGetValue(code, out var count);
            handled.Add(code);
            // Luôn giữ 4 trạng thái chính của biểu đồ tròn (ngay cả khi = 0), các trạng thái phụ chỉ hiện khi > 0
            var isCore = code is "DangXacMinh" or "DaXacDinh" or "DaBanGiao" or "DangLuuGiu";
            if (!isCore && count == 0) continue;

            slices.Add(new BodyStatusSliceDto
            {
                TrangThai = code,
                NhanTrangThai = label,
                SoLuong = count,
                TyLePhanTram = total > 0 ? Math.Round((decimal)count * 100m / total, 1) : 0m,
                MauHex = color
            });
        }

        foreach (var kv in rawCounts)
        {
            if (handled.Contains(kv.Key) || kv.Value <= 0) continue;
            slices.Add(new BodyStatusSliceDto
            {
                TrangThai = kv.Key,
                NhanTrangThai = kv.Key,
                SoLuong = kv.Value,
                TyLePhanTram = total > 0 ? Math.Round((decimal)kv.Value * 100m / total, 1) : 0m,
                MauHex = "#94a3b8"
            });
        }

        return slices;
    }

    private static DbCommand CreateCmd(DbConnection conn, DbTransaction? tx, string sql, int? year = null)
    {
        var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        if (year.HasValue)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = "@Year";
            p.Value = year.Value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    private static DbCommand CreateCmd(
        DbConnection conn,
        DbTransaction? tx,
        string sql,
        params (string Name, object? Value)[] parameters)
    {
        var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var (name, val) in parameters)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = val ?? DBNull.Value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    private static async Task<OfficerDashboardSummaryDto> QueryOfficerDashboardAsync(ApplicationDbContext db)
    {
        var result = new OfficerDashboardSummaryDto { ThoiGianCapNhat = DateTime.Now };
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();

        try
        {
            var tx = db.Database.CurrentTransaction?.GetDbTransaction();

            // 1. Đọc 7 chỉ số trực tiếp từ view dbo.v_BangDieuKhien
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TOP (1)
                    ISNULL(TinBaoChoTiepNhan, 0),
                    ISNULL(ThiTheDangXuLy, 0),
                    ISNULL(MatTichDangTim, 0),
                    ISNULL(ThiTheDaXacDinh, 0),
                    ISNULL(TongThiThe, 0),
                    ISNULL(ViTriTrong, 0),
                    ISNULL(XacMinhChoDuyet, 0)
                FROM dbo.v_BangDieuKhien;
                """))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                if (await r.ReadAsync())
                {
                    result.TinBaoChoTiepNhan = r.GetInt32(0);
                    result.ThiTheDangXuLy = r.GetInt32(1);
                    result.MatTichDangTim = r.GetInt32(2);
                    result.ThiTheDaXacDinh = r.GetInt32(3);
                    result.TongThiThe = r.GetInt32(4);
                    result.ViTriTrong = r.GetInt32(5);
                    result.XacMinhChoDuyet = r.GetInt32(6);
                }
            }

            // 2. Danh sách việc cần xử lý ngay: Phiên xác minh chờ duyệt
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TOP (5)
                    xm.MaXacMinh,
                    ds.MaHoSoThiThe,
                    mt.HoTen,
                    xm.PhuongPhap,
                    xm.ThoiGian
                FROM dbo.XacMinh xm
                JOIN dbo.DoiSanh ds ON ds.MaDoiSanh = xm.MaDoiSanh
                JOIN dbo.HoSoNguoiMatTich mt ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
                WHERE xm.TrangThai = N'ChoDuyet'
                ORDER BY xm.ThoiGian DESC;
                """))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var maXm = r.GetInt64(0);
                    var maThiThe = r.GetInt64(1);
                    var hoTen = r.IsDBNull(2) ? "Chưa rõ" : r.GetString(2);
                    var pp = r.IsDBNull(3) ? "Chưa rõ" : r.GetString(3);
                    result.CongViecCanXuLy.Add(new DashboardPendingTaskDto
                    {
                        Loai = "XAC_MINH",
                        TieuDe = $"Phê duyệt xác minh #{maXm}",
                        MoTa = $"Thi thể #{maThiThe} ↔ {hoTen} ({pp})",
                        TrangThai = "Chờ phê duyệt",
                        MucDoUuTien = "KhanCap",
                        ThoiGian = r.GetDateTime(4),
                        TargetRoute = "/verifications/history?trangThai=ChoDuyet"
                    });
                }
            }

            // 3. Tin báo mới chờ tiếp nhận
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TOP (5)
                    MaTinBao,
                    ISNULL(MaTin, CONCAT('TB', MaTinBao)),
                    TieuDe,
                    MucDoUuTien,
                    ThoiGianXayRa
                FROM dbo.TinBao
                WHERE TrangThai = N'MoiTiepNhan'
                ORDER BY ThoiGianXayRa DESC;
                """))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var maTin = r.GetString(1);
                    var tieuDe = r.IsDBNull(2) ? "Tin báo mới" : r.GetString(2);
                    result.CongViecCanXuLy.Add(new DashboardPendingTaskDto
                    {
                        Loai = "TIN_BAO",
                        TieuDe = $"Tiếp nhận tin báo {maTin}",
                        MoTa = tieuDe,
                        TrangThai = "Mới tiếp nhận",
                        MucDoUuTien = r.IsDBNull(3) ? "BinhThuong" : r.GetString(3),
                        ThoiGian = r.GetDateTime(4),
                        TargetRoute = "/incidents?trangThai=MoiTiepNhan"
                    });
                }
            }

            // 4. Hồ sơ thi thể cần xử lý
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TOP (5)
                    MaHoSoThiThe,
                    DiaDiem,
                    TrangThai,
                    ThoiGianPhatHien
                FROM dbo.HoSoThiThe
                WHERE TrangThai NOT IN (N'DaBanGiao', N'DongHoSo')
                ORDER BY ThoiGianPhatHien DESC;
                """))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var id = r.GetInt64(0);
                    var diaDiem = r.IsDBNull(1) ? "Chưa cập nhật địa điểm" : r.GetString(1);
                    var tt = r.GetString(2);
                    result.CongViecCanXuLy.Add(new DashboardPendingTaskDto
                    {
                        Loai = "THI_THE",
                        TieuDe = $"Xử lý hồ sơ thi thể #{id}",
                        MoTa = diaDiem,
                        TrangThai = tt,
                        MucDoUuTien = tt == "MoiTiepNhan" ? "Cao" : "BinhThuong",
                        ThoiGian = r.GetDateTime(3),
                        TargetRoute = $"/bodies/{id}"
                    });
                }
            }

            return result;
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open)
                await conn.CloseAsync();
        }
    }

    // ───────────────────────────────────────────────────────────────────────────
    // Task 11.4: Kết xuất Excel/CSV (UTF-8 BOM) & Mẫu báo cáo chuẩn in ấn / PDF
    // ───────────────────────────────────────────────────────────────────────────

    public async Task<ExportFileResultDto> ExportToExcelCsvAsync(
        string dataset,
        string format = "csv",
        int? year = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        AccessControl.Require(ResourceReport, ActionExport);
        var normalizedDataset = ReportDatasets.Normalize(dataset);
        var normalizedFormat = NormalizeExportFormat(format);
        ValidateExportFilters(year, fromDate, toDate);

        if (normalizedDataset == ReportDatasets.NhatKyHeThong)
            AccessControl.Require(ResourceAudit, ActionView);

        var sections = await LoadExportSectionsAsync(normalizedDataset, year, fromDate, toDate);
        var totalRows = sections.Sum(s => s.Rows.Count);
        var title = GetReportTitle(normalizedDataset, year);
        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture);
        var slug = GetDatasetSlug(normalizedDataset);

        if (normalizedFormat == "xlsx")
        {
            var bytes = ReportExportFormatter.BuildXlsx(normalizedDataset, title, sections);
            return new ExportFileResultDto
            {
                Content = bytes,
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                FileName = $"bao-cao-{slug}-{stamp}.xlsx",
                Dataset = normalizedDataset,
                Format = "xlsx",
                RowCount = totalRows
            };
        }

        var csvBytes = ReportExportFormatter.BuildCsvUtf8Bom(sections);
        return new ExportFileResultDto
        {
            Content = csvBytes,
            ContentType = "text/csv; charset=utf-8",
            FileName = $"bao-cao-{slug}-{stamp}.csv",
            Dataset = normalizedDataset,
            Format = "csv",
            RowCount = totalRows
        };
    }

    public async Task<ExportFileResultDto> ExportSummaryReportAsync(
        string dataset = ReportDatasets.ThongKe,
        int? year = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? preparedBy = null)
    {
        AccessControl.Require(ResourceReport, ActionExport);
        var normalizedDataset = ReportDatasets.Normalize(dataset);
        ValidateExportFilters(year, fromDate, toDate);

        if (normalizedDataset == ReportDatasets.NhatKyHeThong)
            AccessControl.Require(ResourceAudit, ActionView);

        var sections = await LoadExportSectionsAsync(normalizedDataset, year, fromDate, toDate);
        var totalRows = sections.Sum(s => s.Rows.Count);
        var title = GetReportTitle(normalizedDataset, year);
        var subtitle = BuildReportSubtitle(year, fromDate, toDate, totalRows);
        var signer = string.IsNullOrWhiteSpace(preparedBy)
            ? (AccessControl.PrincipalProvider()?.FindFirst("name")?.Value
                ?? AccessControl.PrincipalProvider()?.Identity?.Name
                ?? AccessControl.RoleCode
                ?? "Cán bộ lập báo cáo")
            : preparedBy.Trim();

        var htmlBytes = ReportExportFormatter.BuildPrintableSummaryHtml(
            title,
            subtitle,
            signer,
            DateTime.Now,
            sections);

        var stamp = DateTime.Now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture);
        var slug = GetDatasetSlug(normalizedDataset);

        return new ExportFileResultDto
        {
            Content = htmlBytes,
            ContentType = "text/html; charset=utf-8",
            FileName = $"bao-cao-in-{slug}-{stamp}.html",
            Dataset = normalizedDataset,
            Format = "pdf-html",
            RowCount = totalRows
        };
    }

    private static string NormalizeExportFormat(string? format)
    {
        if (string.IsNullOrWhiteSpace(format)) return "csv";
        return format.Trim().ToLowerInvariant() switch
        {
            "csv" => "csv",
            "xlsx" or "excel" => "xlsx",
            _ => throw new ArgumentException("Định dạng xuất chỉ hỗ trợ 'csv' hoặc 'xlsx'.", nameof(format))
        };
    }

    private static void ValidateExportFilters(int? year, DateTime? fromDate, DateTime? toDate)
    {
        if (year.HasValue && (year.Value < 2000 || year.Value > 2100))
            throw new ArgumentException("Năm thống kê phải nằm trong khoảng 2000–2100.", nameof(year));
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.", nameof(fromDate));
    }

    private async Task<IReadOnlyList<ReportSectionData>> LoadExportSectionsAsync(
        string dataset,
        int? year,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (_customExportLoader != null)
            return await _customExportLoader(dataset, year, fromDate, toDate);

        if (dataset == ReportDatasets.ThongKe && _customLoader != null)
        {
            var charts = await _customLoader(year ?? DateTime.Now.Year);
            return BuildStatisticsSections(charts);
        }

        if (_injectedDb != null)
            return await QueryExportSectionsAsync(_injectedDb, dataset, year, fromDate, toDate);

        await using var db = AppRuntime.NewDb();
        return await QueryExportSectionsAsync(db, dataset, year, fromDate, toDate);
    }

    private static async Task<IReadOnlyList<ReportSectionData>> QueryExportSectionsAsync(
        ApplicationDbContext db,
        string dataset,
        int? year,
        DateTime? fromDate,
        DateTime? toDate)
    {
        if (dataset == ReportDatasets.ThongKe)
        {
            var charts = await QueryDatabaseAsync(db, year ?? DateTime.Now.Year);
            return BuildStatisticsSections(charts);
        }

        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();

        try
        {
            var tx = db.Database.CurrentTransaction?.GetDbTransaction();
            return dataset switch
            {
                ReportDatasets.HoSoThiThe => [await QueryBodiesExportAsync(conn, tx, year, fromDate, toDate)],
                ReportDatasets.HoSoNguoiMatTich => [await QueryMissingPersonsExportAsync(conn, tx, year, fromDate, toDate)],
                ReportDatasets.XacMinh => [await QueryVerificationsExportAsync(conn, tx, year, fromDate, toDate)],
                ReportDatasets.NhatKyHeThong => [await QueryAuditLogsExportAsync(conn, tx, year, fromDate, toDate)],
                _ => []
            };
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open)
                await conn.CloseAsync();
        }
    }

    // ───────────────────────────────────────────────────────────────────────────
    // Task 11.3: Thống kê chuyên đề theo khoảng thời gian và địa bàn
    // ───────────────────────────────────────────────────────────────────────────

    private static async Task<ThematicStatisticsDto> QueryThematicStatisticsAsync(
        ApplicationDbContext db,
        ThematicStatisticsFilterRequest filter)
    {
        var dto = new ThematicStatisticsDto
        {
            TuNgay = filter.TuNgay,
            DenNgay = filter.DenNgay,
            DiaBan = string.IsNullOrWhiteSpace(filter.DiaBan) ? null : filter.DiaBan.Trim(),
            ThoiGianTaoBaoCao = DateTime.Now
        };

        var toExclusive = filter.DenNgay?.Date.AddDays(1);
        var diaBanPattern = string.IsNullOrWhiteSpace(dto.DiaBan) ? null : $"%{dto.DiaBan}%";

        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();

        try
        {
            var tx = db.Database.CurrentTransaction?.GetDbTransaction();

            // 1. Tin báo theo trạng thái & mức độ ưu tiên
            var incidentStatusMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var incidentPriorityMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TrangThai, MucDoUuTien, COUNT(*) AS SoLuong
                FROM dbo.TinBao
                WHERE (@TuNgay IS NULL OR NgayTiepNhan >= @TuNgay)
                  AND (@DenExclusive IS NULL OR NgayTiepNhan < @DenExclusive)
                  AND (@DiaBan IS NULL OR DiaDiem LIKE @DiaBan)
                GROUP BY TrangThai, MucDoUuTien;
                """,
                ("@TuNgay", filter.TuNgay?.Date),
                ("@DenExclusive", toExclusive),
                ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var st = r.IsDBNull(0) ? "Khac" : r.GetString(0);
                    var pr = r.IsDBNull(1) ? "BinhThuong" : r.GetString(1);
                    var cnt = Convert.ToInt32(r.GetValue(2));
                    dto.TongTinBao += cnt;
                    incidentStatusMap[st] = incidentStatusMap.GetValueOrDefault(st) + cnt;
                    incidentPriorityMap[pr] = incidentPriorityMap.GetValueOrDefault(pr) + cnt;
                }
            }

            dto.TinBaoTheoTrangThai = BuildBreakdown(incidentStatusMap, dto.TongTinBao,
            [
                ("MoiTiepNhan", "Mới tiếp nhận", "#2563eb"),
                ("DaTiepNhan", "Đã tiếp nhận", "#0284c7"),
                ("YeuCauBoSung", "Yêu cầu bổ sung", "#d97706"),
                ("DangXacMinh", "Đang xác minh", "#7c3aed"),
                ("DaXuLy", "Đã xử lý", "#16a34a"),
                ("TuChoi", "Từ chối", "#dc2626"),
            ]);

            dto.TinBaoTheoMucDoUuTien = BuildBreakdown(incidentPriorityMap, dto.TongTinBao,
            [
                ("KhanCap", "Khẩn cấp", "#dc2626"),
                ("Cao", "Cao", "#ea580c"),
                ("BinhThuong", "Bình thường", "#2563eb"),
                ("Thap", "Thấp", "#64748b"),
            ]);

            // 2. Thi thể: Đã xác định danh tính vs Chưa xác định danh tính
            var bodyStatusMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TrangThai, COUNT(*) AS SoLuong
                FROM dbo.HoSoThiThe
                WHERE (@TuNgay IS NULL OR ThoiGianPhatHien >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianPhatHien < @DenExclusive)
                  AND (@DiaBan IS NULL OR DiaDiem LIKE @DiaBan)
                GROUP BY TrangThai;
                """,
                ("@TuNgay", filter.TuNgay?.Date),
                ("@DenExclusive", toExclusive),
                ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var st = r.IsDBNull(0) ? "Khac" : r.GetString(0);
                    var cnt = Convert.ToInt32(r.GetValue(1));
                    dto.TongThiThe += cnt;
                    bodyStatusMap[st] = bodyStatusMap.GetValueOrDefault(st) + cnt;
                    if (st is "DaXacDinh" or "DaBanGiao" or "DongHoSo")
                        dto.ThiTheDaXacDinh += cnt;
                    else
                        dto.ThiTheChuaXacDinh += cnt;
                }
            }

            dto.ThiTheTheoTrangThai = BuildBreakdown(bodyStatusMap, dto.TongThiThe,
            [
                ("MoiTiepNhan", "Mới tiếp nhận (Chưa xác định)", "#0284c7"),
                ("DangLuuGiu", "Đang lưu giữ (Chưa xác định)", "#0d9488"),
                ("DangXacMinh", "Đang xác minh (Chưa xác định)", "#d97706"),
                ("TiepTucLuuGiu", "Tiếp tục lưu giữ (Chưa xác định)", "#6366f1"),
                ("DaXacDinh", "Đã xác định danh tính", "#16a34a"),
                ("DaBanGiao", "Đã bàn giao", "#15803d"),
                ("DongHoSo", "Đã đóng hồ sơ", "#64748b"),
            ]);

            // 3. Người mất tích: Đã tìm thấy vs Đang tìm kiếm
            var missingMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TrangThai, COUNT(*) AS SoLuong
                FROM dbo.HoSoNguoiMatTich
                WHERE (@TuNgay IS NULL OR ThoiGianMatTich IS NULL OR ThoiGianMatTich >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianMatTich IS NULL OR ThoiGianMatTich < @DenExclusive)
                  AND (@DiaBan IS NULL OR NoiMatTich LIKE @DiaBan)
                GROUP BY TrangThai;
                """,
                ("@TuNgay", filter.TuNgay?.Date),
                ("@DenExclusive", toExclusive),
                ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var st = r.IsDBNull(0) ? "DangTimKiem" : r.GetString(0);
                    var cnt = Convert.ToInt32(r.GetValue(1));
                    dto.TongNguoiMatTich += cnt;
                    missingMap[st] = missingMap.GetValueOrDefault(st) + cnt;
                    switch (st)
                    {
                        case "DaTimThay": dto.MatTichDaTimThay += cnt; break;
                        case "DangTimKiem": dto.MatTichDangTimKiem += cnt; break;
                        case "CoHoSoNghiVan": dto.MatTichCoHoSoNghiVan += cnt; break;
                        case "DaDong": dto.MatTichDaDong += cnt; break;
                    }
                }
            }

            dto.MatTichTheoTrangThai = BuildBreakdown(missingMap, dto.TongNguoiMatTich,
            [
                ("DangTimKiem", "Đang tìm kiếm", "#2563eb"),
                ("CoHoSoNghiVan", "Có hồ sơ nghi vấn", "#d97706"),
                ("DaTimThay", "Đã tìm thấy", "#16a34a"),
                ("DaDong", "Đã đóng hồ sơ", "#64748b"),
            ]);

            // 4. Tỷ lệ Đối sánh & Xác minh thành công
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT ds.TrangThai, COUNT(*) AS SoLuong
                FROM dbo.DoiSanh ds
                INNER JOIN dbo.HoSoThiThe h ON ds.MaHoSoThiThe = h.MaHoSoThiThe
                WHERE (@TuNgay IS NULL OR ds.ThoiGianYeuCau >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ds.ThoiGianYeuCau < @DenExclusive)
                  AND (@DiaBan IS NULL OR h.DiaDiem LIKE @DiaBan)
                GROUP BY ds.TrangThai;
                """,
                ("@TuNgay", filter.TuNgay?.Date),
                ("@DenExclusive", toExclusive),
                ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var st = r.IsDBNull(0) ? "ChoXuLy" : r.GetString(0);
                    var cnt = Convert.ToInt32(r.GetValue(1));
                    dto.TongCapDoiSanh += cnt;
                    if (st == "ChuyenXacMinh") dto.CapDoiSanhChuyenXacMinh += cnt;
                    else if (st == "LoaiBo") dto.CapDoiSanhLoaiBo += cnt;
                }
            }

            await using (var cmd = CreateCmd(conn, tx, """
                SELECT xm.KetQua, xm.TrangThai, COUNT(*) AS SoLuong
                FROM dbo.XacMinh xm
                INNER JOIN dbo.DoiSanh ds ON xm.MaDoiSanh = ds.MaDoiSanh
                INNER JOIN dbo.HoSoThiThe h ON ds.MaHoSoThiThe = h.MaHoSoThiThe
                WHERE (@TuNgay IS NULL OR xm.ThoiGian >= @TuNgay)
                  AND (@DenExclusive IS NULL OR xm.ThoiGian < @DenExclusive)
                  AND (@DiaBan IS NULL OR h.DiaDiem LIKE @DiaBan)
                GROUP BY xm.KetQua, xm.TrangThai;
                """,
                ("@TuNgay", filter.TuNgay?.Date),
                ("@DenExclusive", toExclusive),
                ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var kq = r.IsDBNull(0) ? null : r.GetString(0);
                    var st = r.IsDBNull(1) ? "DangThamTra" : r.GetString(1);
                    var cnt = Convert.ToInt32(r.GetValue(2));
                    dto.TongPhienXacMinh += cnt;
                    if (kq == "Khop") dto.XacMinhKhop += cnt;
                    else if (kq == "KhongKhop") dto.XacMinhKhongKhop += cnt;
                    else dto.XacMinhChoKetLuan += cnt;
                    if (st == "DaDuyet") dto.XacMinhDaDuyet += cnt;
                }
            }

            // 5. Thống kê theo Địa bàn (nhóm theo Tỉnh/Thành phố hoặc Địa điểm)
            var areaMap = new Dictionary<string, AreaStatisticsRowDto>(StringComparer.OrdinalIgnoreCase);
            AreaStatisticsRowDto GetArea(string raw)
            {
                var key = NormalizeAreaName(raw);
                if (!areaMap.TryGetValue(key, out var row))
                {
                    row = new AreaStatisticsRowDto { DiaBan = key };
                    areaMap[key] = row;
                }
                return row;
            }

            await using (var cmd = CreateCmd(conn, tx, """
                SELECT ISNULL(DiaDiem, N'Chưa rõ')
                FROM dbo.TinBao
                WHERE (@TuNgay IS NULL OR NgayTiepNhan >= @TuNgay)
                  AND (@DenExclusive IS NULL OR NgayTiepNhan < @DenExclusive)
                  AND (@DiaBan IS NULL OR DiaDiem LIKE @DiaBan);
                """, ("@TuNgay", filter.TuNgay?.Date), ("@DenExclusive", toExclusive), ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync()) GetArea(r.GetString(0)).SoTinBao++;
            }

            await using (var cmd = CreateCmd(conn, tx, """
                SELECT ISNULL(DiaDiem, N'Chưa rõ'), TrangThai
                FROM dbo.HoSoThiThe
                WHERE (@TuNgay IS NULL OR ThoiGianPhatHien >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianPhatHien < @DenExclusive)
                  AND (@DiaBan IS NULL OR DiaDiem LIKE @DiaBan);
                """, ("@TuNgay", filter.TuNgay?.Date), ("@DenExclusive", toExclusive), ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var row = GetArea(r.GetString(0));
                    var st = r.GetString(1);
                    if (st is "DaXacDinh" or "DaBanGiao" or "DongHoSo") row.ThiTheDaXacDinh++;
                    else row.ThiTheChuaXacDinh++;
                }
            }

            await using (var cmd = CreateCmd(conn, tx, """
                SELECT ISNULL(NoiMatTich, N'Chưa rõ'), TrangThai
                FROM dbo.HoSoNguoiMatTich
                WHERE (@TuNgay IS NULL OR ThoiGianMatTich IS NULL OR ThoiGianMatTich >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianMatTich IS NULL OR ThoiGianMatTich < @DenExclusive)
                  AND (@DiaBan IS NULL OR NoiMatTich LIKE @DiaBan);
                """, ("@TuNgay", filter.TuNgay?.Date), ("@DenExclusive", toExclusive), ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var row = GetArea(r.GetString(0));
                    var st = r.GetString(1);
                    if (st == "DaTimThay") row.NguoiMatTichDaTimThay++;
                    else if (st == "DangTimKiem" || st == "CoHoSoNghiVan") row.NguoiMatTichDangTim++;
                }
            }

            dto.ThongKeTheoDiaBan = areaMap.Values
                .OrderByDescending(x => x.SoTinBao + x.ThiTheChuaXacDinh + x.ThiTheDaXacDinh + x.NguoiMatTichDangTim)
                .Take(20)
                .ToList();

            // 6. Danh sách các trường hợp thi thể chưa xác định danh tính gần đây
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TOP (20) MaHoSoThiThe, ThoiGianPhatHien, ISNULL(DiaDiem, N'Chưa rõ'),
                       ISNULL(GioiTinh, N'KhongXacDinh'), TuoiUocLuong, TrangThai
                FROM dbo.HoSoThiThe
                WHERE TrangThai IN (N'MoiTiepNhan', N'DangLuuGiu', N'DangXacMinh', N'TiepTucLuuGiu')
                  AND (@TuNgay IS NULL OR ThoiGianPhatHien >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianPhatHien < @DenExclusive)
                  AND (@DiaBan IS NULL OR DiaDiem LIKE @DiaBan)
                ORDER BY ThoiGianPhatHien DESC;
                """, ("@TuNgay", filter.TuNgay?.Date), ("@DenExclusive", toExclusive), ("@DiaBan", diaBanPattern)))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    dto.ThiTheChuaXacDinhGanDay.Add(new UnidentifiedBodySummaryDto
                    {
                        MaHoSoThiThe = r.GetInt64(0),
                        ThoiGianPhatHien = r.GetDateTime(1),
                        DiaDiem = r.GetString(2),
                        GioiTinh = r.GetString(3),
                        TuoiUocLuong = r.IsDBNull(4) ? null : r.GetInt16(4),
                        TrangThai = r.GetString(5)
                    });
                }
            }

            return dto;
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open)
                await conn.CloseAsync();
        }
    }

    internal static IReadOnlyList<ReportSectionData> BuildStatisticsSections(DashboardChartsDto charts)
    {
        var monthlyRows = charts.ThongKeTheoThang
            .Select(m => (IReadOnlyList<string>)
            [
                m.NhanThang,
                m.SoTinBao.ToString(CultureInfo.InvariantCulture),
                m.SoThiTheTiepNhan.ToString(CultureInfo.InvariantCulture),
                m.SoXacMinhThanhCong.ToString(CultureInfo.InvariantCulture)
            ])
            .ToList();

        var statusRows = charts.PhanBoTrangThaiThiThe
            .Select(s => (IReadOnlyList<string>)
            [
                s.NhanTrangThai,
                s.TrangThai,
                s.SoLuong.ToString(CultureInfo.InvariantCulture),
                $"{s.TyLePhanTram:0.##}%"
            ])
            .ToList();

        var zoneRows = charts.CongSuatTheoKhu
            .Select(z => (IReadOnlyList<string>)
            [
                z.Khu,
                z.TongSucChua.ToString(CultureInfo.InvariantCulture),
                z.DangChua.ToString(CultureInfo.InvariantCulture),
                z.ConTrong.ToString(CultureInfo.InvariantCulture),
                $"{z.TyLeLapDay:0.##}%"
            ])
            .ToList();

        return
        [
            new ReportSectionData
            {
                Heading = $"1. Thống kê theo tháng năm {charts.Nam} (Tin báo: {charts.TongTinBaoNam}, Thi thể: {charts.TongThiTheNam}, Xác minh thành công: {charts.TongXacMinhThanhCongNam})",
                Headers = ["Tháng", "Số tin báo", "Thi thể tiếp nhận", "Xác minh thành công"],
                Rows = monthlyRows
            },
            new ReportSectionData
            {
                Heading = $"2. Phân bổ trạng thái hồ sơ thi thể năm {charts.Nam} (Tổng: {charts.TongHoSoThiThe})",
                Headers = ["Trạng thái", "Mã trạng thái", "Số lượng", "Tỷ lệ"],
                Rows = statusRows
            },
            new ReportSectionData
            {
                Heading = "3. Công suất kho lưu trữ theo khu vực",
                Headers = ["Khu vực", "Tổng sức chứa", "Đang chứa", "Còn trống", "Tỷ lệ lấp đầy"],
                Rows = zoneRows
            }
        ];
    }

    private static async Task<ReportSectionData> QueryBodiesExportAsync(
        DbConnection conn, DbTransaction? tx, int? year, DateTime? fromDate, DateTime? toDate)
    {
        var (whereClause, parameters) = BuildDateWhere("ThoiGianPhatHien", year, fromDate, toDate);
        var sql = $"""
            SELECT TOP (2000)
                MaHoSoThiThe,
                ThoiGianPhatHien,
                ISNULL(DiaDiem, N''),
                TrangThai,
                ISNULL(GioiTinh, N'KhongXacDinh'),
                TuoiUocLuong,
                ChieuCao,
                ISNULL(DacDiemCoThe, N'')
            FROM dbo.HoSoThiThe
            {whereClause}
            ORDER BY ThoiGianPhatHien DESC;
            """;

        var rows = new List<IReadOnlyList<string>>();
        await using var cmd = CreateFilteredCmd(conn, tx, sql, parameters);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            rows.Add(
            [
                r.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                r.GetDateTime(1).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                r.GetString(2),
                Body.GetStatusLabel(r.GetString(3)),
                r.GetString(4),
                r.IsDBNull(5) ? "" : r.GetInt16(5).ToString(CultureInfo.InvariantCulture),
                r.IsDBNull(6) ? "" : r.GetDecimal(6).ToString("0.#", CultureInfo.InvariantCulture),
                r.GetString(7)
            ]);
        }

        return new ReportSectionData
        {
            Heading = "Danh sách hồ sơ thi thể",
            Headers = ["Mã hồ sơ", "Thời gian phát hiện", "Địa điểm", "Trạng thái", "Giới tính", "Tuổi ước lượng", "Chiều cao (cm)", "Đặc điểm cơ thể"],
            Rows = rows
        };
    }

    private static async Task<ReportSectionData> QueryMissingPersonsExportAsync(
        DbConnection conn, DbTransaction? tx, int? year, DateTime? fromDate, DateTime? toDate)
    {
        var (whereClause, parameters) = BuildDateWhere("ThoiGianMatTich", year, fromDate, toDate);
        var sql = $"""
            SELECT TOP (2000)
                MaHoSoMatTich,
                HoTen,
                NgaySinh,
                ISNULL(GioiTinh, N''),
                ThoiGianMatTich,
                ISNULL(NoiMatTich, N''),
                TrangThai,
                ChieuCao,
                ISNULL(DacDiemNhanDang, N'')
            FROM dbo.HoSoNguoiMatTich
            {whereClause}
            ORDER BY MaHoSoMatTich DESC;
            """;

        var rows = new List<IReadOnlyList<string>>();
        await using var cmd = CreateFilteredCmd(conn, tx, sql, parameters);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            rows.Add(
            [
                r.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                r.GetString(1),
                r.IsDBNull(2) ? "" : r.GetDateTime(2).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                r.GetString(3),
                r.IsDBNull(4) ? "" : r.GetDateTime(4).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                r.GetString(5),
                MissingPerson.GetStatusLabel(r.GetString(6)),
                r.IsDBNull(7) ? "" : r.GetDecimal(7).ToString("0.#", CultureInfo.InvariantCulture),
                r.GetString(8)
            ]);
        }

        return new ReportSectionData
        {
            Heading = "Danh sách hồ sơ người mất tích",
            Headers = ["Mã hồ sơ", "Họ và tên", "Ngày sinh", "Giới tính", "Thời gian mất tích", "Nơi mất tích", "Trạng thái", "Chiều cao (cm)", "Đặc điểm nhận dạng"],
            Rows = rows
        };
    }

    private static async Task<ReportSectionData> QueryVerificationsExportAsync(
        DbConnection conn, DbTransaction? tx, int? year, DateTime? fromDate, DateTime? toDate)
    {
        var (whereClause, parameters) = BuildDateWhere("xm.ThoiGian", year, fromDate, toDate);
        var sql = $"""
            SELECT TOP (2000)
                xm.MaXacMinh,
                xm.MaDoiSanh,
                ISNULL(xm.PhuongPhap, N''),
                xm.ThoiGian,
                xm.TrangThai,
                ISNULL(xm.KetQua, N''),
                xm.MucDoChacChan,
                ISNULL(tk.HoTen, tk.TenDangNhap)
            FROM dbo.XacMinh xm
            LEFT JOIN dbo.TaiKhoan tk ON tk.MaTaiKhoan = xm.MaTaiKhoanThucHien
            {whereClause}
            ORDER BY xm.ThoiGian DESC;
            """;

        var rows = new List<IReadOnlyList<string>>();
        await using var cmd = CreateFilteredCmd(conn, tx, sql, parameters);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            rows.Add(
            [
                r.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                r.GetInt64(1).ToString(CultureInfo.InvariantCulture),
                r.GetString(2),
                r.GetDateTime(3).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                Verification.GetStatusLabel(r.GetString(4)),
                Verification.GetResultLabel(r.IsDBNull(5) ? null : r.GetString(5)),
                r.IsDBNull(6) ? "" : $"{r.GetDecimal(6):0.##}%",
                r.IsDBNull(7) ? "" : r.GetString(7)
            ]);
        }

        return new ReportSectionData
        {
            Heading = "Danh sách phiên xác minh & phê duyệt danh tính",
            Headers = ["Mã xác minh", "Mã đối sánh", "Phương pháp", "Thời gian", "Trạng thái", "Kết luận", "Mức độ chắc chắn", "Cán bộ thực hiện"],
            Rows = rows
        };
    }

    private static async Task<ReportSectionData> QueryAuditLogsExportAsync(
        DbConnection conn, DbTransaction? tx, int? year, DateTime? fromDate, DateTime? toDate)
    {
        var (whereClause, parameters) = BuildDateWhere("nk.ThoiGian", year, fromDate, toDate);
        var sql = $"""
            SELECT TOP (2000)
                nk.MaNhatKy,
                nk.ThoiGian,
                nk.HanhDong,
                ISNULL(nk.DoiTuongTacDong, N''),
                ISNULL(tk.TenDangNhap, N'HeThong')
            FROM dbo.NhatKyHeThong nk
            LEFT JOIN dbo.TaiKhoan tk ON tk.MaTaiKhoan = nk.MaTaiKhoan
            {whereClause}
            ORDER BY nk.ThoiGian DESC;
            """;

        var rows = new List<IReadOnlyList<string>>();
        await using var cmd = CreateFilteredCmd(conn, tx, sql, parameters);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            var action = r.GetString(2);
            rows.Add(
            [
                r.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                r.GetDateTime(1).ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                AuditLog.GetActionLabel(action),
                action,
                r.GetString(3),
                r.GetString(4)
            ]);
        }

        return new ReportSectionData
        {
            Heading = "Nhật ký hoạt động hệ thống",
            Headers = ["Mã nhật ký", "Thời gian", "Mô tả hành động", "Mã hành động", "Đối tượng tác động", "Tài khoản"],
            Rows = rows
        };
    }

    private static (string WhereClause, List<(string Name, object Value)> Params) BuildDateWhere(
        string columnName, int? year, DateTime? fromDate, DateTime? toDate)
    {
        var clauses = new List<string>();
        var parameters = new List<(string, object)>();

        if (year.HasValue)
        {
            clauses.Add($"YEAR({columnName}) = @Year");
            parameters.Add(("@Year", year.Value));
        }
        if (fromDate.HasValue)
        {
            clauses.Add($"{columnName} >= @FromDate");
            parameters.Add(("@FromDate", fromDate.Value.Date));
        }
        if (toDate.HasValue)
        {
            clauses.Add($"{columnName} < @ToDate");
            parameters.Add(("@ToDate", toDate.Value.Date.AddDays(1)));
        }

        var where = clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty;
        return (where, parameters);
    }

    private static DbCommand CreateFilteredCmd(
        DbConnection conn, DbTransaction? tx, string sql, IReadOnlyList<(string Name, object Value)> parameters)
    {
        var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value;
            cmd.Parameters.Add(p);
        }
        return cmd;
    }

    private static string GetReportTitle(string dataset, int? year) => dataset switch
    {
        ReportDatasets.ThongKe => $"BÁO CÁO THỐNG KÊ TỔNG HỢP NĂM {year ?? DateTime.Now.Year}",
        ReportDatasets.HoSoThiThe => "BÁO CÁO DANH SÁCH HỒ SƠ THI THỂ",
        ReportDatasets.HoSoNguoiMatTich => "BÁO CÁO DANH SÁCH HỒ SƠ NGƯỜI MẤT TÍCH",
        ReportDatasets.XacMinh => "BÁO CÁO DANH SÁCH PHIÊN XÁC MINH & PHÊ DUYỆT",
        ReportDatasets.NhatKyHeThong => "BÁO CÁO NHẬT KÝ HOẠT ĐỘNG HỆ THỐNG",
        _ => "BÁO CÁO TỔNG HỢP HỆ THỐNG"
    };

    private static string GetDatasetSlug(string dataset) => dataset switch
    {
        ReportDatasets.ThongKe => "thong-ke",
        ReportDatasets.HoSoThiThe => "ho-so-thi-the",
        ReportDatasets.HoSoNguoiMatTich => "nguoi-mat-tich",
        ReportDatasets.XacMinh => "xac-minh",
        ReportDatasets.NhatKyHeThong => "nhat-ky-he-thong",
        _ => "tong-hop"
    };

    private static string BuildReportSubtitle(int? year, DateTime? fromDate, DateTime? toDate, int totalRows)
    {
        var parts = new List<string>();
        if (year.HasValue) parts.Add($"Năm {year.Value}");
        if (fromDate.HasValue || toDate.HasValue)
        {
            var fromStr = fromDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "...";
            var toStr = toDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "...";
            parts.Add($"Từ ngày {fromStr} đến ngày {toStr}");
        }
        parts.Add($"Tổng số dòng dữ liệu: {totalRows}");
        return string.Join(" | ", parts);
    }

    private static List<CountBreakdownItemDto> BuildBreakdown(
        Dictionary<string, int> counts,
        int total,
        (string Key, string Label, string Color)[] defs)
    {
        return defs.Select(d =>
        {
            var cnt = counts.GetValueOrDefault(d.Key, 0);
            return new CountBreakdownItemDto
            {
                Key = d.Key,
                Label = d.Label,
                Count = cnt,
                Percentage = total == 0 ? 0m : Math.Round(cnt * 100m / total, 1),
                ColorHex = d.Color
            };
        }).ToList();
    }

    private static string NormalizeAreaName(string raw)
    {
        var trimmed = raw.Trim();
        if (string.IsNullOrEmpty(trimmed)) return "Chưa rõ";
        var parts = trimmed.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return parts.Length > 0 ? parts[^1] : trimmed;
    }
}
