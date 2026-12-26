using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeathManagement.API.Repositories;

public class MissingPersonRepository : IMissingPersonRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public MissingPersonRepository(ApplicationDbContext? db = null)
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

    public Task<MissingPerson?> GetByIdAsync(long id, bool includeRelatives = true) =>
        WithDbAsync(async db =>
        {
            var q = db.MissingPersons.AsQueryable();
            if (includeRelatives)
                q = q.Include(x => x.NguoiThans);

            return await q.FirstOrDefaultAsync(x => x.MaHoSoMatTich == id);
        });

    public Task<(List<MissingPerson> Items, int Total)> GetPagedListAsync(
        string? keyword = null, string? status = null, int page = 1, int pageSize = 20) =>
        FilterAsync(new MissingPersonFilterRequest
        {
            Keyword = keyword,
            TrangThai = status,
            Page = page,
            PageSize = pageSize
        });

    public Task<(List<MissingPerson> Items, int Total)> FilterAsync(
        MissingPersonFilterRequest filter, long? currentUserId = null, bool isOwnScope = false) =>
        WithDbAsync(async db =>
        {
            // Xây dựng IQueryable động, chỉ nạp dữ liệu ở trang chỉ định (AsNoTracking tránh overhead và memory leak)
            var q = db.MissingPersons.AsNoTracking().Include(x => x.NguoiThans).AsQueryable();

            // 1. Phân quyền dữ liệu theo phạm vi người tạo (nếu role NGUOI_DAN có scope OWN)
            if (isOwnScope && currentUserId.HasValue)
            {
                q = q.Where(x => !x.MaNguoiTao.HasValue || x.MaNguoiTao == currentUserId.Value);
            }

            // 2. Lọc theo Giới tính (Nam / Nu / Khac / TatCa)
            if (!string.IsNullOrWhiteSpace(filter.GioiTinh) &&
                !filter.GioiTinh.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
            {
                var gt = filter.GioiTinh.Trim();
                q = q.Where(x => x.GioiTinh == gt);
            }

            // 3. Lọc theo Trạng thái (DangTimKiem / CoHoSoNghiVan / DaTimThay / DaDong)
            if (!string.IsNullOrWhiteSpace(filter.TrangThai) &&
                !filter.TrangThai.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
            {
                var st = filter.TrangThai.Trim();
                q = q.Where(x => x.TrangThai == st);
            }

            // 4. Lọc theo độ tuổi (TuTuoi - DenTuoi) tính toán từ NgaySinh
            var today = DateTime.UtcNow.Date;
            if (filter.TuTuoi.HasValue && filter.TuTuoi.Value >= 0)
            {
                // Độ tuổi >= TuTuoi => Ngày sinh <= hôm nay - TuTuoi năm
                var maxBirthDate = today.AddYears(-filter.TuTuoi.Value);
                q = q.Where(x => x.NgaySinh.HasValue && x.NgaySinh.Value <= maxBirthDate);
            }

            if (filter.DenTuoi.HasValue && filter.DenTuoi.Value >= 0)
            {
                // Độ tuổi <= DenTuoi => Ngày sinh >= hôm nay - (DenTuoi + 1) năm + 1 ngày
                var minBirthDate = today.AddYears(-(filter.DenTuoi.Value + 1)).AddDays(1);
                q = q.Where(x => x.NgaySinh.HasValue && x.NgaySinh.Value >= minBirthDate);
            }

            // 5. Lọc theo khoảng thời gian mất tích (TuNgay - DenNgay)
            if (filter.TuNgay.HasValue)
            {
                q = q.Where(x => x.ThoiGianMatTich.HasValue && x.ThoiGianMatTich.Value >= filter.TuNgay.Value);
            }

            if (filter.DenNgay.HasValue)
            {
                q = q.Where(x => x.ThoiGianMatTich.HasValue && x.ThoiGianMatTich.Value <= filter.DenNgay.Value);
            }

            // 6. Lọc theo Nơi mất tích (Tỉnh/Thành phố hoặc Quận/Huyện)
            if (!string.IsNullOrWhiteSpace(filter.NoiMatTich))
            {
                var nmt = filter.NoiMatTich.Trim();
                q = q.Where(x => x.NoiMatTich != null && x.NoiMatTich.Contains(nmt));
            }

            // 7. Tìm kiếm tự do theo Từ khóa không phân biệt hoa thường & dấu tiếng Việt (Task 8.7)
            q = ApplyKeywordFilter(q, filter.Keyword);

            // 8. Đếm tổng số bản ghi thỏa điều kiện trên SQL Server
            var total = await q.CountAsync();

            // 9. Sắp xếp động
            var sortBy = filter.SortBy?.Trim().ToLowerInvariant();
            q = (sortBy, filter.SortDescending) switch
            {
                ("hoten", false) => q.OrderBy(x => x.HoTen),
                ("hoten", true)  => q.OrderByDescending(x => x.HoTen),
                ("ngaysinh", false) => q.OrderBy(x => x.NgaySinh),
                ("ngaysinh", true)  => q.OrderByDescending(x => x.NgaySinh),
                ("thoigianmattich", false) => q.OrderBy(x => x.ThoiGianMatTich),
                ("thoigianmattich", true)  => q.OrderByDescending(x => x.ThoiGianMatTich),
                ("trangthai", false) => q.OrderBy(x => x.TrangThai),
                ("trangthai", true)  => q.OrderByDescending(x => x.TrangThai),
                _ => filter.SortDescending ? q.OrderByDescending(x => x.MaHoSoMatTich) : q.OrderBy(x => x.MaHoSoMatTich)
            };

            // 10. Phân trang lấy đúng tập bản ghi cần thiết (Skip/Take)
            var page = Math.Max(1, filter.Page);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);

            var items = await q
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        });

    // Dùng Latin1_General_100_CI_AI vì trong SQL Server, Vietnamese_CI_AI vẫn phân biệt ă/â/đ/ê/ô/ơ/ư
    // (không khớp "van" với "Văn" hay "duong" với "Đường"), còn Latin1_General_100_CI_AI bỏ qua toàn bộ dấu tiếng Việt.
    private const string AccentInsensitiveCollation = "Latin1_General_100_CI_AI";

    /// <summary>
    /// Áp dụng tìm kiếm từ khóa không phân biệt hoa thường và dấu tiếng Việt
    /// trên họ tên, nơi mất tích, đặc điểm nhận dạng và họ tên / SĐT thân nhân (Task 8.7).
    /// </summary>
    public static IQueryable<MissingPerson> ApplyKeywordFilter(IQueryable<MissingPerson> query, string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return query;

        var trimmed = keyword.Trim();
        var likePattern = BuildEscapedLikePattern(trimmed);

        return query.Where(x =>
            EF.Functions.Like(
                EF.Functions.Collate(x.HoTen, AccentInsensitiveCollation),
                likePattern,
                "\\") ||
            (x.NoiMatTich != null && EF.Functions.Like(
                EF.Functions.Collate(x.NoiMatTich, AccentInsensitiveCollation),
                likePattern,
                "\\")) ||
            (x.DacDiemNhanDang != null && EF.Functions.Like(
                EF.Functions.Collate(x.DacDiemNhanDang, AccentInsensitiveCollation),
                likePattern,
                "\\")) ||
            x.NguoiThans.Any(r =>
                EF.Functions.Like(
                    EF.Functions.Collate(r.HoTen, AccentInsensitiveCollation),
                    likePattern,
                    "\\") ||
                (r.SoDienThoai != null && r.SoDienThoai.Contains(trimmed))));
    }

    private static string BuildEscapedLikePattern(string input)
    {
        var escaped = input
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");
        return $"%{escaped}%";
    }

    public Task<MissingPerson> CreateAsync(MissingPerson entity, List<UpdateRelativeDto>? relatives, long? userId) =>
        WithDbAsync(async db =>
        {
            var executionStrategy = db.Database.CreateExecutionStrategy();
            return await executionStrategy.ExecuteAsync(async () =>
            {
                if (entity.NgaySinh.HasValue)
                {
                    var normalizedName = entity.HoTen.Trim().ToLower();
                    var dob = entity.NgaySinh.Value.Date;

                    var alreadyClosed = await db.MissingPersons.AsNoTracking().AnyAsync(m =>
                        m.NgaySinh.HasValue &&
                        m.NgaySinh.Value.Date == dob &&
                        m.HoTen.ToLower() == normalizedName &&
                        (m.TrangThai == MissingPerson.StatusDaTimThay ||
                         m.TrangThai == MissingPerson.StatusDaXacDinh ||
                         m.TrangThai == MissingPerson.StatusDaDong));
                    if (alreadyClosed)
                        throw new InvalidOperationException("Hồ sơ người này đã được xác minh/đóng hồ sơ, không thể thêm lại vào danh sách.");

                    var isDeceasedCitizen = await db.Citizens.AsNoTracking().AnyAsync(c =>
                        c.NgaySinh.HasValue &&
                        c.NgaySinh.Value.Date == dob &&
                        c.HoTen.ToLower() == normalizedName &&
                        c.TrangThai == "DaMat");
                    if (isDeceasedCitizen)
                        throw new InvalidOperationException("Công dân này đã được ghi nhận qua đời (Đã mất), không thể thêm vào danh sách người mất tích.");
                }

                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    entity.MaNguoiTao = userId;
                    db.MissingPersons.Add(entity);
                    await db.SaveChangesAsync();

                    if (relatives != null && relatives.Count > 0)
                    {
                        foreach (var r in relatives)
                        {
                            db.Relatives.Add(new Relative
                            {
                                HoTen = r.HoTen.Trim(),
                                QuanHe = r.QuanHe?.Trim(),
                                SoDienThoai = r.SoDienThoai?.Trim(),
                                DiaChi = r.DiaChi?.Trim(),
                                MaHoSoMatTich = entity.MaHoSoMatTich
                            });
                        }
                        await db.SaveChangesAsync();
                    }

                    // Ghi audit log
                    await LogActionAsync(db, "THEM_HOSOMATTICH", $"HoSoNguoiMatTich#{entity.MaHoSoMatTich}: {entity.HoTen}", userId);

                    await transaction.CommitAsync();
                    return entity;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        });

    public Task UpdateAsync(MissingPerson entity, List<UpdateRelativeDto> relatives, long? userId) =>
        WithDbAsync(async db =>
        {
            var executionStrategy = db.Database.CreateExecutionStrategy();
            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    // 1. Cập nhật thông tin cơ bản
                    var existing = await db.MissingPersons
                        .Include(x => x.NguoiThans)
                        .FirstOrDefaultAsync(x => x.MaHoSoMatTich == entity.MaHoSoMatTich)
                        ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{entity.MaHoSoMatTich}.");

                    existing.HoTen = entity.HoTen;
                    existing.NgaySinh = entity.NgaySinh;
                    existing.GioiTinh = entity.GioiTinh;
                    existing.ThoiGianMatTich = entity.ThoiGianMatTich;
                    existing.NoiMatTich = entity.NoiMatTich;
                    existing.ChieuCao = entity.ChieuCao;
                    existing.DacDiemNhanDang = entity.DacDiemNhanDang;

                    // 2. Đồng bộ danh sách người thân trong transaction
                    var incomingIds = relatives
                        .Where(r => r.MaNguoiThan.HasValue && r.MaNguoiThan.Value > 0)
                        .Select(r => r.MaNguoiThan!.Value)
                        .ToHashSet();

                    // Xóa thân nhân không còn trong danh sách gửi lên
                    var toDelete = existing.NguoiThans
                        .Where(r => !incomingIds.Contains(r.MaNguoiThan))
                        .ToList();
                    db.Relatives.RemoveRange(toDelete);

                    // Cập nhật người thân cũ hoặc thêm người thân mới
                    foreach (var r in relatives)
                    {
                        if (r.MaNguoiThan.HasValue && r.MaNguoiThan.Value > 0)
                        {
                            var existingRel = existing.NguoiThans.FirstOrDefault(x => x.MaNguoiThan == r.MaNguoiThan.Value);
                            if (existingRel != null)
                            {
                                existingRel.HoTen = r.HoTen.Trim();
                                existingRel.QuanHe = r.QuanHe?.Trim();
                                existingRel.SoDienThoai = r.SoDienThoai?.Trim();
                                existingRel.DiaChi = r.DiaChi?.Trim();
                            }
                        }
                        else
                        {
                            // Thêm mới
                            db.Relatives.Add(new Relative
                            {
                                HoTen = r.HoTen.Trim(),
                                QuanHe = r.QuanHe?.Trim(),
                                SoDienThoai = r.SoDienThoai?.Trim(),
                                DiaChi = r.DiaChi?.Trim(),
                                MaHoSoMatTich = existing.MaHoSoMatTich
                            });
                        }
                    }

                    await db.SaveChangesAsync();

                    // 3. Ghi log kiểm toán
                    await LogActionAsync(db, "CAPNHAT_HOSOMATTICH", $"HoSoNguoiMatTich#{existing.MaHoSoMatTich}: {existing.HoTen}", userId);

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        });

    public Task UpdateCharacteristicsAsync(long id, decimal? chieuCao, string? dacDiemNhanDang, long? userId) =>
        WithDbAsync(async db =>
        {
            var executionStrategy = db.Database.CreateExecutionStrategy();
            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    var existing = await db.MissingPersons.FirstOrDefaultAsync(x => x.MaHoSoMatTich == id)
                        ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{id}.");

                    existing.ChieuCao = chieuCao;
                    existing.DacDiemNhanDang = dacDiemNhanDang;
                    await db.SaveChangesAsync();

                    await LogActionAsync(db, "CAPNHAT_DACDIEM_MATTICH", $"HoSoNguoiMatTich#{id}: {existing.HoTen}", userId);
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        });

    public Task ChangeStatusAsync(long id, string newStatus, string? reason, long? userId) =>
        WithDbAsync(async db =>
        {
            var executionStrategy = db.Database.CreateExecutionStrategy();
            await executionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    var existing = await db.MissingPersons.FirstOrDefaultAsync(x => x.MaHoSoMatTich == id)
                        ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ người mất tích #{id}.");

                    var currentStatus = existing.TrangThai;

                    // Kiểm tra quy tắc chuyển trạng thái hợp lệ
                    var isValid = await IsValidStatusTransitionAsync(currentStatus, newStatus);
                    if (!isValid)
                    {
                        throw new InvalidOperationException(
                            $"Không cho phép chuyển trạng thái hồ sơ người mất tích từ '{currentStatus}' sang '{newStatus}'.");
                    }

                    existing.TrangThai = newStatus;
                    await db.SaveChangesAsync();

                    // Ghi log chuyển trạng thái vào NhatKyHeThong
                    var detail = $"HoSoNguoiMatTich#{id}: {currentStatus} -> {newStatus}{(string.IsNullOrWhiteSpace(reason) ? "" : $" (Lý do: {reason.Trim()})")}";
                    await LogActionAsync(db, "CHUYEN_TRANG_THAI_MAT_TICH", detail, userId);

                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        });

    public async Task<bool> IsValidStatusTransitionAsync(string currentStatus, string newStatus)
    {
        // 1. Thử gọi hàm fn_ChuyenTrangThaiHopLe từ SQL Server nếu có kết nối
        return await WithDbAsync(async db =>
        {
            try
            {
                var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT dbo.fn_ChuyenTrangThaiHopLe('HO_SO_MAT_TICH', @src, @dst)";
                var pSrc = cmd.CreateParameter();
                pSrc.ParameterName = "@src";
                pSrc.Value = currentStatus;
                cmd.Parameters.Add(pSrc);

                var pDst = cmd.CreateParameter();
                pDst.ParameterName = "@dst";
                pDst.Value = newStatus;
                cmd.Parameters.Add(pDst);

                var res = await cmd.ExecuteScalarAsync();
                if (res != null && res != DBNull.Value)
                    return Convert.ToBoolean(res);
            }
            catch
            {
                // Fallback nếu chạy test In-Memory hoặc SQLite
            }

            // 2. Logic kiểm tra C# chuẩn hóa khớp 100% với hàm SQL
            return MissingPerson.IsValidStatusTransition(currentStatus, newStatus);
        });
    }

    private static async Task LogActionAsync(ApplicationDbContext db, string action, string detail, long? userId)
    {
        try
        {
            db.AuditLogs.Add(new AuditLog
            {
                HanhDong = action,
                DoiTuongTacDong = detail.Length > 255 ? detail[..255] : detail,
                MaTaiKhoan = userId,
                ThoiGian = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }
        catch
        {
            // Bỏ qua lỗi ghi log phụ
        }
    }
    public Task<MissingPersonDetailDto?> GetDetailByIdAsync(
        long maHoSoMatTich,
        long maTaiKhoan,
        bool coQuyenXemHinhAnh,
        bool coQuyenXemDoiSanh) => WithDbAsync(async db =>
    {
        var person = await db.MissingPersons
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MaHoSoMatTich == maHoSoMatTich);

        if (person == null)
            return null;

        var detail = new MissingPersonDetailDto
        {
            MaHoSoMatTich    = person.MaHoSoMatTich,
            HoTen            = person.HoTen,
            NgaySinh         = person.NgaySinh,
            GioiTinh         = person.GioiTinh,
            ThoiGianMatTich   = person.ThoiGianMatTich,
            NoiMatTich        = person.NoiMatTich,
            ChieuCao          = person.ChieuCao,
            DacDiemNhanDang   = person.DacDiemNhanDang,
            DacDiemChiTiet    = MissingPersonCharacteristicsHelper.Parse(person.ChieuCao, person.DacDiemNhanDang),
            MaNguoiTao        = person.MaNguoiTao,
            TrangThai         = person.TrangThai,
            CoQuyenXemHinhAnh = coQuyenXemHinhAnh,
            CoQuyenXemDoiSanh = coQuyenXemDoiSanh
        };

        // 1. Danh sách tất cả người thân liên hệ (NguoiThan)
        detail.NguoiThan = await db.Relatives
            .AsNoTracking()
            .Where(x => x.MaHoSoMatTich == maHoSoMatTich)
            .OrderBy(x => x.MaNguoiThan)
            .Select(x => new MissingPersonRelativeDto
            {
                MaNguoiThan   = x.MaNguoiThan,
                MaHoSoMatTich = x.MaHoSoMatTich,
                HoTen         = x.HoTen,
                QuanHe        = x.QuanHe,
                SoDienThoai   = x.SoDienThoai,
                DiaChi        = x.DiaChi
            })
            .ToListAsync();

        // 2. Danh sách hình ảnh đã upload gọi qua sp_LayHinhAnhTheoHoSo (@MaHoSoMatTich = id)
        if (coQuyenXemHinhAnh)
        {
            detail.HinhAnh = await LayHinhAnhQuaSpAsync(db, maTaiKhoan, maHoSoMatTich);
        }

        // 3. Danh sách các ca đối sánh nghi vấn phát sinh với thi thể (view v_DoiSanhChiTiet)
        if (coQuyenXemDoiSanh)
        {
            detail.KetQuaDoiSanh = await db.Database.SqlQuery<MissingPersonMatchDto>($"""
                SELECT MaDoiSanh, MaHoSoThiThe, MaHoSoMatTich, HoTenNguoiMatTich,
                       DiemDoiSanh, MucDoPhuHop, TrangThai, TieuChi,
                       ThoiGianYeuCau, NguoiYeuCau
                FROM dbo.v_DoiSanhChiTiet
                WHERE MaHoSoMatTich = {maHoSoMatTich}
                ORDER BY DiemDoiSanh DESC, ThoiGianYeuCau DESC
                """).ToListAsync();
        }

        return detail;
    });

    private async Task<List<MissingPersonImageDto>> LayHinhAnhQuaSpAsync(ApplicationDbContext db, long maTaiKhoan, long maHoSoMatTich)
    {
        var items = new List<MissingPersonImageDto>();
        var conn = db.Database.GetDbConnection();
        var shouldClose = conn.State != ConnectionState.Open;
        if (shouldClose) await conn.OpenAsync();

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
            cmd.CommandText = "dbo.sp_LayHinhAnhTheoHoSo";
            cmd.CommandType = CommandType.StoredProcedure;

            var pAcc = cmd.CreateParameter();
            pAcc.ParameterName = "@MaTaiKhoanTruyCap";
            pAcc.Value = maTaiKhoan;
            cmd.Parameters.Add(pAcc);

            var pMissing = cmd.CreateParameter();
            pMissing.ParameterName = "@MaHoSoMatTich";
            pMissing.Value = maHoSoMatTich;
            cmd.Parameters.Add(pMissing);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new MissingPersonImageDto
                {
                    MaHinhAnh      = reader.GetInt64(0),
                    TenGoc         = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    DuongDan       = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                    LoaiHinhAnh    = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                    DinhDang       = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    KichThuoc      = reader.IsDBNull(5) ? 0L : reader.GetInt64(5),
                    LaNhayCam      = !reader.IsDBNull(6) && reader.GetBoolean(6),
                    MoTa           = reader.IsDBNull(7) ? null : reader.GetString(7),
                    ThoiGianTaiLen = reader.IsDBNull(8) ? DateTime.MinValue : reader.GetDateTime(8),
                    NguoiTaiLen    = reader.IsDBNull(9) ? "Hệ thống" : reader.GetString(9)
                });
            }
        }
        finally
        {
            if (shouldClose && conn.State == ConnectionState.Open)
                await conn.CloseAsync();
        }

        return items;
    }

}
