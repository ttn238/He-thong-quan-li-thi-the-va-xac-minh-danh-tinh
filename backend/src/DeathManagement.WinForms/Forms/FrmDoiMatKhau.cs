using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Forms;

public partial class FrmDoiMatKhau : Form
{
    public FrmDoiMatKhau()
    {
        InitializeComponent();
        FormUi.Configure(this);
        lblSub.Text = $"Tài khoản: {Session.TaiKhoan?.TenDangNhap} ({Session.TaiKhoan?.HoTen})";

        pnlCard.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
        };
        foreach (var box in new[] { pnlCu, pnlMoi, pnlXn })
        {
            box.Paint += (_, e) =>
            {
                using var pen = new Pen(UITheme.Line);
                e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
            };
        }

        btnHuy.FlatAppearance.BorderColor = UITheme.Line;
        btnXacNhan.Click += async (_, _) => await XuLyDoiMatKhau();
        btnHuy.Click += (_, _) => Close();
    }

    private async Task XuLyDoiMatKhau()
    {
        lblThongBao.Visible = false;

        var cu = txtMatKhauCu.Text;
        var moi = txtMatKhauMoi.Text;
        var xn = txtXacNhan.Text;

        if (string.IsNullOrEmpty(cu) || string.IsNullOrEmpty(moi) || string.IsNullOrEmpty(xn))
        {
            HienLoi("Vui lòng nhập đầy đủ các trường mật khẩu.");
            return;
        }

        if (moi.Length < 6)
        {
            HienLoi("Mật khẩu mới phải có tối thiểu 6 ký tự.");
            return;
        }

        if (moi != xn)
        {
            HienLoi("Mật khẩu xác nhận không khớp với mật khẩu mới.");
            return;
        }

        btnXacNhan.Enabled = false;
        btnXacNhan.Text = "ĐANG XỬ LÝ...";

        try
        {
            if (WinFormsApiClient.HasApiConfigured && WinFormsApiClient.HasToken)
            {
                await WinFormsApiClient.ChangePasswordAsync(new ChangePasswordRequest
                {
                    MatKhauCu = cu,
                    MatKhauMoi = moi
                });
            }
            else
            {
                using var db = Program.NewDb();
                var maTaiKhoan = Session.TaiKhoan?.MaTaiKhoan;
                if (maTaiKhoan == null)
                {
                    HienLoi("Không xác định được phiên làm việc.");
                    return;
                }

                var user = await db.Users.FirstOrDefaultAsync(x => x.MaTaiKhoan == maTaiKhoan.Value);
                if (user == null)
                {
                    HienLoi("Không tìm thấy thông tin tài khoản.");
                    return;
                }

                if (!PasswordHasher.Verify(cu, user.MatKhauHash))
                {
                    HienLoi("Mật khẩu hiện tại không chính xác.");
                    return;
                }

                user.MatKhauHash = PasswordHasher.HashPassword(moi);
                user.NgayCapNhat = DateTime.UtcNow;
                await db.SaveChangesAsync();

                try
                {
                    await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sp_GhiNhatKy N'DoiMatKhau', {user.TenDangNhap}, {user.MaTaiKhoan}");
                }
                catch { }
            }

            MessageBox.Show("Đổi mật khẩu thành công! Vui lòng ghi nhớ mật khẩu mới cho lần đăng nhập sau.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            HienLoi($"Lỗi khi đổi mật khẩu: {ex.Message}");
        }
        finally
        {
            btnXacNhan.Enabled = true;
            btnXacNhan.Text = "CẬP NHẬT MẬT KHẨU";
        }
    }

    private void HienLoi(string thongBao)
    {
        lblThongBao.Text = "⚠️ " + thongBao;
        lblThongBao.Visible = true;
    }
}
