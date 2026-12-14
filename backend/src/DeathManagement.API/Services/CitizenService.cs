using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Citizen;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

public class CitizenService(ApplicationDbContext db) : ICitizenService
{
    public async Task<List<CitizenProfileDto>> GetAllAsync(string? keyword = null, string? gioiTinh = null, string? trangThai = null)
    {
        var q = db.Citizens.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            q = q.Where(x =>
                x.CCCD.Contains(kw) ||
                x.HoTen.Contains(kw) ||
                (x.NoiThuongTru != null && x.NoiThuongTru.Contains(kw)) ||
                (x.QueQuan != null && x.QueQuan.Contains(kw)) ||
                (x.DacDiemNhanDang != null && x.DacDiemNhanDang.Contains(kw)));
        }

        if (!string.IsNullOrWhiteSpace(gioiTinh) && gioiTinh != "Tất cả")
            q = q.Where(x => x.GioiTinh == gioiTinh);

        if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả")
            q = q.Where(x => x.TrangThai == trangThai);

        var items = await q.OrderBy(x => x.MaCongDan).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<CitizenProfileDto?> GetByIdAsync(long id)
    {
        var c = await db.Citizens.AsNoTracking().FirstOrDefaultAsync(x => x.MaCongDan == id);
        return c is null ? null : ToDto(c);
    }

    public async Task<CitizenProfileDto?> GetByCccdAsync(string cccd)
    {
        var clean = cccd.Trim();
        var c = await db.Citizens.AsNoTracking().FirstOrDefaultAsync(x => x.CCCD == clean);
        return c is null ? null : ToDto(c);
    }

    public async Task<CitizenProfileDto> CreateAsync(CreateCitizenRequest req)
    {
        AccessControl.Require(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionCreate);

        var cccd = req.CCCD.Trim();
        if (await db.Citizens.AnyAsync(x => x.CCCD == cccd))
            throw new InvalidOperationException($"Số CCCD '{cccd}' đã tồn tại trong kho hồ sơ công dân.");

        var entity = new CitizenProfile
        {
            CCCD = cccd,
            HoTen = req.HoTen.Trim(),
            NgaySinh = req.NgaySinh,
            GioiTinh = string.IsNullOrWhiteSpace(req.GioiTinh) ? null : req.GioiTinh.Trim(),
            QueQuan = string.IsNullOrWhiteSpace(req.QueQuan) ? null : req.QueQuan.Trim(),
            NoiThuongTru = string.IsNullOrWhiteSpace(req.NoiThuongTru) ? null : req.NoiThuongTru.Trim(),
            ChieuCao = req.ChieuCao,
            NhomMau = string.IsNullOrWhiteSpace(req.NhomMau) ? null : req.NhomMau.Trim(),
            DacDiemNhanDang = string.IsNullOrWhiteSpace(req.DacDiemNhanDang) ? null : req.DacDiemNhanDang.Trim(),
            SoDienThoai = string.IsNullOrWhiteSpace(req.SoDienThoai) ? null : req.SoDienThoai.Trim(),
            NguoiLienHeKhanCap = string.IsNullOrWhiteSpace(req.NguoiLienHeKhanCap) ? null : req.NguoiLienHeKhanCap.Trim(),
            SDTLienHeKhanCap = string.IsNullOrWhiteSpace(req.SDTLienHeKhanCap) ? null : req.SDTLienHeKhanCap.Trim(),
            AnhChanDung = string.IsNullOrWhiteSpace(req.AnhChanDung) ? null : req.AnhChanDung.Trim(),
            TrangThai = "HoatDong",
            NgayTao = DateTime.Now
        };

        db.Citizens.Add(entity);
        await db.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<List<CitizenMatchResultDto>> MatchBodyWithCitizensAsync(long bodyId)
    {
        var body = await db.Bodies.AsNoTracking().FirstOrDefaultAsync(x => x.MaHoSoThiThe == bodyId)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{bodyId}.");

        var citizens = await db.Citizens.AsNoTracking().ToListAsync();
        var results = citizens
            .Select(c => ScoreCandidate(body, c))
            .OrderByDescending(x => x.DiemPhuHop)
            .Take(10)
            .ToList();

        return results;
    }

    public static CitizenMatchResultDto ScoreCandidate(Body body, CitizenProfile citizen)
    {
        decimal score = 0m;
        var reasons = new List<string>();
        int? age = citizen.NgaySinh.HasValue
            ? (int)Math.Floor((body.ThoiGianPhatHien.Date - citizen.NgaySinh.Value.Date).TotalDays / 365.25)
            : null;

        if (!string.IsNullOrWhiteSpace(body.GioiTinh) && !string.IsNullOrWhiteSpace(citizen.GioiTinh))
        {
            if (string.Equals(body.GioiTinh.Trim(), citizen.GioiTinh.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                score += 25m;
                reasons.Add($"Khớp giới tính ({citizen.GioiTinh})");
            }
        }

        if (body.TuoiUocLuong.HasValue && age.HasValue)
        {
            var diffAge = Math.Abs(body.TuoiUocLuong.Value - age.Value);
            if (diffAge <= 3) { score += 20m; reasons.Add($"Tuổi sát ({age} vs ~{body.TuoiUocLuong})"); }
            else if (diffAge <= 7) { score += 12m; reasons.Add($"Tuổi gần ({age} vs ~{body.TuoiUocLuong})"); }
            else if (diffAge <= 12) { score += 5m; }
        }

        if (body.ChieuCao.HasValue && citizen.ChieuCao.HasValue)
        {
            var diffH = Math.Abs(body.ChieuCao.Value - citizen.ChieuCao.Value);
            if (diffH <= 3m) { score += 20m; reasons.Add($"Chiều cao sát ({citizen.ChieuCao:0}cm)"); }
            else if (diffH <= 7m) { score += 12m; reasons.Add($"Chiều cao gần ({citizen.ChieuCao:0}cm)"); }
            else if (diffH <= 12m) { score += 5m; }
        }

        if (!string.IsNullOrWhiteSpace(body.DiaDiem) &&
            (!string.IsNullOrWhiteSpace(citizen.NoiThuongTru) || !string.IsNullOrWhiteSpace(citizen.QueQuan)))
        {
            var addr = $"{citizen.QueQuan} {citizen.NoiThuongTru}";
            if ((body.DiaDiem.Contains("HCM", StringComparison.OrdinalIgnoreCase) && addr.Contains("HCM", StringComparison.OrdinalIgnoreCase)) ||
                (body.DiaDiem.Contains("Hà Nội", StringComparison.OrdinalIgnoreCase) && addr.Contains("Hà Nội", StringComparison.OrdinalIgnoreCase)) ||
                (body.DiaDiem.Contains("Đà Nẵng", StringComparison.OrdinalIgnoreCase) && addr.Contains("Đà Nẵng", StringComparison.OrdinalIgnoreCase)) ||
                (body.DiaDiem.Contains("Cần Thơ", StringComparison.OrdinalIgnoreCase) && addr.Contains("Cần Thơ", StringComparison.OrdinalIgnoreCase)))
            {
                score += 15m;
                reasons.Add("Cùng địa bàn cư trú");
            }
        }

        if (!string.IsNullOrWhiteSpace(body.DacDiemCoThe) && !string.IsNullOrWhiteSpace(citizen.DacDiemNhanDang))
        {
            var kw = new[] { "sẹo", "xăm", "nốt ruồi", "bớt", "kính", "râu", "tóc", "sơ mi", "áo thun", "nhẫn", "đồng hồ" };
            var hits = kw.Where(k =>
                body.DacDiemCoThe.Contains(k, StringComparison.OrdinalIgnoreCase) &&
                citizen.DacDiemNhanDang.Contains(k, StringComparison.OrdinalIgnoreCase)).ToList();
            if (hits.Count > 0)
            {
                var traitScore = Math.Min(20m, hits.Count * 7m);
                score += traitScore;
                reasons.Add($"Trùng dấu hiệu: {string.Join(", ", hits)}");
            }
        }

        score = Math.Min(100m, score);
        var level = score >= 75m ? "UuTien" : score >= 55m ? "CanXacMinh" : score >= 35m ? "CoKhaNang" : "Thap";
        var reasonText = reasons.Count > 0 ? string.Join("; ", reasons) : "Chưa có điểm trùng khớp nổi bật";

        return new CitizenMatchResultDto(
            citizen.MaCongDan,
            citizen.CCCD,
            citizen.HoTen,
            citizen.GioiTinh,
            age,
            citizen.ChieuCao,
            citizen.NoiThuongTru,
            citizen.DacDiemNhanDang,
            citizen.AnhChanDung,
            citizen.NguoiLienHeKhanCap,
            citizen.SDTLienHeKhanCap,
            score,
            level,
            reasonText);
    }

    private static CitizenProfileDto ToDto(CitizenProfile x) => new(
        x.MaCongDan,
        x.CCCD,
        x.HoTen,
        x.NgaySinh,
        x.GioiTinh,
        x.QueQuan,
        x.NoiThuongTru,
        x.ChieuCao,
        x.NhomMau,
        x.DacDiemNhanDang,
        x.SoDienThoai,
        x.NguoiLienHeKhanCap,
        x.SDTLienHeKhanCap,
        x.AnhChanDung,
        x.TrangThai,
        x.NgayTao);
}

