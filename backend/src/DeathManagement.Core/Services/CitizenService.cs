using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Citizen;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

public class CitizenService(ApplicationDbContext db) : ICitizenService
{
    private static void RequireCitizenRegistryRead()
    {
        if (!AccessControl.IsAuthenticated)
            throw AccessControl.NotLoggedIn(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionView);

        var canViewAllMissing = string.Equals(
            AccessControl.ScopeOf(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionView),
            AuthorizationPolicies.ScopeAll,
            StringComparison.OrdinalIgnoreCase);

        if (canViewAllMissing || AccessControl.Can(AuthorizationPolicies.ResourceBody, AuthorizationPolicies.ActionView))
            return;

        throw new ForbiddenException(
            "Chỉ cán bộ chuyên trách mới có quyền tra cứu kho hồ sơ công dân.",
            AuthorizationPolicies.ResourceMissingPerson,
            AuthorizationPolicies.ActionView);
    }

    public async Task<List<CitizenProfileDto>> GetAllAsync(string? keyword = null, string? gioiTinh = null, string? trangThai = null)
    {
        RequireCitizenRegistryRead();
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
        RequireCitizenRegistryRead();
        var c = await db.Citizens.AsNoTracking().FirstOrDefaultAsync(x => x.MaCongDan == id);
        return c is null ? null : ToDto(c);
    }

    public async Task<CitizenProfileDto?> GetByCccdAsync(string cccd)
    {
        RequireCitizenRegistryRead();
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

    public async Task<CitizenProfileDto> UpdateAsync(long id, UpdateCitizenRequest req)
    {
        if (!string.Equals(
            AccessControl.ScopeOf(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate),
            AuthorizationPolicies.ScopeAll,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ForbiddenException(
                "Chỉ cán bộ Công an có thẩm quyền mới được chỉnh sửa hồ sơ công dân.",
                AuthorizationPolicies.ResourceMissingPerson,
                AuthorizationPolicies.ActionUpdate);
        }

        var entity = await db.Citizens.FirstOrDefaultAsync(x => x.MaCongDan == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ công dân #{id}.");

        var cccd = req.CCCD.Trim();
        if (!string.Equals(entity.CCCD, cccd, StringComparison.Ordinal) &&
            await db.Citizens.AnyAsync(x => x.CCCD == cccd && x.MaCongDan != id))
        {
            throw new InvalidOperationException($"Số CCCD '{cccd}' đã tồn tại ở hồ sơ công dân khác.");
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(req.TrangThai)
            ? entity.TrangThai
            : req.TrangThai.Trim();
        if (normalizedStatus is not ("HoatDong" or "MatTich" or "DaMat"))
            throw new ArgumentException("Trạng thái công dân chỉ chấp nhận HoatDong, MatTich hoặc DaMat.");

        entity.CCCD = cccd;
        entity.HoTen = req.HoTen.Trim();
        entity.NgaySinh = req.NgaySinh;
        entity.GioiTinh = string.IsNullOrWhiteSpace(req.GioiTinh) ? null : req.GioiTinh.Trim();
        entity.QueQuan = string.IsNullOrWhiteSpace(req.QueQuan) ? null : req.QueQuan.Trim();
        entity.NoiThuongTru = string.IsNullOrWhiteSpace(req.NoiThuongTru) ? null : req.NoiThuongTru.Trim();
        entity.ChieuCao = req.ChieuCao;
        entity.NhomMau = string.IsNullOrWhiteSpace(req.NhomMau) ? null : req.NhomMau.Trim();
        entity.DacDiemNhanDang = string.IsNullOrWhiteSpace(req.DacDiemNhanDang) ? null : req.DacDiemNhanDang.Trim();
        entity.SoDienThoai = string.IsNullOrWhiteSpace(req.SoDienThoai) ? null : req.SoDienThoai.Trim();
        entity.NguoiLienHeKhanCap = string.IsNullOrWhiteSpace(req.NguoiLienHeKhanCap) ? null : req.NguoiLienHeKhanCap.Trim();
        entity.SDTLienHeKhanCap = string.IsNullOrWhiteSpace(req.SDTLienHeKhanCap) ? null : req.SDTLienHeKhanCap.Trim();
        if (req.AnhChanDung is not null)
            entity.AnhChanDung = string.IsNullOrWhiteSpace(req.AnhChanDung) ? null : req.AnhChanDung.Trim();
        entity.TrangThai = normalizedStatus;

        await db.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task DeleteAsync(long id)
    {
        if (!string.Equals(
            AccessControl.ScopeOf(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate),
            AuthorizationPolicies.ScopeAll,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ForbiddenException(
                "Chỉ cán bộ Công an có thẩm quyền mới được xóa hồ sơ công dân.",
                AuthorizationPolicies.ResourceMissingPerson,
                AuthorizationPolicies.ActionDelete);
        }

        var entity = await db.Citizens.FirstOrDefaultAsync(x => x.MaCongDan == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ công dân #{id}.");

        var hasMissing = entity.NgaySinh.HasValue && await db.MissingPersons.AnyAsync(x =>
            x.NgaySinh.HasValue &&
            x.NgaySinh.Value.Date == entity.NgaySinh.Value.Date &&
            x.HoTen.ToLower() == entity.HoTen.ToLower());
        if (hasMissing)
            throw new InvalidOperationException("Không thể xóa hồ sơ công dân này vì đang liên kết với hồ sơ người mất tích.");

        db.Citizens.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<CitizenProfileDto> UpdateStatusAsync(long id, string trangThai)
    {
        AccessControl.RequireAny(
            (AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate),
            (AuthorizationPolicies.ResourceBody, AuthorizationPolicies.ActionUpdate));

        var normalized = (trangThai ?? string.Empty).Trim();
        if (normalized is not ("HoatDong" or "MatTich" or "DaMat"))
            throw new ArgumentException("Trạng thái công dân chỉ chấp nhận HoatDong, MatTich hoặc DaMat.", nameof(trangThai));

        var entity = await db.Citizens.FirstOrDefaultAsync(x => x.MaCongDan == id)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ công dân #{id}.");

        entity.TrangThai = normalized;
        await db.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<List<CitizenMatchResultDto>> MatchBodyWithCitizensAsync(long bodyId)
    {
        AccessControl.RequireAny(
            (AuthorizationPolicies.ResourceMatching, AuthorizationPolicies.ActionView),
            (AuthorizationPolicies.ResourceMatching, AuthorizationPolicies.ActionCreate));
        AccessControl.Require(AuthorizationPolicies.ResourceBody, AuthorizationPolicies.ActionView);

        var body = await db.Bodies.AsNoTracking().FirstOrDefaultAsync(x => x.MaHoSoThiThe == bodyId)
            ?? throw new KeyNotFoundException($"Không tìm thấy hồ sơ thi thể #{bodyId}.");

        var citizens = await db.Citizens.AsNoTracking().ToListAsync();
        var results = citizens
            .Select(c => ScoreCandidate(body, c))
            .OrderByDescending(x => x.DiemPhuHop)
            .Take(10)
            .ToList();

        // Kết hợp thêm điểm ảnh AI nếu hồ sơ thi thể và công dân đều có ảnh trên đĩa
        try
        {
            var bodyImgId = await db.Images.AsNoTracking()
                .Where(x => x.MaHoSoThiThe == bodyId && x.TrangThai == "HoatDong")
                .OrderByDescending(x => x.ThoiGianTaiLen)
                .Select(x => (long?)x.MaHinhAnh)
                .FirstOrDefaultAsync();

            if (bodyImgId.HasValue)
            {
                var imageSvc = new ImageService(db);
                var bodyBytes = await imageSvc.DocDuLieuHinhAnhAsync(bodyImgId.Value, coQuyenXemNhayCam: true);
                if (bodyBytes is { Length: > 0 })
                {
                    var root = AppRuntime.Config["Storage:RootPath"] ?? @"D:\DeathManagementStorage";
                    for (var i = 0; i < Math.Min(3, results.Count); i++)
                    {
                        var r = results[i];
                        if (string.IsNullOrWhiteSpace(r.AnhChanDung)) continue;
                        var rel = r.AnhChanDung.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                        var full = Path.IsPathRooted(r.AnhChanDung) ? r.AnhChanDung : Path.Combine(root, rel);
                        if (!File.Exists(full)) continue;

                        var citizenBytes = await File.ReadAllBytesAsync(full);
                        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                        var ai = await AiResultClient.CompareFacesAsync(bodyBytes, $"body_{bodyImgId.Value}.jpg", citizenBytes, Path.GetFileName(full), ct: cts.Token);
                        var aiScore = (decimal)ai.SimilarityScore;
                        var combined = Math.Round(r.DiemPhuHop * 0.75m + aiScore * 0.25m, 1);
                        var level = combined >= 75m ? "UuTien" : combined >= 55m ? "CanXacMinh" : combined >= 35m ? "CoKhaNang" : "Thap";
                        results[i] = r with
                        {
                            DiemPhuHop = combined,
                            MucDoPhuHop = level,
                            LyDoKhop = $"{r.LyDoKhop}; AI ảnh {ai.SimilarityScore:0.#}%"
                        };
                    }
                    results = results.OrderByDescending(x => x.DiemPhuHop).ToList();
                }
            }
        }
        catch { /* Nếu AI Service chưa bật, giữ nguyên điểm đối chiếu hồ sơ văn bản */ }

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

