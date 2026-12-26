using System.Drawing.Drawing2D;
using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

public partial class FrmLogin : Form
{
    static readonly Color Navy = ColorTranslator.FromHtml("#0f2b4d");
    static readonly Color NavyDark = ColorTranslator.FromHtml("#091e38");
    static readonly Color Blue = ColorTranslator.FromHtml("#1f5fae");
    static readonly Color Muted = ColorTranslator.FromHtml("#7a8699");
    static readonly Color Line = ColorTranslator.FromHtml("#d9e0ea");
    static readonly Color Soft = ColorTranslator.FromHtml("#f6f8fb");
    static readonly Color Red = ColorTranslator.FromHtml("#c0392b");
    static readonly Color Gold = ColorTranslator.FromHtml("#f2c94c");
    static readonly Pen LinePen = new(Line);

    static readonly string[] DonVi =
    {
        "Công an Quận 1",
        "Công an TP. Thủ Đức",
        "Trung tâm Giám định Pháp y Quốc gia - Phòng Hồ sơ",
        "Nhà xác Bệnh viện Chợ Rẫy",
        "Nhà xác Trung tâm",
        "Phòng Công nghệ thông tin",
        "Người dân / Thân nhân (tự tra cứu)",
    };

    static readonly string LastUserFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QLTLDT", "lastUser.txt");

    const string TextNutDangNhap = "🔐  ĐĂNG NHẬP";

    static Font F(float size, FontStyle style = FontStyle.Regular, string name = "Segoe UI") => new(name, size, style);

    public FrmLogin()
    {
        InitializeComponent();
        FormUi.Configure(this);

        cboDonVi.Items.AddRange(DonVi);
        cboDonVi.SelectedIndex = 0;
        txtUser.Text = DocTenDangNhap();
        if (!string.IsNullOrEmpty(txtUser.Text)) chkNho.Checked = true;

        btnLogin.Click += BtnLogin_Click;

        ConfigureLeftPanel();
        BuildRightForm();
        pnlRight.Resize += (_, _) =>
        {
            card.Left = Math.Max(16, (pnlRight.ClientSize.Width - card.Width) / 2);
            card.Top = Math.Max(16, (pnlRight.ClientSize.Height - card.Height) / 2);
        };

        Load += (_, _) =>
        {
            card.Left = Math.Max(16, (pnlRight.ClientSize.Width - card.Width) / 2);
            card.Top = Math.Max(16, (pnlRight.ClientSize.Height - card.Height) / 2);
        };
        Shown += (_, _) => (txtUser.Text.Length == 0 ? txtUser : txtPass).Focus();
    }

    void ConfigureLeftPanel()
    {
        pnlLeft.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(pnlLeft.ClientRectangle, NavyDark, ColorTranslator.FromHtml("#143B73"), LinearGradientMode.ForwardDiagonal);
            g.FillRectangle(brush, pnlLeft.ClientRectangle);

            using var ringPen = new Pen(Color.FromArgb(24, 147, 197, 253), 1.2f);
            for (int r = 90; r <= 370; r += 46)
                g.DrawEllipse(ringPen, 220 - r / 2, 187 - r / 2, r, r);

            using var wavePen = new Pen(Color.FromArgb(80, 56, 189, 248), 2.5f);
            g.DrawBezier(wavePen, new Point(0, pnlLeft.Height - 72), new Point(140, pnlLeft.Height - 108),
                new Point(300, pnlLeft.Height - 36), new Point(pnlLeft.Width, pnlLeft.Height - 68));
        };
        pnlLogo.Paint += DrawLogo;
    }

    FlowLayoutPanel BuildRightForm()
    {

        void Add(Control c, int top = 0, int bottom = 0)
        {
            c.Margin = new Padding(20, top, 20, bottom);
            card.Controls.Add(c);
        }

        Add(new Label
        {
            Text = "ĐĂNG NHẬP HỆ THỐNG",
            Size = new Size(404, 34),
            Font = F(16, FontStyle.Bold),
            ForeColor = Navy,
            TextAlign = ContentAlignment.MiddleCenter,
        }, 8);

        Add(new Label
        {
            Text = "Vui lòng nhập thông tin tài khoản để tiếp tục",
            Size = new Size(404, 24),
            Font = F(9.2f),
            ForeColor = Muted,
            TextAlign = ContentAlignment.MiddleCenter,
        }, 2, 8);

        Add(lblLoi, 4);

        Add(FieldLabel("Mã cán bộ / CCCD / Tên đăng nhập", true), 10, 4);
        Add(Box("👤", txtUser));

        Add(FieldLabel("Mật khẩu", true), 12, 4);
        var boxPass = Box("🔒", txtPass, 36);
        var eye = new Button
        {
            Text = "👁",
            Font = F(9.5f, FontStyle.Regular, "Segoe UI Emoji"),
            ForeColor = Muted,
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Bounds = new Rectangle(404 - 37, 1, 35, 36),
        };
        eye.FlatAppearance.BorderSize = 0;
        eye.Click += (_, _) => txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
        boxPass.Controls.Add(eye);
        Add(boxPass);

        Add(FieldLabel("Đơn vị công tác", false), 12, 4);
        Add(Box("🏢", cboDonVi));

        Add(BuildRememberRow(), 12);
        Add(btnLogin, 14);

        var btnRegisterCitizen = new Button
        {
            Text = "🪪  Đăng ký tài khoản công dân (bằng CCCD)",
            Size = new Size(404, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Blue,
            Font = F(8.75f, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        btnRegisterCitizen.FlatAppearance.BorderColor = Blue;
        btnRegisterCitizen.Click += (_, _) => ShowCitizenRegisterDialog();
        Add(btnRegisterCitizen, 10);

        var pki = new Button
        {
            Text = "🔌  Đăng nhập bằng USB Token / PKI",
            Size = new Size(404, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = Soft,
            ForeColor = Navy,
            Font = F(8.75f, FontStyle.Bold),
            Visible = false,
            Cursor = Cursors.Hand,
        };
        pki.FlatAppearance.BorderColor = Line;
        pki.Click += (_, _) => MessageBox.Show(this, "Chức năng chưa được cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Add(pki, 8);

        Add(BuildWarning(), 12, 8);
        return card;
    }

    async void BtnLogin_Click(object? sender, EventArgs e)
    {
        var user = txtUser.Text.Trim();
        if (user.Length == 0)
        {
            HienLoi("Tên đăng nhập không được để trống.");
            txtUser.Focus();
            return;
        }
        if (txtPass.Text.Length == 0)
        {
            HienLoi("Mật khẩu không được để trống.");
            txtPass.Focus();
            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "ĐANG XÁC THỰC...";
        lblLoi.Visible = false;
        try
        {
            KetQuaDangNhap ket;
            LoginResponse? tk;
            string? thongBao;

            if (WinFormsApiClient.HasApiConfigured)
            {
                (ket, tk, thongBao) = await WinFormsApiClient.LoginAsync(user, txtPass.Text, cboDonVi.Text);
            }
            else
            {
                using var db = Program.NewDb();
                (ket, tk, thongBao) = await new AuthService(db).DangNhapAsync(user, txtPass.Text, cboDonVi.Text);
            }

            if (ket == KetQuaDangNhap.ThanhCong)
            {
                Session.TaiKhoan = tk;
                Session.DonVi = string.IsNullOrWhiteSpace(tk!.DonVi) ? cboDonVi.Text : tk.DonVi!;
                LuuTenDangNhap(chkNho.Checked ? tk!.TenDangNhap : null);
                DialogResult = DialogResult.OK;
            }
            else if (ket == KetQuaDangNhap.TaiKhoanKhoa)
                HienLoi(thongBao ?? "Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên để được mở khóa.");
            else if (ket == KetQuaDangNhap.TamKhoa)
                HienLoi(thongBao ?? "Tài khoản đang bị khóa tạm thời.");
            else
                HienLoi(thongBao ?? "Sai tên đăng nhập hoặc mật khẩu.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không kết nối được máy chủ dịch vụ.\n\n" +
                $"Chi tiết: {ex.Message}\n\n" +
                $"Loại lỗi: {ex.GetType().FullName}",
                "Lỗi kết nối hệ thống",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnLogin.Enabled = true;
            btnLogin.Text = TextNutDangNhap;
        }
    }

    void HienLoi(string noiDung)
    {
        lblLoi.Text = noiDung;
        lblLoi.Visible = true;
    }

    void ShowCitizenRegisterDialog()
    {
        using var dlg = new Form
        {
            Text = "Đăng ký tài khoản công dân (CCCD)",
            ClientSize = new Size(420, 390),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.White,
            Font = F(9),
        };

        TextBox Input(string placeholder, int top, bool isPass = false)
        {
            var tb = new TextBox
            {
                PlaceholderText = placeholder,
                UseSystemPasswordChar = isPass,
                Bounds = new Rectangle(24, top, 372, 28),
                Font = F(9.5f),
            };
            dlg.Controls.Add(tb);
            return tb;
        }

        Label Lbl(string text, int top)
        {
            var l = new Label { Text = text, Bounds = new Rectangle(24, top, 372, 18), Font = F(8.5f, FontStyle.Bold), ForeColor = Navy };
            dlg.Controls.Add(l);
            return l;
        }

        Lbl("Số CCCD (12 chữ số) *", 16);
        var txtCccd = Input("VD: 079092000111", 36);
        Lbl("Họ và tên *", 74);
        var txtName = Input("Nguyễn Văn A", 94);
        Lbl("Số điện thoại (hoặc nhập Email bên dưới) *", 132);
        var txtPhone = Input("0912345678", 152);
        Lbl("Email", 190);
        var txtEmail = Input("email@example.com", 210);
        Lbl("Mật khẩu (tối thiểu 6 ký tự) *", 248);
        var txtRegPass = Input("Nhập mật khẩu", 268, true);

        var lblErr = new Label { Bounds = new Rectangle(24, 302, 372, 24), ForeColor = Red, Font = F(8.25f) };
        dlg.Controls.Add(lblErr);

        var btnSubmit = new Button
        {
            Text = "ĐĂNG KÝ & ĐĂNG NHẬP",
            Bounds = new Rectangle(24, 332, 372, 38),
            FlatStyle = FlatStyle.Flat,
            BackColor = Blue,
            ForeColor = Color.White,
            Font = F(9.25f, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.Click += async (_, _) =>
        {
            btnSubmit.Enabled = false;
            lblErr.Text = "";
            try
            {
                var req = new RegisterCitizenRequest(txtCccd.Text, txtName.Text, txtPhone.Text, txtEmail.Text, txtRegPass.Text);
                bool ok;
                string msg;
                LoginResponse? tk;

                if (WinFormsApiClient.HasApiConfigured)
                {
                    (ok, msg, tk) = await WinFormsApiClient.RegisterCitizenAsync(req);
                }
                else
                {
                    using var db = Program.NewDb();
                    (ok, msg, tk) = await new AuthService(db).DangKyCongDanAsync(req);
                }

                if (!ok || tk is null)
                {
                    lblErr.Text = msg;
                    return;
                }
                Session.TaiKhoan = tk;
                Session.DonVi = "Người dân / Thân nhân (tự tra cứu)";
                LuuTenDangNhap(tk.TenDangNhap);
                dlg.DialogResult = DialogResult.OK;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblErr.Text = ex.Message;
            }
            finally
            {
                btnSubmit.Enabled = true;
            }
        };
        dlg.Controls.Add(btnSubmit);
        dlg.AcceptButton = btnSubmit;
        FormUi.Configure(dlg);
        dlg.ShowDialog(this);
    }

    static string DocTenDangNhap()
    {
        try { return File.Exists(LastUserFile) ? File.ReadAllText(LastUserFile).Trim() : ""; }
        catch { return ""; }
    }

    static void LuuTenDangNhap(string? ten)
    {
        try
        {
            if (ten is null) { File.Delete(LastUserFile); return; }
            Directory.CreateDirectory(Path.GetDirectoryName(LastUserFile)!);
            File.WriteAllText(LastUserFile, ten);
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
    }

    static Panel FieldLabel(string text, bool required)
    {
        var p = new Panel { Size = new Size(404, 18) };
        var lbl = new Label { Text = text, AutoSize = true, Font = F(8.5f, FontStyle.Bold), ForeColor = Navy, Location = new Point(0, 0) };
        p.Controls.Add(lbl);
        if (required)
            p.Controls.Add(new Label { Text = "*", AutoSize = true, Font = F(8.5f, FontStyle.Bold), ForeColor = Red, Location = new Point(lbl.PreferredWidth - 2, 0) });
        return p;
    }

    static Panel Box(string icon, Control c, int rightReserve = 0)
    {
        var p = new Panel { Size = new Size(404, 38), BackColor = Color.White };
        p.Paint += (_, e) => e.Graphics.DrawRectangle(LinePen, 0, 0, p.Width - 1, p.Height - 1);

        p.Controls.Add(new Label
        {
            Text = icon,
            Font = F(10, FontStyle.Regular, "Segoe UI Emoji"),
            ForeColor = Muted,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(1, 1, 35, 36),
        });

        c.Left = 38;
        c.Width = 404 - 38 - 6 - rightReserve;
        c.Top = (38 - c.Height) / 2;
        p.Controls.Add(c);
        return p;
    }

    Panel BuildRememberRow()
    {
        var p = new Panel { Size = new Size(404, 24) };
        p.Controls.Add(chkNho);

        var lnk = new LinkLabel
        {
            Text = "Quên mật khẩu?",
            AutoSize = true,
            LinkColor = Blue,
            Font = F(8.5f),
            Location = new Point(304, 3),
        };
        lnk.LinkClicked += (_, _) => ShowForgotPasswordDialog();
        p.Controls.Add(lnk);
        return p;
    }

    void ShowForgotPasswordDialog()
    {
        using var dlg = new Form
        {
            Text = "Khôi phục mật khẩu qua OTP",
            ClientSize = new Size(430, 390),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.White,
            Font = F(9),
        };

        Label Lbl(string text, int top)
        {
            var l = new Label { Text = text, Bounds = new Rectangle(24, top, 382, 18), Font = F(8.5f, FontStyle.Bold), ForeColor = Navy };
            dlg.Controls.Add(l);
            return l;
        }

        TextBox Input(string placeholder, int top, int width = 382, bool isPass = false)
        {
            var tb = new TextBox
            {
                PlaceholderText = placeholder,
                UseSystemPasswordChar = isPass,
                Bounds = new Rectangle(24, top, width, 28),
                Font = F(9.5f),
            };
            dlg.Controls.Add(tb);
            return tb;
        }

        Lbl("Tên đăng nhập / Mã cán bộ / CCCD *", 16);
        var txtIdentity = Input("VD: admin, canbo01 hoặc 12 số CCCD", 36, 260);
        if (!string.IsNullOrWhiteSpace(txtUser.Text))
            txtIdentity.Text = txtUser.Text.Trim();

        var btnSendOtp = new Button
        {
            Text = "Gửi mã OTP",
            Bounds = new Rectangle(292, 35, 114, 29),
            FlatStyle = FlatStyle.Flat,
            BackColor = Soft,
            ForeColor = Navy,
            Font = F(8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        btnSendOtp.FlatAppearance.BorderColor = Line;
        dlg.Controls.Add(btnSendOtp);

        var lblInfo = new Label { Bounds = new Rectangle(24, 70, 382, 34), ForeColor = Blue, Font = F(8.2f) };
        dlg.Controls.Add(lblInfo);

        Lbl("Mã OTP (6 chữ số) *", 110);
        var txtOtp = Input("Nhập mã OTP 6 số", 130);

        Lbl("Mật khẩu mới (tối thiểu 6 ký tự) *", 168);
        var txtNewPass = Input("Nhập mật khẩu mới", 188, 382, true);

        Lbl("Xác nhận mật khẩu mới *", 226);
        var txtConfirmPass = Input("Nhập lại mật khẩu mới", 246, 382, true);

        var lblErr = new Label { Bounds = new Rectangle(24, 282, 382, 32), ForeColor = Red, Font = F(8.2f) };
        dlg.Controls.Add(lblErr);

        var btnConfirm = new Button
        {
            Text = "XÁC NHẬN ĐẶT LẠI MẬT KHẨU",
            Bounds = new Rectangle(24, 322, 382, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Blue,
            ForeColor = Color.White,
            Font = F(9.25f, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        btnConfirm.FlatAppearance.BorderSize = 0;
        dlg.Controls.Add(btnConfirm);

        btnSendOtp.Click += async (_, _) =>
        {
            btnSendOtp.Enabled = false;
            lblErr.Text = "";
            lblInfo.Text = "";
            try
            {
                using var db = Program.NewDb();
                var auth = new AuthService(db);
                var (ok, _, msg, data) = await auth.RequestOtpAsync(new OtpRequestDto(TenDangNhap: txtIdentity.Text.Trim()));
                if (!ok || data is null)
                {
                    lblErr.Text = msg;
                    return;
                }
                lblInfo.Text = data.Message;
            }
            catch (Exception ex)
            {
                lblErr.Text = ex.Message;
            }
            finally
            {
                btnSendOtp.Enabled = true;
            }
        };

        btnConfirm.Click += async (_, _) =>
        {
            lblErr.Text = "";
            if (string.IsNullOrWhiteSpace(txtIdentity.Text) || string.IsNullOrWhiteSpace(txtOtp.Text))
            {
                lblErr.Text = "Vui lòng nhập tài khoản và mã OTP 6 chữ số.";
                return;
            }
            if (txtNewPass.Text.Length < 6 || txtNewPass.Text != txtConfirmPass.Text)
            {
                lblErr.Text = "Mật khẩu mới tối thiểu 6 ký tự và phải khớp xác nhận.";
                return;
            }

            btnConfirm.Enabled = false;
            try
            {
                using var db = Program.NewDb();
                var auth = new AuthService(db);
                var (okOtp, _, msgOtp, verifyData) = await auth.VerifyOtpAsync(
                    new OtpVerifyDto(TenDangNhap: txtIdentity.Text.Trim(), Otp: txtOtp.Text.Trim(), Purpose: "forgot_password"));
                if (!okOtp || verifyData?.TempToken is null)
                {
                    lblErr.Text = msgOtp;
                    return;
                }

                var (okSet, _, msgSet, _) = await auth.SetPasswordWithTempTokenAsync(
                    new SetPasswordDto(verifyData.TempToken, txtNewPass.Text));
                if (!okSet)
                {
                    lblErr.Text = msgSet;
                    return;
                }

                MessageBox.Show(dlg, "Đặt lại mật khẩu thành công! Bạn có thể đăng nhập bằng mật khẩu mới.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUser.Text = txtIdentity.Text.Trim();
                txtPass.Text = "";
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblErr.Text = ex.Message;
            }
            finally
            {
                btnConfirm.Enabled = true;
            }
        };

        dlg.ShowDialog(this);
    }

    static Panel BuildWarning()
    {
        var p = new Panel { Size = new Size(404, 48), BackColor = Soft };
        p.Paint += (_, e) => e.Graphics.DrawRectangle(LinePen, 0, 0, p.Width - 1, p.Height - 1);
        p.Controls.Add(new Label
        {
            Text = "ℹ",
            Font = F(11, FontStyle.Bold),
            ForeColor = Blue,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(6, 4, 28, 38)
        });
        p.Controls.Add(new Label
        {
            Text = "Chỉ sử dụng tài khoản được cấp phép.\nMọi hành vi truy cập trái phép sẽ bị xử lý theo quy định.",
            Font = F(8.25f),
            ForeColor = Muted,
            Bounds = new Rectangle(38, 6, 358, 36),
        });
        return p;
    }

    static void DrawLogo(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(84f / 64f, 84f / 64f);

        using var red = new SolidBrush(Red);
        using var gold = new SolidBrush(Gold);
        using var goldPen = new Pen(Gold, 2.2f);

        g.FillEllipse(red, 8, 8, 48, 48);
        g.DrawEllipse(goldPen, 8, 8, 48, 48);

        var star = Enumerable.Range(0, 10).Select(i =>
        {
            double a = -Math.PI / 2 + i * Math.PI / 5;
            double r = i % 2 == 0 ? 15 : 6;
            return new PointF((float)(32 + r * Math.Cos(a)), (float)(32 + r * Math.Sin(a)));
        }).ToArray();
        g.FillPolygon(gold, star);
    }
}