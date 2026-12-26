using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Audit;
using DeathManagement.API.DTOs.User;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Repositories;

/// <summary>
/// Repository truy vấn NhatKyHeThong và LichSuDangNhap hỗ trợ lọc đa tiêu chí và phân trang (Task 11.1 / QLTT-111).
/// </summary>
public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public AuditLogRepository(ApplicationDbContext? db = null)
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

    public Task<PagedResult<AuditLogDto>> GetAuditLogsAsync(AuditLogFilterRequest filter) =>
        WithDbAsync(async db =>
        {
            var pageIndex = filter.PageIndex > 0 ? filter.PageIndex : 1;
            var pageSize = filter.PageSize is >= 1 and <= 100 ? filter.PageSize : 20;

            var q = BuildAuditLogQuery(db, filter);

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderByDescending(x => x.ThoiGian)
                .ThenByDescending(x => x.MaNhatKy)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AuditLogDto
                {
                    MaNhatKy = x.MaNhatKy,
                    HanhDong = x.HanhDong,
                    ThoiGian = x.ThoiGian,
                    DoiTuongTacDong = x.DoiTuongTacDong,
                    MaTaiKhoan = x.MaTaiKhoan,
                    TenDangNhap = x.TaiKhoan != null ? x.TaiKhoan.TenDangNhap : null,
                    HoTenNguoiThucHien = x.TaiKhoan != null ? x.TaiKhoan.HoTen : null,
                    VaiTro = x.TaiKhoan != null && x.TaiKhoan.Role != null ? x.TaiKhoan.Role.TenVaiTro : null
                })
                .ToListAsync();

            return new PagedResult<AuditLogDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        });

    public Task<PagedResult<LoginHistoryDto>> GetLoginHistoryAsync(LoginHistoryFilterRequest filter) =>
        WithDbAsync(async db =>
        {
            var pageIndex = filter.PageIndex > 0 ? filter.PageIndex : 1;
            var pageSize = filter.PageSize is >= 1 and <= 100 ? filter.PageSize : 20;

            var q = BuildLoginHistoryQuery(db, filter);

            var totalCount = await q.CountAsync();
            var items = await q
                .OrderByDescending(x => x.ThoiGian)
                .ThenByDescending(x => x.MaLichSu)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new LoginHistoryDto
                {
                    MaLichSu = x.MaLichSu,
                    TenDangNhap = x.TenDangNhap,
                    MaTaiKhoan = x.MaTaiKhoan,
                    HoTen = x.TaiKhoan != null ? x.TaiKhoan.HoTen : null,
                    ThoiGian = x.ThoiGian,
                    DiaChiIP = x.DiaChiIP,
                    UserAgent = x.UserAgent,
                    ThanhCong = x.ThanhCong,
                    LyDoThatBai = x.LyDoThatBai
                })
                .ToListAsync();

            return new PagedResult<LoginHistoryDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        });

    public Task<AuditLogFilterOptionsDto> GetFilterOptionsAsync() =>
        WithDbAsync(async db =>
        {
            var actors = await db.Users.AsNoTracking()
                .OrderBy(u => u.HoTen)
                .Select(u => new AuditActorOptionDto
                {
                    MaTaiKhoan = u.MaTaiKhoan,
                    TenDangNhap = u.TenDangNhap,
                    HoTen = u.HoTen,
                    VaiTro = u.Role != null ? u.Role.TenVaiTro : null
                })
                .ToListAsync();

            var dbActions = await db.AuditLogs.AsNoTracking()
                .Select(x => x.HanhDong)
                .Distinct()
                .ToListAsync();

            var actions = AuditLog.StandardActions
                .Concat(dbActions)
                .Where(a => !string.IsNullOrWhiteSpace(a))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(a => a, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return new AuditLogFilterOptionsDto
            {
                Actors = actors,
                Actions = actions
            };
        });

    public static IQueryable<AuditLog> BuildAuditLogQuery(ApplicationDbContext db, AuditLogFilterRequest filter)
    {
        var q = db.AuditLogs.AsNoTracking().AsQueryable();

        if (filter.MaTaiKhoan.HasValue && filter.MaTaiKhoan.Value > 0)
            q = q.Where(x => x.MaTaiKhoan == filter.MaTaiKhoan.Value);

        if (!string.IsNullOrWhiteSpace(filter.HanhDong))
        {
            var action = filter.HanhDong.Trim();
            q = q.Where(x => x.HanhDong.Contains(action));
        }

        if (!string.IsNullOrWhiteSpace(filter.DoiTuongTacDong))
        {
            var target = filter.DoiTuongTacDong.Trim();
            q = q.Where(x => x.DoiTuongTacDong != null && x.DoiTuongTacDong.Contains(target));
        }

        if (filter.TuNgay.HasValue)
            q = q.Where(x => x.ThoiGian >= filter.TuNgay.Value);

        if (filter.DenNgay.HasValue)
        {
            var den = filter.DenNgay.Value;
            if (den.TimeOfDay == TimeSpan.Zero)
            {
                var endExclusive = den.Date.AddDays(1);
                q = q.Where(x => x.ThoiGian < endExclusive);
            }
            else
            {
                q = q.Where(x => x.ThoiGian <= den);
            }
        }

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var kw = filter.Keyword.Trim();
            q = q.Where(x =>
                x.HanhDong.Contains(kw)
                || (x.DoiTuongTacDong != null && x.DoiTuongTacDong.Contains(kw))
                || (x.TaiKhoan != null && (x.TaiKhoan.HoTen.Contains(kw) || x.TaiKhoan.TenDangNhap.Contains(kw))));
        }

        return q;
    }

    public static IQueryable<LoginHistory> BuildLoginHistoryQuery(ApplicationDbContext db, LoginHistoryFilterRequest filter)
    {
        var q = db.LoginHistories.AsNoTracking().AsQueryable();

        if (filter.MaTaiKhoan.HasValue && filter.MaTaiKhoan.Value > 0)
            q = q.Where(x => x.MaTaiKhoan == filter.MaTaiKhoan.Value);

        if (!string.IsNullOrWhiteSpace(filter.TenDangNhap))
        {
            var username = filter.TenDangNhap.Trim();
            q = q.Where(x => x.TenDangNhap.Contains(username));
        }

        if (filter.ThanhCong.HasValue)
            q = q.Where(x => x.ThanhCong == filter.ThanhCong.Value);

        if (filter.TuNgay.HasValue)
            q = q.Where(x => x.ThoiGian >= filter.TuNgay.Value);

        if (filter.DenNgay.HasValue)
        {
            var den = filter.DenNgay.Value;
            if (den.TimeOfDay == TimeSpan.Zero)
            {
                var endExclusive = den.Date.AddDays(1);
                q = q.Where(x => x.ThoiGian < endExclusive);
            }
            else
            {
                q = q.Where(x => x.ThoiGian <= den);
            }
        }

        return q;
    }

    public Task<CaseTimelineResponseDto> GetCaseHistoryTimelineAsync(long? maHoSoThiThe, long? maTinBao) =>
        WithDbAsync(async db =>
        {
            var result = new CaseTimelineResponseDto
            {
                MaHoSoThiThe = maHoSoThiThe,
                MaTinBao = maTinBao
            };

            var conn = db.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open)
                await conn.OpenAsync();

            // 1. Resolve liên kết giữa HoSoThiThe <-> TinBao
            if (maHoSoThiThe.HasValue && !maTinBao.HasValue)
            {
                using var cmdLink = conn.CreateCommand();
                cmdLink.CommandText = "SELECT MaTinBao, TrangThai FROM dbo.HoSoThiThe WHERE MaHoSoThiThe = @id";
                AddDbParam(cmdLink, "@id", maHoSoThiThe.Value);
                using var r = await cmdLink.ExecuteReaderAsync();
                if (await r.ReadAsync())
                {
                    if (!r.IsDBNull(0)) result.MaTinBao = Convert.ToInt64(r.GetValue(0));
                    result.TrangThaiHienTai = r.GetString(1);
                }
            }
            else if (!maHoSoThiThe.HasValue && maTinBao.HasValue)
            {
                using var cmdLink = conn.CreateCommand();
                cmdLink.CommandText = "SELECT TOP (1) MaHoSoThiThe, TrangThai FROM dbo.HoSoThiThe WHERE MaTinBao = @id ORDER BY MaHoSoThiThe DESC";
                AddDbParam(cmdLink, "@id", maTinBao.Value);
                using var r = await cmdLink.ExecuteReaderAsync();
                if (await r.ReadAsync())
                {
                    result.MaHoSoThiThe = Convert.ToInt64(r.GetValue(0));
                    result.TrangThaiHienTai = r.GetString(1);
                }
            }

            var events = new List<CaseTimelineEventDto>();
            var resolvedBodyId = result.MaHoSoThiThe;
            var resolvedIncidentId = result.MaTinBao;

            // 2. Sự kiện Tin báo (TinBao)
            if (resolvedIncidentId.HasValue)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT tb.MaTin, tb.TieuDe, tb.TrangThai, tb.NgayTiepNhan, tb.NgayCapNhat, tb.DiaDiem,
                           ISNULL(NULLIF(tb.HoTenNguoiBao, N''), ISNULL(tk.HoTen, N'Người báo')) AS NguoiBao
                    FROM dbo.TinBao tb
                    LEFT JOIN dbo.TaiKhoanNguoiDung tk ON tb.MaTaiKhoanTiepNhan = tk.MaTaiKhoan
                    WHERE tb.MaTinBao = @id
                    """;
                AddDbParam(cmd, "@id", resolvedIncidentId.Value);
                using var r = await cmd.ExecuteReaderAsync();
                if (await r.ReadAsync())
                {
                    var maTin = r.GetString(0);
                    result.MaTin = maTin;
                    if (string.IsNullOrEmpty(result.TrangThaiHienTai))
                        result.TrangThaiHienTai = r.GetString(2);

                    var ngayTiepNhan = r.GetDateTime(3);
                    var ngayCapNhat = r.GetDateTime(4);

                    events.Add(new CaseTimelineEventDto
                    {
                        ThoiGian = ngayTiepNhan,
                        GiaiDoan = "TinBao",
                        TieuDe = $"Tiếp nhận tin báo {maTin}",
                        MoTa = $"{r.GetString(1)} · Địa điểm: {(r.IsDBNull(5) ? "Chưa rõ" : r.GetString(5))}",
                        TrangThai = "MoiTiepNhan",
                        NguoiThucHien = r.GetString(6),
                        DoiTuong = $"TinBao#{resolvedIncidentId.Value}",
                        MauSac = "#0284c7"
                    });

                    if (ngayCapNhat > ngayTiepNhan.AddSeconds(1))
                    {
                        events.Add(new CaseTimelineEventDto
                        {
                            ThoiGian = ngayCapNhat,
                            GiaiDoan = "TinBao",
                            TieuDe = $"Cập nhật xử lý tin báo {maTin}",
                            MoTa = $"Trạng thái hiện tại của tin báo: {r.GetString(2)}.",
                            TrangThai = r.GetString(2),
                            NguoiThucHien = "Cán bộ xử lý",
                            DoiTuong = $"TinBao#{resolvedIncidentId.Value}",
                            MauSac = "#0369a1"
                        });
                    }
                }
            }

            // 3. Sự kiện Hồ sơ thi thể, Lưu trữ, Đối sánh, Xác minh, Phê duyệt, Bàn giao
            var verificationIds = new List<long>();
            var handoverIds = new List<long>();

            if (resolvedBodyId.HasValue)
            {
                // 3a. HoSoThiThe
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT ThoiGianPhatHien, ISNULL(DiaDiem, N'Chưa rõ'), TrangThai, ISNULL(GioiTinh, N'Chưa rõ')
                        FROM dbo.HoSoThiThe WHERE MaHoSoThiThe = @id
                        """;
                    AddDbParam(cmd, "@id", resolvedBodyId.Value);
                    using var r = await cmd.ExecuteReaderAsync();
                    if (await r.ReadAsync())
                    {
                        result.TrangThaiHienTai = r.GetString(2);
                        events.Add(new CaseTimelineEventDto
                        {
                            ThoiGian = r.GetDateTime(0),
                            GiaiDoan = "HoSoThiThe",
                            TieuDe = $"Phát hiện & lập hồ sơ thi thể #{resolvedBodyId.Value}",
                            MoTa = $"Địa điểm: {r.GetString(1)} · Giới tính: {r.GetString(3)}",
                            TrangThai = r.GetString(2),
                            DoiTuong = $"HoSoThiThe#{resolvedBodyId.Value}",
                            MauSac = "#0f2b4d"
                        });
                    }
                }

                // 3b. LichSuLuuTru + ViTriLuuTru
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT ls.ThoiGian, v.Khu, v.Tu, v.Ngan
                        FROM dbo.LichSuLuuTru ls
                        INNER JOIN dbo.ViTriLuuTru v ON ls.MaViTri = v.MaViTri
                        WHERE ls.MaHoSoThiThe = @id
                        ORDER BY ls.ThoiGian ASC
                        """;
                    AddDbParam(cmd, "@id", resolvedBodyId.Value);
                    using var r = await cmd.ExecuteReaderAsync();
                    while (await r.ReadAsync())
                    {
                        events.Add(new CaseTimelineEventDto
                        {
                            ThoiGian = r.GetDateTime(0),
                            GiaiDoan = "LuuTru",
                            TieuDe = $"Xếp / điều chuyển ngăn lưu trữ: {r.GetString(1)} - {r.GetString(2)} - {r.GetString(3)}",
                            MoTa = $"Thi thể #{resolvedBodyId.Value} được đưa vào vị trí {r.GetString(1)} / {r.GetString(2)} / {r.GetString(3)}.",
                            TrangThai = "DangLuuGiu",
                            NguoiThucHien = "Quản lý kho lưu trữ",
                            DoiTuong = $"HoSoThiThe#{resolvedBodyId.Value}",
                            MauSac = "#0d9488"
                        });
                    }
                }

                // 3c. DoiSanh
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT ds.MaDoiSanh, ds.ThoiGianYeuCau, ds.DiemDoiSanh, ds.MucDoPhuHop, ds.TrangThai,
                               m.MaHoSoMatTich, m.HoTen, ISNULL(tk.HoTen, N'Hệ thống')
                        FROM dbo.DoiSanh ds
                        INNER JOIN dbo.HoSoNguoiMatTich m ON ds.MaHoSoMatTich = m.MaHoSoMatTich
                        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON ds.MaTaiKhoanYeuCau = tk.MaTaiKhoan
                        WHERE ds.MaHoSoThiThe = @id
                        ORDER BY ds.ThoiGianYeuCau ASC
                        """;
                    AddDbParam(cmd, "@id", resolvedBodyId.Value);
                    using var r = await cmd.ExecuteReaderAsync();
                    while (await r.ReadAsync())
                    {
                        var score = r.IsDBNull(2) ? "—" : $"{r.GetDecimal(2):0.#}%";
                        events.Add(new CaseTimelineEventDto
                        {
                            ThoiGian = r.GetDateTime(1),
                            GiaiDoan = "DoiSanh",
                            TieuDe = $"Đối sánh với hồ sơ mất tích #{r.GetInt64(5)} ({r.GetString(6)})",
                            MoTa = $"Điểm tương đồng: {score} · Mức độ: {(r.IsDBNull(3) ? "—" : r.GetString(3))}",
                            TrangThai = r.GetString(4),
                            NguoiThucHien = r.GetString(7),
                            DoiTuong = $"DoiSanh#{r.GetInt64(0)}",
                            MauSac = "#7c3aed"
                        });
                    }
                }

                // 3d. XacMinh + PheDuyet
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT xm.MaXacMinh, xm.ThoiGian, xm.PhuongPhap, xm.KetQua, xm.TrangThai,
                               ISNULL(tk.HoTen, N'Cán bộ'),
                               pd.ThoiGian AS ThoiGianPheDuyet, pd.TrangThai AS TrangThaiDuyet, pd.YKien, ISNULL(nd.HoTen, N'Lãnh đạo')
                        FROM dbo.XacMinh xm
                        INNER JOIN dbo.DoiSanh ds ON xm.MaDoiSanh = ds.MaDoiSanh
                        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON xm.MaTaiKhoanThucHien = tk.MaTaiKhoan
                        LEFT JOIN dbo.PheDuyet pd ON xm.MaXacMinh = pd.MaXacMinh
                        LEFT JOIN dbo.TaiKhoanNguoiDung nd ON pd.MaNguoiDuyet = nd.MaTaiKhoan
                        WHERE ds.MaHoSoThiThe = @id
                        ORDER BY xm.ThoiGian ASC
                        """;
                    AddDbParam(cmd, "@id", resolvedBodyId.Value);
                    using var r = await cmd.ExecuteReaderAsync();
                    while (await r.ReadAsync())
                    {
                        var maXm = r.GetInt64(0);
                        verificationIds.Add(maXm);
                        var ketQua = r.IsDBNull(3) ? null : r.GetString(3);
                        var trangThaiXm = r.GetString(4);
                        events.Add(new CaseTimelineEventDto
                        {
                            ThoiGian = r.GetDateTime(1),
                            GiaiDoan = "XacMinh",
                            TieuDe = string.IsNullOrWhiteSpace(ketQua)
                                ? $"Mở phiên thẩm tra xác minh #{maXm}"
                                : $"Thẩm tra xác minh #{maXm} ({ketQua})",
                            MoTa = $"Phương pháp: {(r.IsDBNull(2) ? "Đối chiếu hồ sơ" : r.GetString(2))} · Trạng thái: {trangThaiXm}",
                            TrangThai = ketQua ?? trangThaiXm,
                            NguoiThucHien = r.GetString(5),
                            DoiTuong = $"XacMinh#{maXm}",
                            MauSac = "#d97706"
                        });

                        if (!r.IsDBNull(6))
                        {
                            var approvalStatus = r.IsDBNull(7) ? "DaDuyet" : r.GetString(7);
                            events.Add(new CaseTimelineEventDto
                            {
                                ThoiGian = r.GetDateTime(6),
                                GiaiDoan = "PheDuyet",
                                TieuDe = $"Phê duyệt kết luận #{maXm}: {approvalStatus}",
                                MoTa = r.IsDBNull(8) ? "Cấp có thẩm quyền đã xử lý phê duyệt kết luận." : r.GetString(8),
                                TrangThai = approvalStatus,
                                NguoiThucHien = r.GetString(9),
                                DoiTuong = $"XacMinh#{maXm}",
                                MauSac = approvalStatus == "TuChoi" ? "#dc2626" : "#16a34a"
                            });
                        }
                    }
                }

                // 3e. BanGiao (liên kết qua XacMinh -> DoiSanh -> MaHoSoThiThe)
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT bg.MaBanGiao, bg.ThoiGian, bg.DiaDiem, bg.TrangThai,
                               ISNULL(nt.HoTen, N'Thân nhân'), ISNULL(tk.HoTen, N'Cán bộ')
                        FROM dbo.BanGiao bg
                        INNER JOIN dbo.XacMinh xm ON bg.MaXacMinh = xm.MaXacMinh
                        INNER JOIN dbo.DoiSanh ds ON xm.MaDoiSanh = ds.MaDoiSanh
                        LEFT JOIN dbo.NguoiThan nt ON bg.MaNguoiThan = nt.MaNguoiThan
                        LEFT JOIN dbo.TaiKhoanNguoiDung tk ON bg.MaNguoiGiao = tk.MaTaiKhoan
                        WHERE ds.MaHoSoThiThe = @id
                        ORDER BY bg.ThoiGian ASC
                        """;
                    AddDbParam(cmd, "@id", resolvedBodyId.Value);
                    using var r = await cmd.ExecuteReaderAsync();
                    while (await r.ReadAsync())
                    {
                        var maBg = r.GetInt64(0);
                        handoverIds.Add(maBg);
                        events.Add(new CaseTimelineEventDto
                        {
                            ThoiGian = r.GetDateTime(1),
                            GiaiDoan = "BanGiao",
                            TieuDe = $"Bàn giao thi thể #{resolvedBodyId.Value} (Biên bản #{maBg})",
                            MoTa = $"Người nhận: {r.GetString(4)} · Địa điểm: {(r.IsDBNull(2) ? "Tại nhà xác" : r.GetString(2))}",
                            TrangThai = r.GetString(3),
                            NguoiThucHien = r.GetString(5),
                            DoiTuong = $"BanGiao#{maBg}",
                            MauSac = "#15803d"
                        });
                    }
                }
            }

            // 4. Nhật ký hệ thống liên quan (NhatKyHeThong)
            var targets = new List<string>();
            if (resolvedBodyId.HasValue) targets.Add($"HoSoThiThe#{resolvedBodyId.Value}");
            if (resolvedIncidentId.HasValue) targets.Add($"TinBao#{resolvedIncidentId.Value}");
            foreach (var xm in verificationIds) targets.Add($"XacMinh#{xm}");
            foreach (var bg in handoverIds) targets.Add($"BanGiao#{bg}");

            if (targets.Count > 0)
            {
                var logs = await db.AuditLogs
                    .AsNoTracking()
                    .Include(x => x.TaiKhoan)
                    .Where(x => x.DoiTuongTacDong != null && targets.Contains(x.DoiTuongTacDong))
                    .OrderBy(x => x.ThoiGian)
                    .Take(200)
                    .ToListAsync();

                foreach (var log in logs)
                {
                    events.Add(new CaseTimelineEventDto
                    {
                        ThoiGian = log.ThoiGian,
                        GiaiDoan = "NhatKy",
                        TieuDe = $"[Audit] {log.HanhDong}",
                        MoTa = $"Đối tượng: {log.DoiTuongTacDong}",
                        TrangThai = log.HanhDong,
                        NguoiThucHien = log.TaiKhoan?.HoTen ?? log.TaiKhoan?.TenDangNhap ?? "Hệ thống",
                        DoiTuong = log.DoiTuongTacDong,
                        MauSac = "#64748b"
                    });
                }
            }

            result.SuKien = events
                .OrderBy(e => e.ThoiGian)
                .ThenBy(e => e.GiaiDoan == "NhatKy" ? 1 : 0)
                .ToList();

            return result;
        });

    private static void AddDbParam(System.Data.Common.DbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }
}
