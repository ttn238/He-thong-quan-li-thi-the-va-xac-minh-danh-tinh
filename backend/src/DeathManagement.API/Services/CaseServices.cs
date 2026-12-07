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
        AccessControl.Require(ResourceIncident, ActionCreate);
        var uid = AccessControl.UserId!.Value;
        var nguon = AccessControl.RoleCode == RoleCitizen ? "NguoiDan" : "CanBo";

        var pMa = new SqlParameter("@MaTinBaoMoi", SqlDbType.Int) { Direction = ParameterDirection.Output };
        await db.Database.ExecuteSqlInterpolatedAsync($@"EXEC sp_TaoTinBao
        {req.MaLoaiTinBao}, {req.TieuDe}, {req.NoiDung}, {req.ThoiGianXayRa}, {req.DiaDiem},
        {nguon}, {req.HoTenNguoiBao}, {req.SoDienThoaiNguoiBao}, {uid}, {req.MucDoUuTien}, {pMa} OUTPUT");
        return (int)pMa.Value;
    }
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
