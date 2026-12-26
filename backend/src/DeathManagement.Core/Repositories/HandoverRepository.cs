using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Handover;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Repositories;

/// <summary>
/// Kho dữ liệu quản lý Phiếu bàn giao thi thể tương tác với bảng BanGiao, view v_CapDaXacDinh
/// và hai thủ tục sp_LapBanGiao, sp_BuocBanGiao (Task 7.10 — QLTT-76).
/// </summary>
public class HandoverRepository : IHandoverRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public HandoverRepository(ApplicationDbContext? db = null)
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

    private const string SelectHandoverSql = """
        SELECT bg.MaBanGiao,
               bg.ThoiGian,
               bg.DiaDiem,
               bg.TrangThai,
               bg.MaXacMinh,
               xm.TrangThai AS TrangThaiXacMinh,
               ds.MaHoSoThiThe,
               h.TrangThai AS TrangThaiThiThe,
               ds.MaHoSoMatTich,
               mt.HoTen AS HoTenNguoiMatTich,
               bg.MaNguoiThan,
               nt.HoTen AS HoTenNguoiThan,
               nt.QuanHe AS QuanHeNguoiThan,
               nt.SoDienThoai AS SoDienThoaiNguoiThan,
               bg.MaNguoiGiao,
               tk.HoTen AS HoTenNguoiGiao,
               tk.DonVi AS DonViNguoiGiao,
               vt.MaViTri AS MaViTriHienTai,
               CASE WHEN v.MaViTri IS NOT NULL THEN CONCAT(v.Khu, N' - ', v.Tu, N' - ', v.Ngan) ELSE NULL END AS ViTriLuuTruHienThi
        FROM dbo.BanGiao bg
        LEFT JOIN dbo.XacMinh xm           ON xm.MaXacMinh = bg.MaXacMinh
        LEFT JOIN dbo.DoiSanh ds           ON ds.MaDoiSanh = xm.MaDoiSanh
        LEFT JOIN dbo.HoSoThiThe h         ON h.MaHoSoThiThe = ds.MaHoSoThiThe
        LEFT JOIN dbo.HoSoNguoiMatTich mt  ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
        LEFT JOIN dbo.NguoiThan nt         ON nt.MaNguoiThan = bg.MaNguoiThan
        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON tk.MaTaiKhoan = bg.MaNguoiGiao
        LEFT JOIN dbo.v_ViTriHienTai vt    ON vt.MaHoSoThiThe = ds.MaHoSoThiThe
        LEFT JOIN dbo.ViTriLuuTru v        ON v.MaViTri = vt.MaViTri
        """;

    public Task<PagedResult<HandoverDto>> GetPagedListAsync(HandoverFilterRequest filter) =>
        WithDbAsync(async db =>
        {
            var pageIndex = filter.PageIndex > 0 ? filter.PageIndex : 1;
            var pageSize = filter.PageSize is > 0 and <= 100 ? filter.PageSize : 20;
            var cleanKeyword = string.IsNullOrWhiteSpace(filter.Keyword) ? null : filter.Keyword.Trim();
            var cleanStatus = string.IsNullOrWhiteSpace(filter.TrangThai) ? null : filter.TrangThai.Trim();

            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                const string whereClause = """
                    WHERE (@TrangThai IS NULL OR bg.TrangThai = @TrangThai)
                      AND (@MaXacMinh IS NULL OR bg.MaXacMinh = @MaXacMinh)
                      AND (@MaHoSoThiThe IS NULL OR ds.MaHoSoThiThe = @MaHoSoThiThe)
                      AND (@Keyword IS NULL
                           OR CAST(bg.MaBanGiao AS NVARCHAR(20)) LIKE N'%' + @Keyword + N'%'
                           OR bg.DiaDiem LIKE N'%' + @Keyword + N'%'
                           OR mt.HoTen LIKE N'%' + @Keyword + N'%'
                           OR nt.HoTen LIKE N'%' + @Keyword + N'%'
                           OR nt.SoDienThoai LIKE '%' + @Keyword + '%'
                           OR tk.HoTen LIKE N'%' + @Keyword + N'%')
                    """;

                int totalCount;
                using (var countCmd = conn.CreateCommand())
                {
                    countCmd.CommandText = $"""
                        SELECT COUNT(1)
                        FROM dbo.BanGiao bg
                        LEFT JOIN dbo.XacMinh xm           ON xm.MaXacMinh = bg.MaXacMinh
                        LEFT JOIN dbo.DoiSanh ds           ON ds.MaDoiSanh = xm.MaDoiSanh
                        LEFT JOIN dbo.HoSoNguoiMatTich mt  ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
                        LEFT JOIN dbo.NguoiThan nt         ON nt.MaNguoiThan = bg.MaNguoiThan
                        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON tk.MaTaiKhoan = bg.MaNguoiGiao
                        {whereClause}
                        """;
                    AddFilterParams(countCmd, cleanStatus, filter.MaXacMinh, filter.MaHoSoThiThe, cleanKeyword);
                    totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
                }

                var items = new List<HandoverDto>();
                using (var listCmd = conn.CreateCommand())
                {
                    listCmd.CommandText = $"""
                        {SelectHandoverSql}
                        {whereClause}
                        ORDER BY bg.ThoiGian DESC, bg.MaBanGiao DESC
                        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
                        """;
                    AddFilterParams(listCmd, cleanStatus, filter.MaXacMinh, filter.MaHoSoThiThe, cleanKeyword);
                    AddParam(listCmd, "@Offset", (pageIndex - 1) * pageSize);
                    AddParam(listCmd, "@PageSize", pageSize);

                    using var reader = await listCmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        items.Add(ReadHandoverDto(reader));
                    }
                }

                return new PagedResult<HandoverDto>
                {
                    Items = items,
                    TotalCount = totalCount,
                    PageIndex = pageIndex,
                    PageSize = pageSize
                };
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    public Task<HandoverDto?> GetByIdAsync(long maBanGiao) =>
        WithDbAsync(async db =>
        {
            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"""
                    {SelectHandoverSql}
                    WHERE bg.MaBanGiao = @MaBanGiao
                    """;
                AddParam(cmd, "@MaBanGiao", maBanGiao);

                using var reader = await cmd.ExecuteReaderAsync();
                return await reader.ReadAsync() ? ReadHandoverDto(reader) : null;
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    public Task<List<HandoverDto>> GetByBodyIdAsync(long maHoSoThiThe) =>
        WithDbAsync(async db =>
        {
            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = $"""
                    {SelectHandoverSql}
                    WHERE ds.MaHoSoThiThe = @MaHoSoThiThe
                    ORDER BY bg.ThoiGian DESC, bg.MaBanGiao DESC
                    """;
                AddParam(cmd, "@MaHoSoThiThe", maHoSoThiThe);

                var items = new List<HandoverDto>();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    items.Add(ReadHandoverDto(reader));
                }
                return items;
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    public Task<List<HandoverEligibleCaseDto>> GetEligibleCasesAsync() =>
        WithDbAsync(async db =>
        {
            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                var cases = new List<HandoverEligibleCaseDto>();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT c.MaXacMinh,
                               c.MaHoSoThiThe,
                               c.MaHoSoMatTich,
                               c.HoTenNguoiMatTich,
                               h.TrangThai AS TrangThaiThiThe,
                               c.ThoiGianDuyet,
                               CASE WHEN v.MaViTri IS NOT NULL THEN CONCAT(v.Khu, N' - ', v.Tu, N' - ', v.Ngan) ELSE NULL END AS ViTriLuuTruHienThi
                        FROM dbo.v_CapDaXacDinh c
                        JOIN dbo.HoSoThiThe h          ON h.MaHoSoThiThe = c.MaHoSoThiThe
                        LEFT JOIN dbo.v_ViTriHienTai vt ON vt.MaHoSoThiThe = c.MaHoSoThiThe
                        LEFT JOIN dbo.ViTriLuuTru v     ON v.MaViTri = vt.MaViTri
                        WHERE h.TrangThai = N'DaXacDinh'
                          AND NOT EXISTS (
                              SELECT 1
                              FROM dbo.BanGiao bg
                              WHERE bg.MaXacMinh = c.MaXacMinh
                                AND bg.TrangThai <> N'DaHuy'
                          )
                        ORDER BY c.ThoiGianDuyet DESC, c.MaXacMinh DESC
                        """;

                    using var reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        cases.Add(new HandoverEligibleCaseDto
                        {
                            MaXacMinh = reader.GetInt64(0),
                            MaHoSoThiThe = reader.GetInt64(1),
                            MaHoSoMatTich = reader.GetInt64(2),
                            HoTenNguoiMatTich = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            TrangThaiThiThe = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            ThoiGianDuyet = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                            ViTriLuuTruHienThi = reader.IsDBNull(6) ? null : reader.GetString(6)
                        });
                    }
                }

                if (cases.Count > 0)
                {
                    var missingIds = cases.Select(x => x.MaHoSoMatTich).Distinct().ToList();
                    var relativesByMissing = new Dictionary<long, List<HandoverRelativeDto>>();

                    using var relCmd = conn.CreateCommand();
                    var paramNames = new List<string>(missingIds.Count);
                    for (var i = 0; i < missingIds.Count; i++)
                    {
                        var pname = $"@mt{i}";
                        paramNames.Add(pname);
                        AddParam(relCmd, pname, missingIds[i]);
                    }

                    relCmd.CommandText = $"""
                        SELECT MaNguoiThan, HoTen, QuanHe, SoDienThoai, DiaChi, MaHoSoMatTich
                        FROM dbo.NguoiThan
                        WHERE MaHoSoMatTich IN ({string.Join(", ", paramNames)})
                        ORDER BY MaNguoiThan ASC
                        """;

                    using var reader = await relCmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        var rel = new HandoverRelativeDto
                        {
                            MaNguoiThan = reader.GetInt64(0),
                            HoTen = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                            QuanHe = reader.IsDBNull(2) ? null : reader.GetString(2),
                            SoDienThoai = reader.IsDBNull(3) ? null : reader.GetString(3),
                            DiaChi = reader.IsDBNull(4) ? null : reader.GetString(4),
                            MaHoSoMatTich = reader.GetInt64(5)
                        };

                        if (!relativesByMissing.TryGetValue(rel.MaHoSoMatTich, out var list))
                        {
                            list = new List<HandoverRelativeDto>();
                            relativesByMissing[rel.MaHoSoMatTich] = list;
                        }
                        list.Add(rel);
                    }

                    foreach (var item in cases)
                    {
                        if (relativesByMissing.TryGetValue(item.MaHoSoMatTich, out var list))
                            item.DanhSachNguoiThan = list;
                    }
                }

                return cases;
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    public Task<long> CreateAsync(CreateHandoverRequest request, long maTaiKhoan) =>
        WithDbAsync(async db =>
        {
            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "dbo.sp_LapBanGiao";
                cmd.CommandType = CommandType.StoredProcedure;

                AddParam(cmd, "@MaXacMinh", request.MaXacMinh);
                AddParam(cmd, "@MaNguoiThan", request.MaNguoiThan);
                AddParam(cmd, "@MaTaiKhoan", maTaiKhoan);
                AddParam(cmd, "@MaNguoiGiao", request.MaNguoiGiao);
                AddParam(cmd, "@DiaDiem", string.IsNullOrWhiteSpace(request.DiaDiem) ? null : request.DiaDiem.Trim());

                var pOut = new SqlParameter("@MaBanGiao", SqlDbType.BigInt)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(pOut);

                await cmd.ExecuteNonQueryAsync();
                return pOut.Value == DBNull.Value ? 0L : Convert.ToInt64(pOut.Value);
            }
            catch (SqlException ex)
            {
                throw TranslateSqlException(ex, "lập phiếu bàn giao");
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    public Task ExecuteStepAsync(long maBanGiao, string buoc, string? diaDiem, long maTaiKhoan) =>
        WithDbAsync(async db =>
        {
            var conn = db.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync();
            try
            {
                await using var tx = await conn.BeginTransactionAsync(IsolationLevel.ReadCommitted);
                try
                {
                    using (var lockCmd = conn.CreateCommand())
                    {
                        lockCmd.Transaction = tx;
                        lockCmd.CommandText = "SELECT TrangThai FROM dbo.BanGiao WITH (UPDLOCK, HOLDLOCK) WHERE MaBanGiao = @MaBanGiao";
                        AddParam(lockCmd, "@MaBanGiao", maBanGiao);
                        await lockCmd.ExecuteScalarAsync();
                    }

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "dbo.sp_BuocBanGiao";
                        cmd.CommandType = CommandType.StoredProcedure;

                        AddParam(cmd, "@MaBanGiao", maBanGiao);
                        AddParam(cmd, "@MaTaiKhoan", maTaiKhoan);
                        AddParam(cmd, "@Buoc", buoc);
                        AddParam(cmd, "@DiaDiem", string.IsNullOrWhiteSpace(diaDiem) ? null : diaDiem.Trim());

                        await cmd.ExecuteNonQueryAsync();
                    }

                    await tx.CommitAsync();
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            }
            catch (SqlException ex)
            {
                throw TranslateSqlException(ex, $"thực hiện bước '{buoc}' của phiếu bàn giao #{maBanGiao}");
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    private static Exception TranslateSqlException(SqlException ex, string contextAction) => ex.Number switch
    {
        50403 => new ForbiddenException(ex.Message),
        50404 => new KeyNotFoundException(ex.Message),
        50400 or 50302 or 50313 or 50314 or 50315 or 50316 => new InvalidOperationException(ex.Message),
        547 => new KeyNotFoundException($"Dữ liệu tham chiếu không tồn tại khi {contextAction} (kiểm tra Mã xác minh, Mã người thân, Mã người giao)."),
        1205 => new InvalidOperationException($"Phiếu bàn giao đang được xử lý đồng thời bởi thao tác khác. Vui lòng tải lại và thử lại."),
        _ => new InvalidOperationException($"Không thể {contextAction}: {ex.Message}", ex)
    };

    private static void AddFilterParams(
        System.Data.Common.DbCommand cmd,
        string? trangThai,
        long? maXacMinh,
        long? maHoSoThiThe,
        string? keyword)
    {
        AddParam(cmd, "@TrangThai", trangThai);
        AddParam(cmd, "@MaXacMinh", maXacMinh);
        AddParam(cmd, "@MaHoSoThiThe", maHoSoThiThe);
        AddParam(cmd, "@Keyword", keyword);
    }

    private static void AddParam(System.Data.Common.DbCommand cmd, string name, object? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value ?? DBNull.Value;
        cmd.Parameters.Add(p);
    }

    private static HandoverDto ReadHandoverDto(System.Data.Common.DbDataReader reader) => new()
    {
        MaBanGiao = reader.GetInt64(0),
        ThoiGian = reader.GetDateTime(1),
        DiaDiem = reader.IsDBNull(2) ? null : reader.GetString(2),
        TrangThai = reader.GetString(3),
        MaXacMinh = reader.GetInt64(4),
        TrangThaiXacMinh = reader.IsDBNull(5) ? null : reader.GetString(5),
        MaHoSoThiThe = reader.IsDBNull(6) ? null : reader.GetInt64(6),
        TrangThaiThiThe = reader.IsDBNull(7) ? null : reader.GetString(7),
        MaHoSoMatTich = reader.IsDBNull(8) ? null : reader.GetInt64(8),
        HoTenNguoiMatTich = reader.IsDBNull(9) ? null : reader.GetString(9),
        MaNguoiThan = reader.GetInt64(10),
        HoTenNguoiThan = reader.IsDBNull(11) ? null : reader.GetString(11),
        QuanHeNguoiThan = reader.IsDBNull(12) ? null : reader.GetString(12),
        SoDienThoaiNguoiThan = reader.IsDBNull(13) ? null : reader.GetString(13),
        MaNguoiGiao = reader.GetInt64(14),
        HoTenNguoiGiao = reader.IsDBNull(15) ? null : reader.GetString(15),
        DonViNguoiGiao = reader.IsDBNull(16) ? null : reader.GetString(16),
        MaViTriHienTai = reader.IsDBNull(17) ? null : reader.GetInt32(17),
        ViTriLuuTruHienThi = reader.IsDBNull(18) ? null : reader.GetString(18)
    };
}
