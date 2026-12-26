using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeathManagement.API.Repositories;

/// <summary>
/// Repository truy vấn lịch sử xác minh danh tính (Task 9.10 — XacMinh, PheDuyet, DoiSanh, NhatKyHeThong).
/// </summary>
public class VerificationRepository : IVerificationRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public VerificationRepository(ApplicationDbContext? db = null)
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

    private sealed class MatchPairRow
    {
        public long MaHoSoThiThe { get; set; }
        public long MaHoSoMatTich { get; set; }
        public string TrangThai { get; set; } = string.Empty;
    }

    public Task<VerificationDto?> GetByIdAsync(long maXacMinh) =>
        WithDbAsync(async db =>
        {
            var conn = db.Database.GetDbConnection();
            var shouldClose = conn.State != ConnectionState.Open;
            if (shouldClose) await conn.OpenAsync();

            try
            {
                await using var cmd = conn.CreateCommand();
                cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
                cmd.CommandText = """
                    SELECT
                        xm.MaXacMinh,
                        xm.MaDoiSanh,
                        ds.MaHoSoThiThe,
                        ds.MaHoSoMatTich,
                        mt.HoTen AS HoTenNguoiMatTich,
                        ds.DiemDoiSanh,
                        ds.MucDoPhuHop,
                        xm.PhuongPhap,
                        xm.ThoiGian,
                        xm.TrangThai,
                        xm.KetQua,
                        xm.NhanXet,
                        xm.MucDoChacChan,
                        xm.BangChung,
                        xm.MaTaiKhoanThucHien,
                        tkTH.HoTen AS HoTenThucHien,
                        tkTH.TenDangNhap AS TenDangNhapThucHien,
                        pd.MaPheDuyet,
                        pd.TrangThai AS TrangThaiPheDuyet,
                        pd.YKien AS YKienPheDuyet,
                        pd.ThoiGian AS ThoiGianPheDuyet,
                        pd.MaNguoiDuyet,
                        tkD.HoTen AS HoTenNguoiDuyet,
                        tkD.TenDangNhap AS TenDangNhapNguoiDuyet
                    FROM dbo.XacMinh xm
                    INNER JOIN dbo.DoiSanh ds ON ds.MaDoiSanh = xm.MaDoiSanh
                    INNER JOIN dbo.HoSoNguoiMatTich mt ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
                    INNER JOIN dbo.TaiKhoanNguoiDung tkTH ON tkTH.MaTaiKhoan = xm.MaTaiKhoanThucHien
                    LEFT JOIN dbo.PheDuyet pd ON pd.MaXacMinh = xm.MaXacMinh
                    LEFT JOIN dbo.TaiKhoanNguoiDung tkD ON tkD.MaTaiKhoan = pd.MaNguoiDuyet
                    WHERE xm.MaXacMinh = @MaXacMinh;
                    """;
                AddParam(cmd, "@MaXacMinh", maXacMinh);

                await using var reader = await cmd.ExecuteReaderAsync();
                if (!await reader.ReadAsync()) return null;

                var hoTenTH = reader.IsDBNull(15) ? null : reader.GetString(15);
                var userTH = reader.IsDBNull(16) ? null : reader.GetString(16);
                var maTH = reader.GetInt64(14);
                var maDuyet = reader.IsDBNull(21) ? (long?)null : reader.GetInt64(21);
                var hoTenD = reader.IsDBNull(22) ? null : reader.GetString(22);
                var userD = reader.IsDBNull(23) ? null : reader.GetString(23);

                return new VerificationDto
                {
                    MaXacMinh          = reader.GetInt64(0),
                    MaDoiSanh          = reader.GetInt64(1),
                    MaHoSoThiThe       = reader.GetInt64(2),
                    MaHoSoMatTich      = reader.GetInt64(3),
                    HoTenNguoiMatTich  = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    DiemDoiSanh        = reader.IsDBNull(5) ? null : reader.GetDecimal(5),
                    MucDoPhuHop        = reader.IsDBNull(6) ? null : reader.GetString(6),
                    PhuongPhap         = reader.IsDBNull(7) ? null : reader.GetString(7),
                    ThoiGian           = reader.GetDateTime(8),
                    TrangThai          = reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                    KetQua             = reader.IsDBNull(10) ? null : reader.GetString(10),
                    NhanXet            = reader.IsDBNull(11) ? null : reader.GetString(11),
                    MucDoChacChan      = reader.IsDBNull(12) ? null : reader.GetDecimal(12),
                    BangChung          = reader.IsDBNull(13) ? null : reader.GetString(13),
                    MaTaiKhoanThucHien = maTH,
                    NguoiThucHien      = FormatUserLabel(hoTenTH, userTH, maTH),
                    MaPheDuyet         = reader.IsDBNull(17) ? null : reader.GetInt64(17),
                    TrangThaiPheDuyet  = reader.IsDBNull(18) ? null : reader.GetString(18),
                    YKienPheDuyet      = reader.IsDBNull(19) ? null : reader.GetString(19),
                    ThoiGianPheDuyet   = reader.IsDBNull(20) ? null : reader.GetDateTime(20),
                    MaNguoiDuyet       = maDuyet,
                    NguoiDuyet         = maDuyet.HasValue ? FormatUserLabel(hoTenD, userD, maDuyet.Value) : null
                };
            }
            finally
            {
                if (shouldClose && conn.State == ConnectionState.Open)
                    await conn.CloseAsync();
            }
        });

    public Task<(long MaHoSoThiThe, long MaHoSoMatTich, string TrangThai)?> GetMatchPairAsync(long maDoiSanh) =>
        WithDbAsync(async db =>
        {
            var row = (await db.Database.SqlQuery<MatchPairRow>($"""
                SELECT MaHoSoThiThe, MaHoSoMatTich, TrangThai
                FROM dbo.DoiSanh
                WHERE MaDoiSanh = {maDoiSanh}
                """).ToListAsync()).FirstOrDefault();

            return row == null
                ? ((long, long, string)?)null
                : (row.MaHoSoThiThe, row.MaHoSoMatTich, row.TrangThai);
        });

    public Task<long> CreateVerificationAsync(long maDoiSanh, long maTaiKhoan, string? phuongPhap) =>
        WithDbAsync(async db =>
        {
            var output = new SqlParameter("@MaXacMinh", SqlDbType.BigInt)
            {
                Direction = ParameterDirection.Output
            };

            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_TaoXacMinh
                    @MaDoiSanh = {maDoiSanh},
                    @MaTaiKhoan = {maTaiKhoan},
                    @PhuongPhap = {phuongPhap},
                    @MaXacMinh = {output} OUT
                """);

            return Convert.ToInt64(output.Value);
        });

    public Task ConcludeVerificationAsync(
        long maXacMinh,
        long maTaiKhoan,
        string ketLuan,
        string? nhanXet,
        decimal? mucDoChacChan,
        string? bangChung) =>
        WithDbAsync(db =>
            db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_KetLuanXacMinh
                    @MaXacMinh = {maXacMinh},
                    @MaTaiKhoan = {maTaiKhoan},
                    @KetLuan = {ketLuan},
                    @NhanXet = {nhanXet},
                    @MucDoChacChan = {mucDoChacChan},
                    @BangChung = {bangChung}
                """));

    public Task ApproveVerificationAsync(long maXacMinh, long maNguoiDuyet, string quyetDinh, string? yKien) =>
        WithDbAsync(async db =>
        {
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_DuyetKetLuan
                    @MaXacMinh = {maXacMinh},
                    @MaNguoiDuyet = {maNguoiDuyet},
                    @QuyetDinh = {quyetDinh},
                    @YKien = {yKien}
                """);

            if (string.Equals(quyetDinh, "Duyet", StringComparison.OrdinalIgnoreCase))
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    UPDATE cd
                       SET cd.TrangThai = N'DaMat'
                    FROM HoSoCongDan cd
                    JOIN HoSoNguoiMatTich mt ON mt.HoTen = cd.HoTen AND mt.NgaySinh = cd.NgaySinh
                    JOIN DoiSanh ds ON ds.MaHoSoMatTich = mt.MaHoSoMatTich
                    JOIN XacMinh xm ON xm.MaDoiSanh = ds.MaDoiSanh
                    WHERE xm.MaXacMinh = {maXacMinh}
                      AND xm.KetQua = N'Khop'
                      AND cd.NgaySinh IS NOT NULL;
                    """);
            }
        });

    public Task<VerificationHistoryDto> GetVerificationHistoryAsync(
        long? maHoSoThiThe = null,
        long? maHoSoMatTich = null) => WithDbAsync(async db =>
    {
        var result = new VerificationHistoryDto
        {
            MaHoSoThiThe = maHoSoThiThe,
            MaHoSoMatTich = maHoSoMatTich
        };

        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();

        try
        {
            // 1. Truy vấn các phiên xác minh kèm cặp đối sánh và kết quả phê duyệt
            await using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
                cmd.CommandText = """
                    SELECT
                        xm.MaXacMinh,
                        xm.PhuongPhap,
                        xm.ThoiGian AS ThoiGianXacMinh,
                        xm.TrangThai AS TrangThaiXacMinh,
                        xm.KetQua,
                        xm.NhanXet,
                        xm.MucDoChacChan,
                        xm.BangChung,
                        xm.MaTaiKhoanThucHien,
                        tkTH.HoTen AS HoTenThucHien,
                        tkTH.TenDangNhap AS TenDangNhapThucHien,
                        ds.MaDoiSanh,
                        ds.MaHoSoThiThe,
                        ds.MaHoSoMatTich,
                        mt.HoTen AS HoTenNguoiMatTich,
                        ds.DiemDoiSanh,
                        ds.MucDoPhuHop,
                        ds.TrangThai AS TrangThaiDoiSanh,
                        ds.TieuChi AS TieuChiDoiSanh,
                        ds.ThoiGianYeuCau AS ThoiGianDoiSanh,
                        tkYC.HoTen AS NguoiYeuCauDoiSanh,
                        pd.MaPheDuyet,
                        pd.ThoiGian AS ThoiGianPheDuyet,
                        pd.TrangThai AS TrangThaiPheDuyet,
                        pd.YKien AS YKienPheDuyet,
                        pd.MaNguoiDuyet,
                        tkD.HoTen AS HoTenNguoiDuyet,
                        tkD.TenDangNhap AS TenDangNhapNguoiDuyet
                    FROM dbo.XacMinh xm
                    INNER JOIN dbo.DoiSanh ds ON ds.MaDoiSanh = xm.MaDoiSanh
                    INNER JOIN dbo.HoSoNguoiMatTich mt ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
                    INNER JOIN dbo.TaiKhoanNguoiDung tkTH ON tkTH.MaTaiKhoan = xm.MaTaiKhoanThucHien
                    LEFT JOIN dbo.TaiKhoanNguoiDung tkYC ON tkYC.MaTaiKhoan = ds.MaTaiKhoanYeuCau
                    LEFT JOIN dbo.PheDuyet pd ON pd.MaXacMinh = xm.MaXacMinh
                    LEFT JOIN dbo.TaiKhoanNguoiDung tkD ON tkD.MaTaiKhoan = pd.MaNguoiDuyet
                    WHERE (@MaHoSoThiThe IS NULL OR ds.MaHoSoThiThe = @MaHoSoThiThe)
                      AND (@MaHoSoMatTich IS NULL OR ds.MaHoSoMatTich = @MaHoSoMatTich)
                    ORDER BY xm.ThoiGian DESC, xm.MaXacMinh DESC;
                    """;

                AddNullableParam(cmd, "@MaHoSoThiThe", maHoSoThiThe);
                AddNullableParam(cmd, "@MaHoSoMatTich", maHoSoMatTich);

                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var hoTenTH = reader.IsDBNull(9) ? string.Empty : reader.GetString(9);
                    var userTH = reader.IsDBNull(10) ? null : reader.GetString(10);
                    var hoTenDuyet = reader.IsDBNull(26) ? null : reader.GetString(26);
                    var userDuyet = reader.IsDBNull(27) ? null : reader.GetString(27);

                    result.PhienXacMinh.Add(new VerificationHistoryItemDto
                    {
                        MaXacMinh          = reader.GetInt64(0),
                        PhuongPhap         = reader.IsDBNull(1) ? null : reader.GetString(1),
                        ThoiGianXacMinh    = reader.GetDateTime(2),
                        TrangThaiXacMinh   = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        KetQua             = reader.IsDBNull(4) ? null : reader.GetString(4),
                        NhanXet            = reader.IsDBNull(5) ? null : reader.GetString(5),
                        MucDoChacChan      = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                        BangChung          = reader.IsDBNull(7) ? null : reader.GetString(7),
                        MaTaiKhoanThucHien = reader.GetInt64(8),
                        NguoiThucHien      = FormatUserLabel(hoTenTH, userTH, reader.GetInt64(8)),
                        MaDoiSanh          = reader.GetInt64(11),
                        MaHoSoThiThe       = reader.GetInt64(12),
                        MaHoSoMatTich      = reader.GetInt64(13),
                        HoTenNguoiMatTich  = reader.IsDBNull(14) ? string.Empty : reader.GetString(14),
                        DiemDoiSanh        = reader.IsDBNull(15) ? null : reader.GetDecimal(15),
                        MucDoPhuHop        = reader.IsDBNull(16) ? null : reader.GetString(16),
                        TrangThaiDoiSanh   = reader.IsDBNull(17) ? string.Empty : reader.GetString(17),
                        TieuChiDoiSanh     = reader.IsDBNull(18) ? null : reader.GetString(18),
                        ThoiGianDoiSanh    = reader.GetDateTime(19),
                        NguoiYeuCauDoiSanh = reader.IsDBNull(20) ? null : reader.GetString(20),
                        MaPheDuyet         = reader.IsDBNull(21) ? null : reader.GetInt64(21),
                        ThoiGianPheDuyet   = reader.IsDBNull(22) ? null : reader.GetDateTime(22),
                        TrangThaiPheDuyet  = reader.IsDBNull(23) ? null : reader.GetString(23),
                        YKienPheDuyet      = reader.IsDBNull(24) ? null : reader.GetString(24),
                        MaNguoiDuyet       = reader.IsDBNull(25) ? null : reader.GetInt64(25),
                        NguoiDuyet         = reader.IsDBNull(25)
                            ? null
                            : FormatUserLabel(hoTenDuyet, userDuyet, reader.GetInt64(25))
                    });
                }
            }

            // 2. Truy vấn nhật ký hệ thống (NhatKyHeThong) gắn với các XacMinh / PheDuyet / DoiSanh liên quan
            var prefixes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in result.PhienXacMinh)
            {
                prefixes.Add($"XacMinh#{item.MaXacMinh}");
                prefixes.Add($"DoiSanh#{item.MaDoiSanh}");
                if (item.MaPheDuyet.HasValue)
                    prefixes.Add($"PheDuyet#{item.MaPheDuyet.Value}");
            }

            var hasFilter = maHoSoThiThe.HasValue || maHoSoMatTich.HasValue;
            if (!hasFilter || prefixes.Count > 0)
            {
                await using var logCmd = conn.CreateCommand();
                logCmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();

                if (!hasFilter)
                {
                    logCmd.CommandText = """
                        SELECT TOP 100
                            nk.MaNhatKy,
                            nk.ThoiGian,
                            nk.HanhDong,
                            nk.DoiTuongTacDong,
                            nk.MaTaiKhoan,
                            tk.HoTen,
                            tk.TenDangNhap
                        FROM dbo.NhatKyHeThong nk
                        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON tk.MaTaiKhoan = nk.MaTaiKhoan
                        WHERE nk.DoiTuongTacDong LIKE N'XacMinh#%'
                           OR nk.DoiTuongTacDong LIKE N'PheDuyet#%'
                           OR nk.DoiTuongTacDong LIKE N'DoiSanh#%'
                        ORDER BY nk.ThoiGian DESC, nk.MaNhatKy DESC;
                        """;
                }
                else
                {
                    var clauses = new List<string>();
                    int idx = 0;
                    foreach (var prefix in prefixes)
                    {
                        var pExact = $"@p{idx}";
                        var pLike = $"@pl{idx}";
                        clauses.Add($"(nk.DoiTuongTacDong = {pExact} OR nk.DoiTuongTacDong LIKE {pLike})");
                        AddParam(logCmd, pExact, prefix);
                        AddParam(logCmd, pLike, $"{prefix} %");
                        idx++;
                    }

                    logCmd.CommandText = $"""
                        SELECT TOP 200
                            nk.MaNhatKy,
                            nk.ThoiGian,
                            nk.HanhDong,
                            nk.DoiTuongTacDong,
                            nk.MaTaiKhoan,
                            tk.HoTen,
                            tk.TenDangNhap
                        FROM dbo.NhatKyHeThong nk
                        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON tk.MaTaiKhoan = nk.MaTaiKhoan
                        WHERE {string.Join(" OR ", clauses)}
                        ORDER BY nk.ThoiGian DESC, nk.MaNhatKy DESC;
                        """;
                }

                await using var logReader = await logCmd.ExecuteReaderAsync();
                while (await logReader.ReadAsync())
                {
                    var maTk = logReader.IsDBNull(4) ? (long?)null : logReader.GetInt64(4);
                    var hoTen = logReader.IsDBNull(5) ? null : logReader.GetString(5);
                    var tenDn = logReader.IsDBNull(6) ? null : logReader.GetString(6);

                    result.NhatKyLienQuan.Add(new VerificationAuditEntryDto
                    {
                        MaNhatKy        = logReader.GetInt64(0),
                        ThoiGian        = logReader.GetDateTime(1),
                        HanhDong        = logReader.IsDBNull(2) ? string.Empty : logReader.GetString(2),
                        DoiTuongTacDong = logReader.IsDBNull(3) ? string.Empty : logReader.GetString(3),
                        MaTaiKhoan      = maTk,
                        NguoiThaoTac    = maTk.HasValue
                            ? FormatUserLabel(hoTen, tenDn, maTk.Value)
                            : "Hệ thống"
                    });
                }
            }
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open)
                await conn.CloseAsync();
        }

        return result;
    });

    private static string FormatUserLabel(string? hoTen, string? tenDangNhap, long maTaiKhoan)
    {
        if (!string.IsNullOrWhiteSpace(hoTen))
            return !string.IsNullOrWhiteSpace(tenDangNhap) ? $"{hoTen} ({tenDangNhap})" : hoTen;
        return $"Tài khoản #{maTaiKhoan}";
    }

    private static void AddParam(IDbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }

    private static void AddNullableParam(IDbCommand cmd, string name, long? value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.DbType = DbType.Int64;
        p.Value = value.HasValue ? value.Value : DBNull.Value;
        cmd.Parameters.Add(p);
    }
}
