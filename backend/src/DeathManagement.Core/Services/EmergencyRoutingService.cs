using System.Data;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Entities;
using DeathManagement.API.Helpers;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

public sealed record NearestAgencyMatch(
    int MaCoQuan,
    string TenDonVi,
    string DiaBan,
    string SoDienThoai,
    decimal ViDo,
    decimal KinhDo,
    double KhoangCachKm);

public sealed record EmergencyIncidentRequest(
    double? ViDo,
    double? KinhDo,
    string? TieuDe = null,
    string? NoiDung = null,
    string? DiaDiem = null,
    string? HoTenNguoiBao = null,
    string? SoDienThoaiNguoiBao = null,
    int MaLoaiTinBao = 1,
    DateTime? ThoiGianXayRa = null,
    bool AnDanh = false);

public sealed record EmergencyIncidentResponse(
    int MaTinBao,
    string MaTin,
    string TieuDe,
    string DiaDiem,
    DateTime ThoiGianXayRa,
    string MucDoUuTien,
    NearestAgencyMatch? CoQuanTiepNhan,
    int SoAnhDaTaiLen,
    int SoThongBaoDaGui,
    string ThongBao);

/// <summary>
/// Định tuyến tin báo khẩn cấp đến cơ quan tiếp nhận gần nhất theo GPS (Haversine) và phát thông báo khẩn.
/// </summary>
public sealed class EmergencyRoutingService(ApplicationDbContext db, INotificationService? notificationService = null)
{
    public async Task<NearestAgencyMatch?> FindNearestAgencyAsync(
        double viDo,
        double kinhDo,
        CancellationToken ct = default)
    {
        if (!GeoDistanceHelper.IsValidCoordinate(viDo, kinhDo))
            throw new ArgumentOutOfRangeException(nameof(viDo), "Tọa độ GPS không hợp lệ (Vĩ độ [-90, 90], Kinh độ [-180, 180]).");

        var agencies = await db.ReceivingAgencies
            .AsNoTracking()
            .Where(a => a.TrangThai)
            .ToListAsync(ct);

        if (agencies.Count == 0)
            return null;

        return agencies
            .Select(a => new NearestAgencyMatch(
                a.MaCoQuan,
                a.TenDonVi,
                a.DiaBan,
                a.SoDienThoai,
                a.ViDo,
                a.KinhDo,
                GeoDistanceHelper.CalculateHaversineKm(viDo, kinhDo, (double)a.ViDo, (double)a.KinhDo)))
            .OrderBy(m => m.KhoangCachKm)
            .ThenBy(m => m.MaCoQuan)
            .First();
    }

    public async Task<EmergencyIncidentResponse> SubmitEmergencyAsync(
        EmergencyIncidentRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var hasGps = request.ViDo.HasValue && request.KinhDo.HasValue;
        if (request.ViDo.HasValue != request.KinhDo.HasValue)
            throw new ArgumentException("Cần gửi đủ cả Vĩ độ và Kinh độ, hoặc bỏ trống cả hai khi không có GPS.");
        if (hasGps && !GeoDistanceHelper.IsValidCoordinate(request.ViDo!.Value, request.KinhDo!.Value))
            throw new ArgumentException("Tọa độ GPS không hợp lệ (Vĩ độ [-90, 90], Kinh độ [-180, 180]).");

        // Người dùng từ chối GPS -> không định tuyến theo khoảng cách, để cán bộ trực ban phân công thủ công.
        var nearest = hasGps
            ? await FindNearestAgencyAsync(request.ViDo!.Value, request.KinhDo!.Value, ct)
            : null;
        var thoiGian = request.ThoiGianXayRa ?? DateTime.Now;
        var tieuDe = string.IsNullOrWhiteSpace(request.TieuDe)
            ? "Tin báo khẩn cấp phát hiện hiện trường"
            : request.TieuDe.Trim();
        if (tieuDe.Length > 200) tieuDe = tieuDe[..200];

        var gpsText = hasGps
            ? $"GPS ({request.ViDo!.Value.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)}, {request.KinhDo!.Value.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)})"
            : "Không có GPS (người báo từ chối chia sẻ vị trí)";
        var diaDiem = string.IsNullOrWhiteSpace(request.DiaDiem)
            ? gpsText
            : $"{request.DiaDiem.Trim()} [{gpsText}]";
        if (diaDiem.Length > 500) diaDiem = diaDiem[..500];

        var noiDung = string.IsNullOrWhiteSpace(request.NoiDung)
            ? $"Tin báo khẩn cấp gửi từ hiện trường tại {gpsText}."
            : request.NoiDung.Trim();

        var loaiTinBao = request.MaLoaiTinBao > 0 ? request.MaLoaiTinBao : 1;
        var hoTen = request.AnDanh || string.IsNullOrWhiteSpace(request.HoTenNguoiBao) ? null : request.HoTenNguoiBao.Trim();
        var sdt = request.AnDanh || string.IsNullOrWhiteSpace(request.SoDienThoaiNguoiBao) ? null : request.SoDienThoaiNguoiBao.Trim();
        long? uid = AccessControl.UserId;

        var nguonTin = "NguoiDan";
        var mucDoUuTien = "KhanCap";
        int maTinBao;
        if (uid.HasValue && AccessControl.Can(AuthorizationPolicies.ResourceIncident, AuthorizationPolicies.ActionCreate))
        {
            var pMa = new SqlParameter("@MaTinBaoMoi", SqlDbType.Int) { Direction = ParameterDirection.Output };
            await db.Database.ExecuteSqlInterpolatedAsync($@"EXEC dbo.sp_TaoTinBao
                {loaiTinBao}, {tieuDe}, {noiDung}, {thoiGian}, {diaDiem},
                {nguonTin}, {hoTen}, {sdt}, {uid}, {mucDoUuTien}, {pMa} OUTPUT", ct);

            if (pMa.Value is null or DBNull)
                throw new InvalidOperationException("Thủ tục tạo tin báo không trả về mã tin báo.");
            maTinBao = Convert.ToInt32(pMa.Value, System.Globalization.CultureInfo.InvariantCulture);
        }
        else
        {
            // SOS 1 chạm không cần đăng nhập: sp_TaoTinBao bắt buộc tài khoản có quyền INCIDENT:CREATE
            // (NULL -> THROW 50403) nên khách vãng lai phải đi luồng thêm trực tiếp không gắn tài khoản.
            maTinBao = await TinBaoService.InsertTinBaoKhongTaiKhoanAsync(db,
                loaiTinBao, tieuDe, noiDung, thoiGian, diaDiem, hoTen, sdt, mucDoUuTien,
                hasGps ? null : "Người báo không chia sẻ GPS - cần cán bộ trực ban phân công thủ công.", ct);
        }

        var maTin = GuiTinBaoRequest.FormatMaTin(maTinBao);

        if (nearest != null)
        {
            await db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE dbo.TinBao
                SET MaCoQuanTiepNhan = {nearest.MaCoQuan}, MucDoUuTien = N'KhanCap'
                WHERE MaTinBao = {maTinBao}", ct);
        }

        var notifier = notificationService ?? new NotificationService(db);
        var agencyInfo = nearest != null
            ? $"Đơn vị tiếp nhận gần nhất: {nearest.TenDonVi} ({nearest.KhoangCachKm:F2} km, SĐT: {nearest.SoDienThoai})."
            : "Chưa tìm thấy cơ quan tiếp nhận đang hoạt động.";
        var alertMsg = $"[KHẨN CẤP] Tin báo {maTin} tại {diaDiem}. {agencyInfo}";
        var sentCount = await notifier.NotifyRolesAsync(["CONG_AN", "CONG_AN_DUYET", "ADMIN"], alertMsg, ct);

        return new EmergencyIncidentResponse(
            maTinBao,
            maTin,
            tieuDe,
            diaDiem,
            thoiGian,
            "KhanCap",
            nearest,
            0,
            sentCount,
            nearest != null
                ? $"Đã tiếp nhận tin báo khẩn cấp {maTin} và chuyển ngay tới {nearest.TenDonVi} (cách {nearest.KhoangCachKm:F2} km)."
                : $"Đã tiếp nhận tin báo khẩn cấp {maTin}.");
    }
}
