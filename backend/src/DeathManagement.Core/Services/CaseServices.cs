using System.Data;
using DeathManagement.API.DTOs.TinBao;
using Microsoft.Data.SqlClient;
using DeathManagement.API.Data;
using DeathManagement.API.Security;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Services;

public class TinBaoService(ApplicationDbContext db)
{
    /// <summary>Cán bộ xử lý tin báo (DaTiepNhan / TuChoi / YeuCauBoSung / DangXacMinh / DaXuLy)</summary>
    public async Task XuLyTinBaoAsync(int maTinBao, string? quyetDinh, string? phanHoiNguoiBao = null)
    {
        AccessControl.Require(ResourceIncident, ActionConfirm);
        var uid = AccessControl.UserId!.Value;           // lấy từ token, không nhận từ UI
        await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_XuLyTinBao {maTinBao}, {uid}, {quyetDinh}, {phanHoiNguoiBao}");
    }

    public async Task<int> GuiTinBaoAsync(GuiTinBaoRequest req)
    {
        ArgumentNullException.ThrowIfNull(req);
        AccessControl.Require(ResourceIncident, ActionCreate);

        var validationErrors = req.Validate();
        if (validationErrors.Count > 0)
            throw new ArgumentException(string.Join(Environment.NewLine, validationErrors), nameof(req));

        var uid = AccessControl.UserId!.Value;
        var nguon = AccessControl.RoleCode == RoleCitizen ? "NguoiDan" : "CanBo";
        var diaDiem = req.BuildFullAddress();
        var hoTen = req.AnDanh ? null : NormalizeOptional(req.HoTenNguoiBao);
        var soDienThoai = req.AnDanh ? null : NormalizeOptional(req.SoDienThoaiNguoiBao);

        var pMa = new SqlParameter("@MaTinBaoMoi", SqlDbType.Int) { Direction = ParameterDirection.Output };
        await db.Database.ExecuteSqlInterpolatedAsync($@"EXEC dbo.sp_TaoTinBao
        {req.MaLoaiTinBao}, {req.TieuDe.Trim()}, {req.NoiDung.Trim()}, {req.ThoiGianXayRa}, {diaDiem},
        {nguon}, {hoTen}, {soDienThoai}, {uid}, {req.MucDoUuTien.Trim()}, {pMa} OUTPUT");

        if (pMa.Value is null or DBNull)
            throw new InvalidOperationException("Thủ tục tạo tin báo không trả về mã tin báo.");

        return Convert.ToInt32(pMa.Value, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Tiếp nhận tin báo công khai / khẩn cấp từ khách vãng lai (không yêu cầu đăng nhập).
    /// </summary>
    public async Task<int> GuiTinBaoCongKhaiAsync(GuiTinBaoRequest req, string? ghiChuXuLy = null)
    {
        ArgumentNullException.ThrowIfNull(req);

        var validationErrors = req.Validate();
        if (validationErrors.Count > 0)
            throw new ArgumentException(string.Join(Environment.NewLine, validationErrors), nameof(req));

        var diaDiem = req.BuildFullAddress();
        var hoTen = req.AnDanh ? null : NormalizeOptional(req.HoTenNguoiBao);
        var soDienThoai = req.AnDanh ? null : NormalizeOptional(req.SoDienThoaiNguoiBao);
        var ghiChu = NormalizeOptional(ghiChuXuLy);

        var maTinBao = await db.Database.SqlQuery<int>($"""
            INSERT INTO dbo.TinBao (
                MaLoaiTinBao, TieuDe, NoiDung, ThoiGianXayRa, DiaDiem, NguonTin,
                HoTenNguoiBao, SoDienThoaiNguoiBao, MaTaiKhoanTiepNhan, MucDoUuTien, GhiChuXuLy)
            OUTPUT INSERTED.MaTinBao AS [Value]
            VALUES (
                {req.MaLoaiTinBao}, {req.TieuDe.Trim()}, {req.NoiDung.Trim()}, {req.ThoiGianXayRa},
                {diaDiem}, N'NguoiDan', {hoTen}, {soDienThoai}, NULL, {req.MucDoUuTien.Trim()}, {ghiChu})
            """).SingleAsync();

        return maTinBao;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public async Task<List<LoaiTinBaoDto>> LayLoaiTinBaoAsync()
    {
        AccessControl.RequireAny((ResourceIncident, ActionView), (ResourceIncident, ActionCreate));
        return await db.Database.SqlQuery<LoaiTinBaoDto>(
            $"SELECT MaLoaiTinBao, TenLoaiTinBao FROM dbo.LoaiTinBao WHERE TrangThai = 1 ORDER BY MaLoaiTinBao")
            .ToListAsync();
    }

    /// <summary>
    /// Lấy danh sách tin báo có phân trang và lọc đa tiêu chí cho cán bộ (Task 10.6).
    /// Hỗ trợ lọc theo Loại tin báo, Nguồn tin, Mức độ ưu tiên, Trạng thái và tìm kiếm không dấu theo MaTin/Tiêu đề.
    /// </summary>
    public async Task<IncidentPagedResultDto> LayDanhSachTinBaoAsync(IncidentFilterRequest filter)
    {
        AccessControl.RequireAny((ResourceIncident, ActionView), (ResourceIncident, ActionCreate));

        var scope = AccessControl.ScopeOf(ResourceIncident, ActionView)
            ?? AccessControl.ScopeOf(ResourceIncident, ActionCreate);
        var isOwnOnly = scope == ScopeOwn;
        var uid = AccessControl.UserId ?? 0;

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var offset = (page - 1) * pageSize;

        var kw = string.IsNullOrWhiteSpace(filter.Keyword) ? null : filter.Keyword.Trim();
        var kwPattern = kw == null ? null : $"%{EscapeLike(kw)}%";
        var nguon = string.IsNullOrWhiteSpace(filter.NguonTin) ? null : filter.NguonTin.Trim();
        var uuTien = string.IsNullOrWhiteSpace(filter.MucDoUuTien) ? null : filter.MucDoUuTien.Trim();
        var trangThai = string.IsNullOrWhiteSpace(filter.TrangThai) ? null : filter.TrangThai.Trim();
        var maLoai = filter.MaLoaiTinBao is > 0 ? filter.MaLoaiTinBao : null;

        var total = await db.Database.SqlQuery<int>($"""
            SELECT COUNT(*) AS [Value]
            FROM dbo.TinBao t
            WHERE ({isOwnOnly} = 0 OR t.MaTaiKhoanTiepNhan = {uid})
              AND ({maLoai} IS NULL OR t.MaLoaiTinBao = {maLoai})
              AND ({nguon} IS NULL OR t.NguonTin = {nguon})
              AND ({uuTien} IS NULL OR t.MucDoUuTien = {uuTien})
              AND ({trangThai} IS NULL OR t.TrangThai = {trangThai})
              AND ({kwPattern} IS NULL
                   OR t.MaTin COLLATE Latin1_General_100_CI_AI LIKE {kwPattern} ESCAPE '\'
                   OR t.TieuDe COLLATE Latin1_General_100_CI_AI LIKE {kwPattern} ESCAPE '\')
            """).SingleAsync();

        var items = await db.Database.SqlQuery<IncidentListItemDto>($"""
            SELECT t.MaTinBao, t.MaTin, t.MaLoaiTinBao, l.TenLoaiTinBao,
                   t.TieuDe, t.DiaDiem, t.ThoiGianXayRa, t.NguonTin,
                   t.HoTenNguoiBao, t.SoDienThoaiNguoiBao,
                   t.MucDoUuTien, t.TrangThai, t.NgayTiepNhan, t.NgayCapNhat
            FROM dbo.TinBao t
            INNER JOIN dbo.LoaiTinBao l ON l.MaLoaiTinBao = t.MaLoaiTinBao
            WHERE ({isOwnOnly} = 0 OR t.MaTaiKhoanTiepNhan = {uid})
              AND ({maLoai} IS NULL OR t.MaLoaiTinBao = {maLoai})
              AND ({nguon} IS NULL OR t.NguonTin = {nguon})
              AND ({uuTien} IS NULL OR t.MucDoUuTien = {uuTien})
              AND ({trangThai} IS NULL OR t.TrangThai = {trangThai})
              AND ({kwPattern} IS NULL
                   OR t.MaTin COLLATE Latin1_General_100_CI_AI LIKE {kwPattern} ESCAPE '\'
                   OR t.TieuDe COLLATE Latin1_General_100_CI_AI LIKE {kwPattern} ESCAPE '\')
            ORDER BY t.MaTinBao DESC
            OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY
            """).ToListAsync();

        return new IncidentPagedResultDto
        {
            Items = items,
            TotalCount = total,
            PageIndex = page,
            PageSize = pageSize,
            TotalPages = Math.Max(1, (int)Math.Ceiling((double)total / pageSize))
        };
    }

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\")
             .Replace("%", "\\%")
             .Replace("_", "\\_")
             .Replace("[", "\\[");
}

public class HoSoThiTheService(ApplicationDbContext db)
{
    public async Task XepViTriAsync(long maHoSoThiThe, int maViTri)
    {
        AccessControl.Require(ResourceStorage, ActionUpdate);
        var uid = AccessControl.UserId!.Value;

        var storageSvc = new StorageService(new Repositories.StorageRepository(db));
        var capacity = await storageSvc.CheckCapacityAsync(maViTri);
        if (!capacity.ConCho)
            throw new InvalidOperationException(capacity.ThongBao);

        await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_XepViTri {maHoSoThiThe}, {maViTri}, {uid}");
    }

    public async Task DongHoSoAsync(long maHoSoThiThe)
    {
        AccessControl.Require(ResourceBody, ActionUpdate);
        var uid = AccessControl.UserId!.Value;
        await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_DongHoSoThiThe {maHoSoThiThe}, {uid}");
    }

    public async Task MoLaiHoSoAsync(long maHoSoThiThe, string lyDo)
    {
        AccessControl.Require(ResourceBody, ActionUpdate);
        var uid = AccessControl.UserId!.Value;
        await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_MoLaiHoSoThiThe {maHoSoThiThe}, {uid}, {lyDo}");
    }
    // Khi viết LapHoSoAsync / XemHoSoAsync: AccessControl.Require(ResourceBody, ActionCreate / ActionView)
    // Quyền BODY:VIEW dạng PARTIAL (NHA_XAC): cần lọc thêm theo hồ sơ được phân công khi có dữ liệu phân công.
}
