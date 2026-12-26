using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Services;

public class AuthService(ApplicationDbContext db) : IAuthService
{
    private const int SoLanSaiToiDa = 5;     // sai 5 lần -> khóa
    private const int PhutKhoa = 15;         // khóa 15 phút
    private const string HoatDong = "HoatDong";
    private const string KhoaTam = "KhoaTam";

    private const string ThongBaoSai = "Sai tên đăng nhập hoặc mật khẩu.";
    private const string ThongBaoKhoa = "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên để được mở khóa.";

    public async Task<(KetQuaDangNhap Ket, LoginResponse? TaiKhoan, string? ThongBao)> DangNhapAsync(
        string tenDangNhap, string matKhau, string? donVi = null)
    {
        var u = tenDangNhap.Trim();
        var ten = u.Length > 100 ? u[..100] : u;
        var now = DateTime.Now;   // cùng kiểu giờ với SYSDATETIME() của SQL Server

        // Cho phép đăng nhập bằng Tên đăng nhập / Mã cán bộ, Email, CCCD hoặc Số điện thoại
        var tk = await db.Users.Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.TenDangNhap == u || x.Email == u || x.CCCD == u || x.SoDienThoai == u);

        // 1. Không tồn tại: trả thông báo chung, không lộ tài khoản có tồn tại hay không
        if (tk is null)
        {
            await GhiNhatKyAsync(null, $"That bai (khong ton tai): {ten}");
            return (KetQuaDangNhap.SaiThongTin, null, ThongBaoSai);
        }

        // 2. Đang bị khóa tạm do nhập sai
        if (tk.TrangThai == KhoaTam && tk.KhoaDenThoiDiem is DateTime den)
        {
            if (den > now)
            {
                await GhiNhatKyAsync(tk.MaTaiKhoan, $"Bi tu choi (dang khoa tam): {ten}");
                return (KetQuaDangNhap.TamKhoa, null, ThongBaoKhoaTam(den, now));
            }
            // Hết hạn khóa -> tự mở lại (được lưu ở bước bên dưới)
            tk.TrangThai = HoatDong;
            tk.SoLanDangNhapSai = 0;
            tk.KhoaDenThoiDiem = null;
        }

        // 3. Sai mật khẩu
        if (!KiemTraMatKhau(matKhau, tk.MatKhauHash))
        {
            string? thongBao = ThongBaoSai;
            var ket = KetQuaDangNhap.SaiThongTin;

            if (tk.TrangThai == HoatDong)   // tài khoản đã bị Admin khóa thì không đếm
            {
                tk.SoLanDangNhapSai++;
                if (tk.SoLanDangNhapSai >= SoLanSaiToiDa)
                {
                    tk.TrangThai = KhoaTam;
                    tk.KhoaDenThoiDiem = now.AddMinutes(PhutKhoa);
                    tk.SoLanDangNhapSai = 0;
                    ket = KetQuaDangNhap.TamKhoa;
                    thongBao = ThongBaoKhoaTam(tk.KhoaDenThoiDiem.Value, now);
                }
                await db.SaveChangesAsync();
            }

            await GhiNhatKyAsync(tk.MaTaiKhoan, $"That bai (sai mat khau): {ten}");
            return (ket, null, thongBao);
        }

        // 4. Đúng mật khẩu nhưng tài khoản bị khóa hẳn (Khoa) hoặc khóa tạm không thời hạn
        if (tk.TrangThai != HoatDong)
        {
            await GhiNhatKyAsync(tk.MaTaiKhoan, $"Tai khoan bi khoa: {ten}");
            return (KetQuaDangNhap.TaiKhoanKhoa, null, ThongBaoKhoa);
        }

        // 4b. Kiểm tra đơn vị công tác đối với tài khoản cán bộ (không áp dụng cho Người dân)
        var roleCode = AuthorizationPolicies.ResolveRoleCode(tk.Role?.TenVaiTro);
        var (donViHopLe, thongBaoDonVi) = KiemTraDonViHopLe(roleCode, tk.DonVi, donVi);
        if (!donViHopLe)
        {
            await GhiNhatKyAsync(tk.MaTaiKhoan, $"That bai (sai don vi {donVi}): {ten}");
            return (KetQuaDangNhap.SaiThongTin, null, thongBaoDonVi);
        }

        // 5. Thành công
        tk.SoLanDangNhapSai = 0;
        tk.KhoaDenThoiDiem = null;
        tk.LanDangNhapCuoi = now;
        // Nâng cấp hash cũ (SHA-256 không muối từ seed) lên PBKDF2 ngay khi đăng nhập đúng
        if (PasswordHasher.NeedsRehash(tk.MatKhauHash))
            tk.MatKhauHash = PasswordHasher.HashPassword(matKhau);
        await db.SaveChangesAsync();

        await GhiNhatKyAsync(tk.MaTaiKhoan, $"Thanh cong: {ten}");

        var token = JwtTokenService.CreateToken(tk.MaTaiKhoan, tk.TenDangNhap, tk.HoTen, roleCode, tk.DonVi);
        return (KetQuaDangNhap.ThanhCong,
            new LoginResponse(tk.MaTaiKhoan, tk.TenDangNhap, tk.HoTen, tk.Role?.TenVaiTro ?? "", tk.DonVi, roleCode, token),
            null);
    }

    public async Task<(bool Success, string Message, LoginResponse? TaiKhoan)> DangKyCongDanAsync(
        RegisterCitizenRequest req)
    {
        var cccd = req.CCCD.Trim();
        var hoTen = req.HoTen.Trim();
        var sdt = string.IsNullOrWhiteSpace(req.SoDienThoai) ? null : req.SoDienThoai.Trim();
        var email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim();

        if (cccd.Length != 12 || !cccd.All(char.IsDigit))
            return (false, "Số CCCD phải gồm đúng 12 chữ số.", null);
        if (string.IsNullOrWhiteSpace(hoTen))
            return (false, "Vui lòng nhập họ và tên.", null);
        if (sdt is null && email is null)
            return (false, "Vui lòng nhập ít nhất Số điện thoại hoặc Email để liên hệ.", null);
        if (string.IsNullOrEmpty(req.MatKhau) || req.MatKhau.Length < 6)
            return (false, "Mật khẩu phải từ 6 ký tự trở lên.", null);

        if (await db.Users.AnyAsync(x => x.TenDangNhap == cccd || x.CCCD == cccd))
            return (false, "Số CCCD này đã được đăng ký tài khoản.", null);
        if (sdt is not null && await db.Users.AnyAsync(x => x.SoDienThoai == sdt))
            return (false, "Số điện thoại này đã được sử dụng.", null);
        if (email is not null && await db.Users.AnyAsync(x => x.Email == email))
            return (false, "Email này đã được sử dụng.", null);

        var roles = await db.Roles.ToListAsync();
        var citizenRole = roles.FirstOrDefault(r =>
            AuthorizationPolicies.ResolveRoleCode(r.TenVaiTro) == AuthorizationPolicies.RoleCitizen);
        if (citizenRole is null)
            return (false, "Không tìm thấy vai trò Người dân trong hệ thống.", null);

        var now = DateTime.Now;
        var user = new User
        {
            TenDangNhap = cccd,
            CCCD = cccd,
            HoTen = hoTen,
            SoDienThoai = sdt,
            Email = email,
            MatKhauHash = PasswordHasher.HashPassword(req.MatKhau),
            MaVaiTro = citizenRole.MaVaiTro,
            Role = citizenRole,
            TrangThai = HoatDong,
            LanDangNhapCuoi = now
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        await GhiNhatKyAsync(user.MaTaiKhoan, $"Dang ky cong dan (CCCD): {cccd}");

        var token = JwtTokenService.CreateToken(
            user.MaTaiKhoan, user.TenDangNhap, user.HoTen, AuthorizationPolicies.RoleCitizen, null);
        return (true, "Đăng ký tài khoản công dân thành công.",
            new LoginResponse(user.MaTaiKhoan, user.TenDangNhap, user.HoTen, citizenRole.TenVaiTro, null, AuthorizationPolicies.RoleCitizen, token));
    }

    public async Task<(bool Success, int StatusCode, string Message, OtpRequestResultDto? Data)> RequestOtpAsync(OtpRequestDto req)
    {
        var identifier = !string.IsNullOrWhiteSpace(req.Cccd)
            ? req.Cccd.Trim()
            : (req.TenDangNhap ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(identifier))
            return (false, 400, "Vui lòng nhập số CCCD hoặc tên đăng nhập.", null);

        var tk = await db.Users.Include(x => x.Role)
            .FirstOrDefaultAsync(x =>
                x.CCCD == identifier ||
                x.TenDangNhap == identifier ||
                x.SoDienThoai == identifier ||
                x.Email == identifier);

        if (tk is null)
            return (false, 404, "Không tìm thấy tài khoản tương ứng với thông tin đã nhập.", null);

        if (tk.TrangThai == "Khoa")
            return (false, 423, ThongBaoKhoa, null);

        if (tk.TrangThai == KhoaTam && tk.KhoaDenThoiDiem is DateTime den && den > DateTime.Now)
            return (false, 423, ThongBaoKhoaTam(den, DateTime.Now), null);

        var otp = OtpChallengeStore.IssueOtp(tk.MaTaiKhoan);
        var masked = OtpChallengeStore.MaskPhone(tk.SoDienThoai);
        await GhiNhatKyAsync(tk.MaTaiKhoan, $"Yeu cau OTP: {tk.TenDangNhap}");

        var msg = $"Mã OTP 6 số (mô phỏng nội bộ: {otp}) đã được tạo cho SĐT {masked}, hiệu lực {OtpChallengeStore.OtpExpirySeconds} giây.";
        return (true, 200, msg, new OtpRequestResultDto(masked, OtpChallengeStore.OtpExpirySeconds, msg, otp));
    }

    public async Task<(bool Success, int StatusCode, string Message, OtpVerifyResultDto? Data)> VerifyOtpAsync(OtpVerifyDto req)
    {
        var identifier = !string.IsNullOrWhiteSpace(req.Cccd)
            ? req.Cccd.Trim()
            : (req.TenDangNhap ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(identifier))
            return (false, 400, "Vui lòng nhập số CCCD hoặc tên đăng nhập.", null);

        if (string.IsNullOrWhiteSpace(req.Otp) || req.Otp.Trim().Length != 6 || !req.Otp.Trim().All(char.IsDigit))
            return (false, 400, "Mã OTP phải gồm đúng 6 chữ số.", null);

        var tk = await db.Users.Include(x => x.Role)
            .FirstOrDefaultAsync(x =>
                x.CCCD == identifier ||
                x.TenDangNhap == identifier ||
                x.SoDienThoai == identifier ||
                x.Email == identifier);

        if (tk is null)
            return (false, 404, "Không tìm thấy tài khoản tương ứng.", null);

        if (tk.TrangThai == "Khoa")
            return (false, 423, ThongBaoKhoa, null);

        var (valid, err) = OtpChallengeStore.ValidateOtp(tk.MaTaiKhoan, req.Otp);
        if (!valid)
            return (false, 401, err, null);

        var needSetPassword = string.Equals(req.Purpose, "set_password", StringComparison.OrdinalIgnoreCase)
            || string.Equals(req.Purpose, "forgot_password", StringComparison.OrdinalIgnoreCase)
            || tk.LanDangNhapCuoi is null;

        if (needSetPassword)
        {
            var tempToken = OtpChallengeStore.IssueTempToken(tk.MaTaiKhoan);
            await GhiNhatKyAsync(tk.MaTaiKhoan, $"Xac thuc OTP dat mat khau: {tk.TenDangNhap}");
            return (true, 200, "Xác thực OTP thành công. Vui lòng thiết lập mật khẩu mới.",
                new OtpVerifyResultDto("set_password", tempToken, null, null));
        }

        tk.SoLanDangNhapSai = 0;
        tk.KhoaDenThoiDiem = null;
        tk.LanDangNhapCuoi = DateTime.Now;
        await db.SaveChangesAsync();
        await GhiNhatKyAsync(tk.MaTaiKhoan, $"Dang nhap OTP thanh cong: {tk.TenDangNhap}");

        var roleCode = AuthorizationPolicies.ResolveRoleCode(tk.Role?.TenVaiTro);
        var token = JwtTokenService.CreateToken(tk.MaTaiKhoan, tk.TenDangNhap, tk.HoTen, roleCode, tk.DonVi);
        var userDto = new LoginResponse(tk.MaTaiKhoan, tk.TenDangNhap, tk.HoTen, tk.Role?.TenVaiTro ?? "", tk.DonVi, roleCode, token);
        return (true, 200, "Đăng nhập bằng OTP thành công.",
            new OtpVerifyResultDto("login", null, token, userDto));
    }

    public async Task<(bool Success, int StatusCode, string Message, LoginResponse? TaiKhoan)> SetPasswordWithTempTokenAsync(SetPasswordDto req)
    {
        if (string.IsNullOrWhiteSpace(req.TempToken))
            return (false, 400, "Phiên đặt lại mật khẩu không hợp lệ.", null);

        if (string.IsNullOrEmpty(req.MatKhauMoi) || req.MatKhauMoi.Length < 6)
            return (false, 400, "Mật khẩu mới phải từ 6 ký tự trở lên.", null);

        var uid = OtpChallengeStore.ConsumeTempToken(req.TempToken);
        if (uid is null)
            return (false, 401, "Phiên xác thực OTP đã hết hạn hoặc không hợp lệ. Vui lòng thực hiện lại.", null);

        var tk = await db.Users.Include(x => x.Role).FirstOrDefaultAsync(x => x.MaTaiKhoan == uid.Value);
        if (tk is null)
            return (false, 404, "Không tìm thấy tài khoản.", null);

        if (tk.TrangThai == "Khoa")
            return (false, 423, ThongBaoKhoa, null);

        tk.MatKhauHash = PasswordHasher.HashPassword(req.MatKhauMoi);
        tk.SoLanDangNhapSai = 0;
        tk.KhoaDenThoiDiem = null;
        if (tk.TrangThai == KhoaTam) tk.TrangThai = HoatDong;
        tk.LanDangNhapCuoi = DateTime.Now;
        tk.NgayCapNhat = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await GhiNhatKyAsync(tk.MaTaiKhoan, $"Dat mat khau qua OTP: {tk.TenDangNhap}");

        var roleCode = AuthorizationPolicies.ResolveRoleCode(tk.Role?.TenVaiTro);
        var token = JwtTokenService.CreateToken(tk.MaTaiKhoan, tk.TenDangNhap, tk.HoTen, roleCode, tk.DonVi);
        var dto = new LoginResponse(tk.MaTaiKhoan, tk.TenDangNhap, tk.HoTen, tk.Role?.TenVaiTro ?? "", tk.DonVi, roleCode, token);
        return (true, 200, "Thiết lập mật khẩu thành công.", dto);
    }

    public static (bool HopLe, string? ThongBao) KiemTraDonViHopLe(
        string roleCode, string? accountDonVi, string? requestDonVi)
    {
        if (roleCode == AuthorizationPolicies.RoleCitizen
            || string.IsNullOrWhiteSpace(requestDonVi)
            || requestDonVi.Contains("Người dân", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(accountDonVi))
        {
            return (true, null);
        }

        if (string.Equals(accountDonVi.Trim(), requestDonVi.Trim(), StringComparison.OrdinalIgnoreCase))
            return (true, null);

        return (false, $"Tài khoản cán bộ không thuộc đơn vị '{requestDonVi.Trim()}'. Vui lòng chọn đúng đơn vị công tác.");
    }

    // Hash sai định dạng thì coi như sai mật khẩu, không để form văng lỗi
    private static bool KiemTraMatKhau(string matKhau, string hash)
    {
        try { return PasswordHasher.Verify(matKhau, hash); }
        catch (FormatException) { return false; }
    }

    private static string ThongBaoKhoaTam(DateTime den, DateTime now)
    {
        var phut = Math.Max(1, (int)Math.Ceiling((den - now).TotalMinutes));
        return $"Tài khoản bị khóa tạm thời do nhập sai mật khẩu quá {SoLanSaiToiDa} lần. Vui lòng thử lại sau {phut} phút.";
    }

    // Dùng thủ tục sp_GhiNhatKy có sẵn trong 06_procedures.sql
    private Task GhiNhatKyAsync(long? maTaiKhoan, string doiTuong)
    {
        if (!db.Database.IsRelational())
            return Task.CompletedTask;
        var hanhDong = "DangNhap";
        return db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_GhiNhatKy {hanhDong}, {doiTuong}, {maTaiKhoan}");
    }
}
