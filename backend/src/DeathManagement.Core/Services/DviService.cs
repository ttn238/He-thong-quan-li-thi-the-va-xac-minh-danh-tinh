using DeathManagement.API.Data;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

/// <summary>
/// Quản lý hồ sơ định danh chính chuẩn DVI (ADN, vân tay, nha khoa - G1, G2).
/// </summary>
public sealed class DviService(ApplicationDbContext db) : IDviService
{
    private const string ResBody = AuthorizationPolicies.ResourceBody;
    private const string ActView = AuthorizationPolicies.ActionView;
    private const string ActUpdate = AuthorizationPolicies.ActionUpdate;

    public async Task<DviRecordDto?> LayTheoHoSoThiTheAsync(long maHoSoThiThe, CancellationToken ct = default)
    {
        AccessControl.Require(ResBody, ActView);
        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        var exists = await db.Bodies.AsNoTracking().AnyAsync(b => b.MaHoSoThiThe == maHoSoThiThe, ct);
        if (!exists)
            throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

        var entity = await db.DviRecords.AsNoTracking()
            .FirstOrDefaultAsync(d => d.MaHoSoThiThe == maHoSoThiThe, ct);

        return entity == null ? null : MapToDto(entity);
    }

    public async Task<DviRecordDto> CapNhatHoSoDviAsync(
        long maHoSoThiThe,
        UpsertDviRequest request,
        CancellationToken ct = default)
    {
        AccessControl.Require(ResBody, ActUpdate);
        if (maHoSoThiThe <= 0)
            throw new ArgumentException("Mã hồ sơ thi thể không hợp lệ.", nameof(maHoSoThiThe));

        var body = await db.Bodies.AsNoTracking()
            .FirstOrDefaultAsync(b => b.MaHoSoThiThe == maHoSoThiThe, ct)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{maHoSoThiThe}.");

        if (body.TrangThai == Body.StatusDongHoSo)
            throw new InvalidOperationException("Hồ sơ đã đóng, không thể cập nhật dữ liệu DVI khi chưa mở lại hồ sơ.");

        var level = string.IsNullOrWhiteSpace(request.MucDoHoanThienDVI)
            ? InferCompletionLevel(request)
            : request.MucDoHoanThienDVI.Trim();

        if (!DviRecord.ValidLevels.Contains(level, StringComparer.Ordinal))
            throw new ArgumentException(
                $"Mức độ hoàn thiện DVI không hợp lệ. Giá trị cho phép: {string.Join(", ", DviRecord.ValidLevels)}.");

        var userId = AccessControl.UserId;
        var entity = await db.DviRecords
            .FirstOrDefaultAsync(d => d.MaHoSoThiThe == maHoSoThiThe, ct);

        var now = DateTime.Now;
        if (entity == null)
        {
            entity = new DviRecord
            {
                MaHoSoThiThe = maHoSoThiThe,
                NgayTao = now
            };
            db.DviRecords.Add(entity);
        }

        entity.MaDviChuan = TrimOrNull(request.MaDviChuan, 50);
        entity.AdnCoMau = request.AdnCoMau || !string.IsNullOrWhiteSpace(request.AdnMaMau) || !string.IsNullOrWhiteSpace(request.AdnHoSoSTR);
        entity.AdnMaMau = TrimOrNull(request.AdnMaMau, 100);
        entity.AdnHoSoSTR = TrimOrNull(request.AdnHoSoSTR, 4000);
        entity.AdnKetLuan = TrimOrNull(request.AdnKetLuan, 500);

        entity.VanTayCoMau = request.VanTayCoMau || !string.IsNullOrWhiteSpace(request.VanTayMaMau) || !string.IsNullOrWhiteSpace(request.VanTayChiTiet);
        entity.VanTayMaMau = TrimOrNull(request.VanTayMaMau, 100);
        entity.VanTayChiTiet = TrimOrNull(request.VanTayChiTiet, 4000);
        entity.VanTayKetLuan = TrimOrNull(request.VanTayKetLuan, 500);

        entity.NhaKhoaCoMau = request.NhaKhoaCoMau || !string.IsNullOrWhiteSpace(request.NhaKhoaMaHoSo) || !string.IsNullOrWhiteSpace(request.NhaKhoaSoDoRang);
        entity.NhaKhoaMaHoSo = TrimOrNull(request.NhaKhoaMaHoSo, 100);
        entity.NhaKhoaSoDoRang = TrimOrNull(request.NhaKhoaSoDoRang, 4000);
        entity.NhaKhoaKetLuan = TrimOrNull(request.NhaKhoaKetLuan, 500);

        entity.MucDoHoanThienDVI = level;
        entity.GhiChuChung = TrimOrNull(request.GhiChuChung, 1000);
        entity.MaNguoiCapNhat = userId;
        entity.NgayCapNhat = now;

        await db.SaveChangesAsync(ct);
        return MapToDto(entity);
    }

    private static string InferCompletionLevel(UpsertDviRequest req)
    {
        var hasAdn = req.AdnCoMau || !string.IsNullOrWhiteSpace(req.AdnMaMau) || !string.IsNullOrWhiteSpace(req.AdnHoSoSTR);
        var hasFinger = req.VanTayCoMau || !string.IsNullOrWhiteSpace(req.VanTayMaMau) || !string.IsNullOrWhiteSpace(req.VanTayChiTiet);
        var hasDental = req.NhaKhoaCoMau || !string.IsNullOrWhiteSpace(req.NhaKhoaMaHoSo) || !string.IsNullOrWhiteSpace(req.NhaKhoaSoDoRang);
        var count = (hasAdn ? 1 : 0) + (hasFinger ? 1 : 0) + (hasDental ? 1 : 0);

        return count switch
        {
            0 => DviRecord.LevelChuaThuThap,
            3 => DviRecord.LevelDayDuG2,
            >= 1 when hasAdn && (hasFinger || hasDental) => DviRecord.LevelDayDuG1,
            _ => DviRecord.LevelMotPhan
        };
    }

    private static string? TrimOrNull(string? value, int maxLen)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        return trimmed.Length > maxLen ? trimmed[..maxLen] : trimmed;
    }

    private static DviRecordDto MapToDto(DviRecord e) => new(
        e.MaDVI,
        e.MaHoSoThiThe,
        e.MaDviChuan,
        e.AdnCoMau,
        e.AdnMaMau,
        e.AdnHoSoSTR,
        e.AdnKetLuan,
        e.VanTayCoMau,
        e.VanTayMaMau,
        e.VanTayChiTiet,
        e.VanTayKetLuan,
        e.NhaKhoaCoMau,
        e.NhaKhoaMaHoSo,
        e.NhaKhoaSoDoRang,
        e.NhaKhoaKetLuan,
        e.MucDoHoanThienDVI,
        e.GhiChuChung,
        e.MaNguoiCapNhat,
        e.NgayTao,
        e.NgayCapNhat);
}
