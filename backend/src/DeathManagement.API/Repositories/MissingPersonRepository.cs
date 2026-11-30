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
        WithDbAsync(async db =>
        {
            var q = db.MissingPersons.AsNoTracking().Include(x => x.NguoiThans).AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                var s = status.Trim();
                q = q.Where(x => x.TrangThai == s);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                q = q.Where(x =>
                    x.HoTen.Contains(kw) ||
                    (x.NoiMatTich != null && x.NoiMatTich.Contains(kw)) ||
                    (x.DacDiemNhanDang != null && x.DacDiemNhanDang.Contains(kw)));
            }

            var total = await q.CountAsync();
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var items = await q
                .OrderByDescending(x => x.MaHoSoMatTich)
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
