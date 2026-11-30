using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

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

        await using var db = Program.NewDb();
        return await action(db);
    }

    private async Task WithDbAsync(Func<ApplicationDbContext, Task> action)
    {
        if (_injectedDb != null)
        {
            await action(_injectedDb);
            return;
        }

        await using var db = Program.NewDb();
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

            // 7. Tìm kiếm tự do theo Từ khóa
            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.Trim();
                q = q.Where(x =>
                    x.HoTen.Contains(kw) ||
                    (x.NoiMatTich != null && x.NoiMatTich.Contains(kw)) ||
                    (x.DacDiemNhanDang != null && x.DacDiemNhanDang.Contains(kw)));
            }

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

    public Task<MissingPerson> CreateAsync(MissingPerson entity, List<UpdateRelativeDto>? relatives, long? userId) =>
        WithDbAsync(async db =>
        {
            var executionStrategy = db.Database.CreateExecutionStrategy();
            return await executionStrategy.ExecuteAsync(async () =>
            {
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
}
