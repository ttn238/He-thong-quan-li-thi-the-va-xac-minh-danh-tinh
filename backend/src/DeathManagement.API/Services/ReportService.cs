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
}
