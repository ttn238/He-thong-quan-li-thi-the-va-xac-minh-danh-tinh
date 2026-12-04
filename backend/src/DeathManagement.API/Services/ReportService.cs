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

    public ReportService(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    internal ReportService(Func<int, Task<DashboardChartsDto>> customLoader)
    {
        _customLoader = customLoader;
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
}
