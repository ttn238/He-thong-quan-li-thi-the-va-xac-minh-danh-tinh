using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Storage;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeathManagement.API.Repositories;

/// <summary>
/// Kho lưu trữ dữ liệu vị trí lưu trữ thi thể tương tác trực tiếp với bảng ViTriLuuTru
/// </summary>
public class StorageRepository : IStorageRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public StorageRepository(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    private async Task<T> WithDbAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        if (_injectedDb != null)
            return await action(_injectedDb);

        await using var db = AppRuntime.NewDb();
        return await action(db);
    }

    private async Task WithDbAsync(Func<ApplicationDbContext, Task> action)
    {
        if (_injectedDb != null)
        {
            await action(_injectedDb);
            return;
        }

        await using var db = AppRuntime.NewDb();
        await action(db);
    }

    public Task<PagedResult<StorageLocation>> GetPagedListAsync(StorageLocationFilterRequest filter) =>
        WithDbAsync(async db =>
        {
            var query = db.StorageLocations.AsNoTracking().AsQueryable();

            // 1. Tìm kiếm theo từ khóa (Khu, Tủ, Ngăn, Vị trí đầy đủ)
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                query = query.Where(x =>
                    x.Khu.Contains(kw) ||
                    x.Tu.Contains(kw) ||
                    x.Ngan.Contains(kw) ||
                    (x.Khu + " - " + x.Tu + " - " + x.Ngan).Contains(kw));
            }

            // 2. Lọc theo Khu
            if (!string.IsNullOrWhiteSpace(filter.Khu))
            {
                var khu = filter.Khu.Trim();
                query = query.Where(x => x.Khu == khu);
            }

            // 3. Lọc theo Tủ
            if (!string.IsNullOrWhiteSpace(filter.Tu))
            {
                var tu = filter.Tu.Trim();
                query = query.Where(x => x.Tu == tu);
            }

            var totalCount = await query.CountAsync();

            var pageIndex = filter.PageIndex > 0 ? filter.PageIndex : 1;
            var pageSize = filter.PageSize > 0 ? filter.PageSize : 10;

            var items = await query
                .OrderBy(x => x.Khu)
                .ThenBy(x => x.Tu)
                .ThenBy(x => x.Ngan)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<StorageLocation>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        });

    public Task<List<StorageLocation>> GetAllAsync() =>
        WithDbAsync(db => db.StorageLocations
            .AsNoTracking()
            .OrderBy(x => x.Khu)
            .ThenBy(x => x.Tu)
            .ThenBy(x => x.Ngan)
            .ToListAsync());

    public Task<StorageLocation?> GetByIdAsync(int id) =>
        WithDbAsync(db => db.StorageLocations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaViTri == id));

    public Task<bool> ExistsAsync(string khu, string tu, string ngan, int? excludeId = null) =>
        WithDbAsync(db =>
        {
            var cleanKhu = khu.Trim();
            var cleanTu = tu.Trim();
            var cleanNgan = ngan.Trim();

            return db.StorageLocations.AsNoTracking().AnyAsync(x =>
                x.Khu == cleanKhu &&
                x.Tu == cleanTu &&
                x.Ngan == cleanNgan &&
                (!excludeId.HasValue || x.MaViTri != excludeId.Value));
        });

    public Task<bool> HasStorageHistoryAsync(int id) =>
        WithDbAsync(async db =>
        {
            try
            {
                var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT COUNT(1) FROM dbo.LichSuLuuTru WHERE MaViTri = @id";
                var param = cmd.CreateParameter();
                param.ParameterName = "@id";
                param.Value = id;
                cmd.Parameters.Add(param);

                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result) > 0;
            }
            catch
            {
                return false;
            }
        });

    public Task<StorageLocation> AddAsync(StorageLocation location) =>
        WithDbAsync(async db =>
        {
            db.StorageLocations.Add(location);
            await db.SaveChangesAsync();
            return location;
        });

    public Task UpdateAsync(StorageLocation location) =>
        WithDbAsync(async db =>
        {
            var occupancyMap = await GetOccupancyMapAsync(db);
            var currentOccupancy = occupancyMap.TryGetValue(location.MaViTri, out var occ) ? occ : 0;
            if (location.SucChua < currentOccupancy)
                throw new InvalidOperationException(
                    $"Không thể giảm sức chứa xuống {location.SucChua} vì ngăn đang lưu giữ {currentOccupancy} thi thể.");

            db.StorageLocations.Update(location);
            await db.SaveChangesAsync();
        });

    public Task DeleteAsync(StorageLocation location) =>
        WithDbAsync(async db =>
        {
            db.StorageLocations.Remove(location);
            await db.SaveChangesAsync();
        });

    public Task<List<string>> GetDistinctKhuListAsync() =>
        WithDbAsync(db => db.StorageLocations
            .AsNoTracking()
            .Select(x => x.Khu)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync());

    public Task<List<string>> GetDistinctTuListAsync(string? khu = null) =>
        WithDbAsync(db =>
        {
            var query = db.StorageLocations.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(khu))
            {
                var cleanKhu = khu.Trim();
                query = query.Where(x => x.Khu == cleanKhu);
            }

            return query
                .Select(x => x.Tu)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();
        });

    internal Task TryDeleteOrphanBodyAsync(long maHoSoThiThe) =>
        WithDbAsync(async db =>
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                DELETE FROM dbo.HoSoThiThe
                WHERE MaHoSoThiThe = {maHoSoThiThe}
                  AND NOT EXISTS (SELECT 1 FROM dbo.LichSuLuuTru WHERE MaHoSoThiThe = {maHoSoThiThe})
                """);
        });

    private static async Task<Dictionary<int, int>> GetOccupancyMapAsync(ApplicationDbContext db)
    {
        var map = new Dictionary<int, int>();
        try
        {
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open)
            {
                await conn.OpenAsync();
            }

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT MaViTri, ISNULL(DangChua, 0) AS DangChua FROM dbo.v_TinhTrangViTri";
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var id = reader.GetInt32(0);
                var occ = Convert.ToInt32(reader[1]);
                map[id] = occ;
            }
        }
        catch
        {
            // Trong môi trường In-Memory test hoặc khi View chưa khởi tạo, bỏ qua để fallback
        }
        return map;
    }

    public Task<List<StorageZoneDto>> GetZonesSummaryAsync() =>
        WithDbAsync(async db =>
        {
            var occupancyMap = await GetOccupancyMapAsync(db);
            var locations = await db.StorageLocations.AsNoTracking().ToListAsync();

            return locations
                .GroupBy(x => x.Khu)
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var distinctTu = g.Select(x => x.Tu).Distinct().OrderBy(t => t).ToList();
                    var tongSucChua = g.Sum(x => x.SucChua);
                    var dangChua = g.Sum(x => occupancyMap.TryGetValue(x.MaViTri, out var occ) ? occ : 0);

                    return new StorageZoneDto
                    {
                        Khu = g.Key,
                        TongSoTu = distinctTu.Count,
                        TongSoNgan = g.Count(),
                        TongSucChua = tongSucChua,
                        DangChua = dangChua,
                        DanhSachTu = distinctTu
                    };
                })
                .ToList();
        });

    public Task<List<StorageCabinetDto>> GetCabinetsByZoneAsync(string khu) =>
        WithDbAsync(async db =>
        {
            var cleanKhu = (khu ?? string.Empty).Trim();
            var occupancyMap = await GetOccupancyMapAsync(db);
            var locations = await db.StorageLocations.AsNoTracking()
                .Where(x => x.Khu == cleanKhu)
                .ToListAsync();

            return locations
                .GroupBy(x => x.Tu)
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var tongSucChua = g.Sum(x => x.SucChua);
                    var dangChua = g.Sum(x => occupancyMap.TryGetValue(x.MaViTri, out var occ) ? occ : 0);

                    return new StorageCabinetDto
                    {
                        Khu = cleanKhu,
                        Tu = g.Key,
                        TongSoNgan = g.Count(),
                        TongSucChua = tongSucChua,
                        DangChua = dangChua,
                        DanhSachNgan = g.OrderBy(x => x.Ngan).Select(x => new StorageLocationDto
                        {
                            MaViTri = x.MaViTri,
                            Khu = x.Khu,
                            Tu = x.Tu,
                            Ngan = x.Ngan,
                            SucChua = x.SucChua
                        }).ToList()
                    };
                })
                .ToList();
        });

    public Task<StorageZoneDto?> GetZoneSummaryAsync(string khu) =>
        WithDbAsync(async db =>
        {
            var cleanKhu = (khu ?? string.Empty).Trim();
            var occupancyMap = await GetOccupancyMapAsync(db);
            var locations = await db.StorageLocations.AsNoTracking()
                .Where(x => x.Khu == cleanKhu)
                .ToListAsync();

            if (locations.Count == 0)
                return null;

            var distinctTu = locations.Select(x => x.Tu).Distinct().OrderBy(t => t).ToList();
            var tongSucChua = locations.Sum(x => x.SucChua);
            var dangChua = locations.Sum(x => occupancyMap.TryGetValue(x.MaViTri, out var occ) ? occ : 0);

            return new StorageZoneDto
            {
                Khu = cleanKhu,
                TongSoTu = distinctTu.Count,
                TongSoNgan = locations.Count,
                TongSucChua = tongSucChua,
                DangChua = dangChua,
                DanhSachTu = distinctTu
            };
        });

    /// <summary>
    /// Tra cứu dòng thời gian lịch sử xếp và luân chuyển vị trí của một hồ sơ thi thể (Task 7.7).
    /// Kết nối LichSuLuuTru, ViTriLuuTru, NhatKyHeThong và TaiKhoanNguoiDung; tính Thời gian ra
    /// theo mốc chuyển tiếp kế tiếp và gắn cờ Active cho vị trí đang lưu giữ hiện tại.
    /// </summary>
    public Task<List<StorageMovementHistoryDto>> GetMovementHistoryAsync(long maHoSoThiThe) =>
        WithDbAsync(async db =>
        {
            var body = await db.Bodies.AsNoTracking()
                .Where(x => x.MaHoSoThiThe == maHoSoThiThe)
                .Select(x => new { x.MaHoSoThiThe, x.TrangThai })
                .FirstOrDefaultAsync()
                ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

            var items = new List<StorageMovementHistoryDto>();
            var conn = db.Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose) await conn.OpenAsync();

            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
                cmd.CommandText = """
                    WITH OrderedMoves AS (
                        SELECT
                            ls.MaLichSu,
                            ls.MaHoSoThiThe,
                            ls.MaViTri,
                            v.Khu,
                            v.Tu,
                            v.Ngan,
                            ls.ThoiGian AS ThoiGianVao,
                            LEAD(ls.ThoiGian) OVER (
                                PARTITION BY ls.MaHoSoThiThe
                                ORDER BY ls.ThoiGian ASC, ls.MaLichSu ASC
                            ) AS ThoiGianRa,
                            ROW_NUMBER() OVER (
                                PARTITION BY ls.MaHoSoThiThe
                                ORDER BY ls.ThoiGian ASC, ls.MaLichSu ASC
                            ) AS StepNo
                        FROM dbo.LichSuLuuTru ls
                        INNER JOIN dbo.ViTriLuuTru v ON v.MaViTri = ls.MaViTri
                        WHERE ls.MaHoSoThiThe = @MaHoSoThiThe
                    )
                    SELECT
                        m.MaLichSu,
                        m.MaHoSoThiThe,
                        m.MaViTri,
                        m.Khu,
                        m.Tu,
                        m.Ngan,
                        m.ThoiGianVao,
                        m.ThoiGianRa,
                        m.StepNo,
                        nk.MaTaiKhoan,
                        tk.HoTen,
                        tk.TenDangNhap,
                        nk.HanhDong,
                        nk.DoiTuongTacDong
                    FROM OrderedMoves m
                    OUTER APPLY (
                        SELECT TOP 1 n.MaTaiKhoan, n.HanhDong, n.DoiTuongTacDong
                        FROM dbo.NhatKyHeThong n
                        WHERE n.DoiTuongTacDong LIKE CONCAT(N'LichSuLuuTru#', m.MaLichSu, N'%')
                           OR (
                               n.HanhDong = N'DieuChuyenViTri'
                               AND n.DoiTuongTacDong LIKE CONCAT(N'HoSoThiThe#', m.MaHoSoThiThe, N':%#', m.MaViTri, N')%')
                               AND ABS(DATEDIFF(SECOND, n.ThoiGian, m.ThoiGianVao)) <= 10
                           )
                        ORDER BY n.ThoiGian DESC, n.MaNhatKy DESC
                    ) nk
                    LEFT JOIN dbo.TaiKhoanNguoiDung tk ON tk.MaTaiKhoan = nk.MaTaiKhoan
                    ORDER BY m.ThoiGianVao ASC, m.MaLichSu ASC;
                    """;

                var param = cmd.CreateParameter();
                param.ParameterName = "@MaHoSoThiThe";
                param.Value = maHoSoThiThe;
                cmd.Parameters.Add(param);

                var isBodyActiveInStorage = body.TrangThai is not (Body.StatusDaBanGiao or Body.StatusDongHoSo);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var thoiGianRa = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7);
                    var stepNo = reader.GetInt64(8);
                    var maTaiKhoan = reader.IsDBNull(9) ? (long?)null : reader.GetInt64(9);
                    var hoTen = reader.IsDBNull(10) ? null : reader.GetString(10);
                    var tenDangNhap = reader.IsDBNull(11) ? null : reader.GetString(11);
                    var doiTuong = reader.IsDBNull(13) ? null : reader.GetString(13);

                    var nguoiThaoTac = !string.IsNullOrWhiteSpace(hoTen)
                        ? (!string.IsNullOrWhiteSpace(tenDangNhap) ? $"{hoTen} ({tenDangNhap})" : hoTen)
                        : (maTaiKhoan.HasValue ? $"Tài khoản #{maTaiKhoan}" : "Hệ thống");

                    var lyDo = ExtractMovementReason(doiTuong, stepNo);

                    items.Add(new StorageMovementHistoryDto
                    {
                        MaLichSu       = reader.GetInt64(0),
                        MaHoSoThiThe   = reader.GetInt64(1),
                        MaViTri        = reader.GetInt32(2),
                        Khu            = reader.GetString(3),
                        Tu             = reader.GetString(4),
                        Ngan           = reader.GetString(5),
                        ThoiGianVao    = reader.GetDateTime(6),
                        ThoiGianRa     = thoiGianRa,
                        MaTaiKhoan     = maTaiKhoan,
                        NguoiThaoTac   = nguoiThaoTac,
                        LyDo           = lyDo,
                        LaViTriHienTai = thoiGianRa == null && isBodyActiveInStorage
                    });
                }
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }

            return items;
        });

    private static string ExtractMovementReason(string? doiTuongTacDong, long stepNo)
    {
        if (!string.IsNullOrWhiteSpace(doiTuongTacDong))
        {
            const string reasonMarker = "| LyDo:";
            var markerIdx = doiTuongTacDong.IndexOf(reasonMarker, StringComparison.OrdinalIgnoreCase);
            if (markerIdx >= 0)
            {
                var reason = doiTuongTacDong[(markerIdx + reasonMarker.Length)..].Trim();
                if (reason.Length > 0) return reason;
            }

            var colonIdx = doiTuongTacDong.IndexOf(':');
            if (colonIdx >= 0 && colonIdx + 1 < doiTuongTacDong.Length)
            {
                var extracted = doiTuongTacDong[(colonIdx + 1)..].Trim();
                if (extracted.Length > 0) return extracted;
            }
        }
        return stepNo <= 1 ? "Tiếp nhận và xếp ngăn lưu trữ ban đầu" : "Điều chuyển sang vị trí lưu trữ mới";
    }

    public Task<List<StorageLocationAvailabilityDto>> GetAvailableLocationsAsync(string? khu = null, string? tu = null) =>
        WithDbAsync(async db =>
        {
            var cleanKhu = string.IsNullOrWhiteSpace(khu) ? null : khu.Trim();
            var cleanTu = string.IsNullOrWhiteSpace(tu) ? null : tu.Trim();

            try
            {
                var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT MaViTri, Khu, Tu, Ngan, SucChua,
                           ISNULL(DangChua, 0) AS DangChua,
                           ISNULL(ConTrong, 0) AS ConTrong,
                           TrangThaiViTri
                    FROM dbo.v_TinhTrangViTri
                    WHERE ConTrong > 0
                      AND (@khu IS NULL OR Khu = @khu)
                      AND (@tu IS NULL OR Tu = @tu)
                    ORDER BY Khu, Tu, Ngan
                    """;

                AddParam(cmd, "@khu", cleanKhu);
                AddParam(cmd, "@tu", cleanTu);

                var list = new List<StorageLocationAvailabilityDto>();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(ReadAvailability(reader));
                }
                return list;
            }
            catch
            {
                // Fallback khi chạy trên In-Memory DB trong unit test (không có view v_TinhTrangViTri)
                var query = db.StorageLocations.AsNoTracking().AsQueryable();
                if (cleanKhu != null) query = query.Where(x => x.Khu == cleanKhu);
                if (cleanTu != null) query = query.Where(x => x.Tu == cleanTu);

                return await query
                    .Where(x => x.SucChua > 0)
                    .OrderBy(x => x.Khu)
                    .ThenBy(x => x.Tu)
                    .ThenBy(x => x.Ngan)
                    .Select(x => new StorageLocationAvailabilityDto
                    {
                        MaViTri = x.MaViTri,
                        Khu = x.Khu,
                        Tu = x.Tu,
                        Ngan = x.Ngan,
                        SucChua = x.SucChua,
                        DangChua = 0,
                        ConTrong = x.SucChua,
                        TrangThaiViTri = "Trong"
                    })
                    .ToListAsync();
            }
        });

    public Task<StorageLocationAvailabilityDto?> GetLocationAvailabilityAsync(int maViTri) =>
        WithDbAsync(async db =>
        {
            try
            {
                var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT MaViTri, Khu, Tu, Ngan, SucChua,
                           ISNULL(DangChua, 0) AS DangChua,
                           ISNULL(ConTrong, 0) AS ConTrong,
                           TrangThaiViTri
                    FROM dbo.v_TinhTrangViTri
                    WHERE MaViTri = @maViTri
                    """;
                AddParam(cmd, "@maViTri", maViTri);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return ReadAvailability(reader);
                }
                return null;
            }
            catch
            {
                var loc = await db.StorageLocations.AsNoTracking().FirstOrDefaultAsync(x => x.MaViTri == maViTri);
                if (loc == null) return null;

                return new StorageLocationAvailabilityDto
                {
                    MaViTri = loc.MaViTri,
                    Khu = loc.Khu,
                    Tu = loc.Tu,
                    Ngan = loc.Ngan,
                    SucChua = loc.SucChua,
                    DangChua = 0,
                    ConTrong = loc.SucChua,
                    TrangThaiViTri = loc.SucChua > 0 ? "Trong" : "DangLuuGiu"
                };
            }
        });

    private static void AddParam(System.Data.Common.DbCommand cmd, string name, object? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }

    private static StorageLocationAvailabilityDto ReadAvailability(System.Data.Common.DbDataReader reader) => new()
    {
        MaViTri = reader.GetInt32(0),
        Khu = reader.GetString(1),
        Tu = reader.GetString(2),
        Ngan = reader.GetString(3),
        SucChua = reader.GetInt32(4),
        DangChua = Convert.ToInt32(reader[5]),
        ConTrong = Convert.ToInt32(reader[6]),
        TrangThaiViTri = reader.GetString(7)
    };

    public async Task<List<AvailableStorageLocationDto>> GetAvailableLocationsForAssignmentAsync(string? khu = null, string? tu = null)
    {
        var available = await GetAvailableLocationsAsync(khu, tu);
        return available.Select(x => new AvailableStorageLocationDto
        {
            MaViTri = x.MaViTri,
            Khu = x.Khu,
            Tu = x.Tu,
            Ngan = x.Ngan,
            SucChua = x.SucChua,
            DangChua = x.DangChua,
            ConTrong = x.ConTrong,
            TrangThaiViTri = x.TrangThaiViTri
        }).ToList();
    }

    public Task<AssignStorageLocationResultDto> AssignStorageLocationAsync(long maHoSoThiThe, int maViTri, long maTaiKhoan) =>
        WithDbAsync(async db =>
        {
            var body = await db.Bodies.AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaHoSoThiThe == maHoSoThiThe)
                ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

            var trangThaiTruoc = body.TrangThai;
            if (trangThaiTruoc is Body.StatusDaBanGiao or Body.StatusDongHoSo)
            {
                throw new InvalidOperationException(
                    $"Hồ sơ thi thể #{maHoSoThiThe} đang ở trạng thái '{Body.GetStatusLabel(trangThaiTruoc)}', không thể phân vị trí lưu trữ.");
            }

            var location = await db.StorageLocations.AsNoTracking()
                .FirstOrDefaultAsync(x => x.MaViTri == maViTri)
                ?? throw new KeyNotFoundException($"Không tìm thấy vị trí lưu trữ có mã #{maViTri}.");

            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                // Kiểm tra tránh xếp trùng lại đúng ngăn hiện tại của thi thể
                using (var checkCmd = conn.CreateCommand())
                {
                    checkCmd.CommandText = "SELECT TOP (1) MaViTri FROM dbo.v_ViTriHienTai WHERE MaHoSoThiThe = @MaHoSoThiThe";
                    var pBody = checkCmd.CreateParameter();
                    pBody.ParameterName = "@MaHoSoThiThe";
                    pBody.Value = maHoSoThiThe;
                    checkCmd.Parameters.Add(pBody);

                    var currentSlotObj = await checkCmd.ExecuteScalarAsync();
                    if (currentSlotObj != null && currentSlotObj != DBNull.Value && Convert.ToInt32(currentSlotObj) == maViTri)
                    {
                        throw new InvalidOperationException(
                            $"Hồ sơ thi thể #{maHoSoThiThe} hiện đã đang được lưu giữ tại vị trí [{location.Khu} - {location.Tu} - {location.Ngan}].");
                    }
                }

                // Gọi thủ tục sp_XepViTri(@MaHoSoThiThe, @MaViTri, @MaTaiKhoan)
                // Trigger trg_LichSuLuuTru_KiemTra sẽ khóa ngăn (UPDLOCK), kiểm tra sức chứa
                // và tự động chuyển trạng thái từ MoiTiepNhan -> DangLuuGiu
                try
                {
                    using var spCmd = conn.CreateCommand();
                    spCmd.CommandText = "dbo.sp_XepViTri";
                    spCmd.CommandType = CommandType.StoredProcedure;

                    var pBody = spCmd.CreateParameter();
                    pBody.ParameterName = "@MaHoSoThiThe";
                    pBody.Value = maHoSoThiThe;
                    spCmd.Parameters.Add(pBody);

                    var pSlot = spCmd.CreateParameter();
                    pSlot.ParameterName = "@MaViTri";
                    pSlot.Value = maViTri;
                    spCmd.Parameters.Add(pSlot);

                    var pUser = spCmd.CreateParameter();
                    pUser.ParameterName = "@MaTaiKhoan";
                    pUser.Value = maTaiKhoan;
                    spCmd.Parameters.Add(pUser);

                    await spCmd.ExecuteNonQueryAsync();
                }
                catch (SqlException ex)
                {
                    throw ex.Number switch
                    {
                        50403 => new ForbiddenException(ex.Message),
                        50404 => new KeyNotFoundException(ex.Message),
                        50400 or 50304 => new InvalidOperationException(ex.Message),
                        50305 => new InvalidOperationException($"Ngăn [{location.Khu} - {location.Tu} - {location.Ngan}] đã đầy, không đủ sức chứa."),
                        1205 => new InvalidOperationException($"Ngăn [{location.Khu} - {location.Tu} - {location.Ngan}] đang được thao tác đồng thời. Vui lòng tải lại và thử lại."),
                        _ => new InvalidOperationException($"Không thể phân vị trí lưu trữ: {ex.Message}", ex)
                    };
                }

                // Đọc lại trạng thái mới sau khi trigger trg_LichSuLuuTru_KiemTra thực thi
                var trangThaiSau = trangThaiTruoc;
                using (var statusCmd = conn.CreateCommand())
                {
                    statusCmd.CommandText = "SELECT TrangThai FROM dbo.HoSoThiThe WHERE MaHoSoThiThe = @MaHoSoThiThe";
                    var pBody = statusCmd.CreateParameter();
                    pBody.ParameterName = "@MaHoSoThiThe";
                    pBody.Value = maHoSoThiThe;
                    statusCmd.Parameters.Add(pBody);

                    var statusObj = await statusCmd.ExecuteScalarAsync();
                    if (statusObj is string s && !string.IsNullOrWhiteSpace(s))
                        trangThaiSau = s;
                }

                var thoiGianXep = DateTime.Now;
                using (var timeCmd = conn.CreateCommand())
                {
                    timeCmd.CommandText = "SELECT TOP (1) ThoiGianXep FROM dbo.v_ViTriHienTai WHERE MaHoSoThiThe = @MaHoSoThiThe";
                    var pBody = timeCmd.CreateParameter();
                    pBody.ParameterName = "@MaHoSoThiThe";
                    pBody.Value = maHoSoThiThe;
                    timeCmd.Parameters.Add(pBody);

                    var timeObj = await timeCmd.ExecuteScalarAsync();
                    if (timeObj is DateTime dt)
                        thoiGianXep = dt;
                }

                var autoChanged = string.Equals(trangThaiTruoc, Body.StatusMoiTiepNhan, StringComparison.Ordinal)
                                  && string.Equals(trangThaiSau, Body.StatusDangLuuGiu, StringComparison.Ordinal);

                return new AssignStorageLocationResultDto
                {
                    MaHoSoThiThe = maHoSoThiThe,
                    MaViTri = location.MaViTri,
                    Khu = location.Khu,
                    Tu = location.Tu,
                    Ngan = location.Ngan,
                    SucChua = location.SucChua,
                    TrangThaiTruoc = trangThaiTruoc,
                    TrangThaiSau = trangThaiSau,
                    ThoiGianXep = thoiGianXep,
                    ThongBao = autoChanged
                        ? $"Đã phân vị trí [{location.Khu} - {location.Tu} - {location.Ngan}] cho hồ sơ #{maHoSoThiThe}. Trạng thái hồ sơ đã tự động chuyển sang 'Đang lưu giữ'."
                        : $"Đã phân vị trí [{location.Khu} - {location.Tu} - {location.Ngan}] cho hồ sơ #{maHoSoThiThe} thành công."
                };
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });


    public Task<List<StorageLocationStatusDto>> GetLocationStatusesAsync() =>
        WithDbAsync(async db =>
        {
            if (db.Database.IsRelational())
            {
                var list = new List<StorageLocationStatusDto>();
                var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                {
                    await conn.OpenAsync();
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT MaViTri, Khu, Tu, Ngan, SucChua,
                           ISNULL(DangChua, 0) AS DangChua,
                           ISNULL(ConTrong, SucChua) AS ConTrong,
                           ISNULL(TrangThaiViTri, N'Trong') AS TrangThaiViTri
                    FROM dbo.v_TinhTrangViTri
                    """;

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new StorageLocationStatusDto
                    {
                        MaViTri = reader.GetInt32(0),
                        Khu = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                        Tu = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        Ngan = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        SucChua = Convert.ToInt32(reader[4]),
                        DangChua = Convert.ToInt32(reader[5]),
                        ConTrong = Convert.ToInt32(reader[6]),
                        TrangThaiViTri = reader.IsDBNull(7) ? "Trong" : reader.GetString(7)
                    });
                }

                return list;
            }

            // Fallback cho môi trường In-Memory test
            var locations = await db.StorageLocations.AsNoTracking().ToListAsync();
            return locations.Select(x => new StorageLocationStatusDto
            {
                MaViTri = x.MaViTri,
                Khu = x.Khu,
                Tu = x.Tu,
                Ngan = x.Ngan,
                SucChua = x.SucChua,
                DangChua = 0,
                ConTrong = x.SucChua,
                TrangThaiViTri = "Trong"
            }).ToList();
        });

    public Task<List<StorageMapCompartmentDto>> GetCompartmentMapAsync() =>
        WithDbAsync(async db =>
        {
            var map = new Dictionary<int, StorageMapCompartmentDto>();
            if (!db.Database.IsRelational())
            {
                var locs = await db.StorageLocations.AsNoTracking().ToListAsync();
                return locs.Select(x => new StorageMapCompartmentDto
                {
                    MaViTri = x.MaViTri, Khu = x.Khu, Tu = x.Tu, Ngan = x.Ngan,
                    SucChua = x.SucChua, DangChua = 0, ConTrong = x.SucChua
                }).ToList();
            }

            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                SELECT s.MaViTri, s.Khu, s.Tu, s.Ngan, s.SucChua,
                       ISNULL(s.DangChua, 0), ISNULL(s.ConTrong, s.SucChua),
                       ISNULL(s.TrangThaiViTri, N'Trong'),
                       vt.MaHoSoThiThe, vt.ThoiGianXep
                FROM dbo.v_TinhTrangViTri s
                LEFT JOIN (SELECT v.MaViTri, v.MaHoSoThiThe, v.ThoiGianXep
                           FROM dbo.v_ViTriHienTai v
                           JOIN dbo.HoSoThiThe h ON h.MaHoSoThiThe = v.MaHoSoThiThe
                           WHERE h.TrangThai NOT IN (N'DaBanGiao', N'DongHoSo')) vt
                       ON vt.MaViTri = s.MaViTri
                ORDER BY s.Khu, s.Tu, s.Ngan
                """;
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var id = reader.GetInt32(0);
                if (!map.TryGetValue(id, out var item))
                {
                    item = new StorageMapCompartmentDto
                    {
                        MaViTri = id,
                        Khu = reader.GetString(1),
                        Tu = reader.GetString(2),
                        Ngan = reader.GetString(3),
                        SucChua = Convert.ToInt32(reader[4]),
                        DangChua = Convert.ToInt32(reader[5]),
                        ConTrong = Convert.ToInt32(reader[6]),
                        TrangThaiViTri = reader.GetString(7)
                    };
                    map[id] = item;
                }
                if (!reader.IsDBNull(8))
                {
                    item.ThiTheDangLuuGiu.Add(new StorageMapOccupantDto
                    {
                        MaHoSoThiThe = Convert.ToInt64(reader[8]),
                        ThoiGianTiepNhan = reader.GetDateTime(9)
                    });
                }
            }
            return map.Values.ToList();
        });

    public Task<StorageLocation?> GetCurrentLocationByBodyIdAsync(long maHoSoThiThe) =>
        WithDbAsync(async db =>
        {
            if (!db.Database.IsRelational())
                return null;

            return await db.StorageLocations
                .FromSqlInterpolated($"""
                    SELECT v.MaViTri, v.Khu, v.Tu, v.Ngan, v.SucChua
                    FROM dbo.v_ViTriHienTai vt
                    JOIN dbo.ViTriLuuTru v ON v.MaViTri = vt.MaViTri
                    WHERE vt.MaHoSoThiThe = {maHoSoThiThe}
                    """)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        });

    public Task MoveBodyToLocationAsync(
        long maHoSoThiThe,
        int maViTriMoi,
        long maTaiKhoan,
        string lyDoDiChuyen,
        StorageLocation? viTriCu,
        StorageLocation viTriMoi) =>
        WithDbAsync(async db =>
        {
            if (!db.Database.IsRelational())
                return;

            await using var tx = await db.Database.BeginTransactionAsync();
            try
            {
                // sp_XepViTri ghi thêm 1 dòng vào LichSuLuuTru;
                // view v_ViTriHienTai & v_TinhTrangViTri tự động chuyển sang ngăn mới và trả chỗ cho ngăn cũ.
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_XepViTri @MaHoSoThiThe = {maHoSoThiThe}, @MaViTri = {maViTriMoi}, @MaTaiKhoan = {maTaiKhoan}");

                var tuLabel = viTriCu == null
                    ? "Chưa xếp vị trí"
                    : $"{viTriCu.Khu}-{viTriCu.Tu}-{viTriCu.Ngan} (#{viTriCu.MaViTri})";
                var denLabel = $"{viTriMoi.Khu}-{viTriMoi.Tu}-{viTriMoi.Ngan} (#{viTriMoi.MaViTri})";
                var doiTuong = $"HoSoThiThe#{maHoSoThiThe}: {tuLabel} -> {denLabel} | LyDo: {lyDoDiChuyen}";
                if (doiTuong.Length > 255)
                    doiTuong = doiTuong[..255];

                const string hanhDong = "DieuChuyenViTri";
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"EXEC dbo.sp_GhiNhatKy @HanhDong = {hanhDong}, @DoiTuongTacDong = {doiTuong}, @MaTaiKhoan = {maTaiKhoan}");

                await tx.CommitAsync();
            }
            catch (SqlException ex)
            {
                // Trigger SQL có thể đã ROLLBACK giao dịch (zombie transaction) -> không để lỗi rollback che lỗi nghiệp vụ.
                try { await tx.RollbackAsync(); } catch (InvalidOperationException) { }
                throw TranslateSqlException(ex);
            }
        });

    private static Exception TranslateSqlException(SqlException ex) => ex.Number switch
    {
        50403 => new ForbiddenException(ex.Message, AuthorizationPolicies.ResourceStorage, AuthorizationPolicies.ActionUpdate),
        50404 => new KeyNotFoundException(ex.Message),
        50304 or 50305 or 50400 => new InvalidOperationException(ex.Message),
        _ => new InvalidOperationException(ex.Message, ex)
    };
}
