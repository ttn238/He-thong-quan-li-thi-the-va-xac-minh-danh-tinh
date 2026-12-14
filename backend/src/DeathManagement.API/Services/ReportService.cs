using System.Data;
using System.Data.Common;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

/// <summary>
/// Dịch vụ truy vấn số liệu thống kê thực tế cho Dashboard biểu đồ (Task 10.14).
/// </summary>
public class ReportService : IReportService
{
    private readonly ApplicationDbContext? _injectedDb;
    private readonly Func<int, Task<DashboardChartsDto>>? _customLoader;
    private readonly Func<Task<OfficerDashboardSummaryDto>>? _customOfficerLoader;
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

        await using var db = Program.NewDb();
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

        await using var db = Program.NewDb();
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

        await using var db = Program.NewDb();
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

            // 2. Phân bổ trạng thái hồ sơ thi thể
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT TrangThai, COUNT(*) AS SoLuong
                FROM dbo.HoSoThiThe
                GROUP BY TrangThai;
                """))
            await using (var r = await cmd.ExecuteReaderAsync())
            {
                while (await r.ReadAsync())
                {
                    var status = r.IsDBNull(0) ? "Khac" : r.GetString(0);
                    statusCounts[status] = r.GetInt32(1);
                }
            }

            // 3. Tỷ lệ lấp đầy công suất kho lưu trữ theo từng Khu vực (v_TinhTrangViTri)
            await using (var cmd = CreateCmd(conn, tx, """
                SELECT
                    Khu,
                    SUM(SucChua) AS TongSucChua,
                    SUM(DangChua) AS DangChua,
                    SUM(ConTrong) AS ConTrong
                FROM dbo.v_TinhTrangViTri
                GROUP BY Khu
                ORDER BY Khu;
                """))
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
                    xm.PhuongPhapXacMinh,
                    xm.ThoiGianXacMinh
                FROM dbo.XacMinh xm
                JOIN dbo.DoiSanh ds ON ds.MaDoiSanh = xm.MaDoiSanh
                JOIN dbo.HoSoNguoiMatTich mt ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
                WHERE xm.TrangThai = N'ChoDuyet'
                ORDER BY xm.ThoiGianXacMinh DESC;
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
                WHERE (@TuNgay IS NULL OR ThoiGianTao >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianTao < @DenExclusive)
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
                WHERE (@TuNgay IS NULL OR xm.ThoiGianTao >= @TuNgay)
                  AND (@DenExclusive IS NULL OR xm.ThoiGianTao < @DenExclusive)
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
                WHERE (@TuNgay IS NULL OR ThoiGianTao >= @TuNgay)
                  AND (@DenExclusive IS NULL OR ThoiGianTao < @DenExclusive)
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
