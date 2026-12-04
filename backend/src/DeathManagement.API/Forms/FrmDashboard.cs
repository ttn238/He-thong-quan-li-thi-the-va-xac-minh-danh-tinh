using System.Drawing.Drawing2D;
using DeathManagement.API.Common;
using DeathManagement.API.Data;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

public class FrmDashboard : Form
{
    private readonly IMortuaryService _mortuaryService = new MortuaryService();
    private readonly MortuaryKpiStrip _storageKpiStrip = new() { Dock = DockStyle.Fill };
    private readonly Label lblTongUser = new() { AutoSize = true, Font = UITheme.FontHeading(16), ForeColor = UITheme.Navy };
    private readonly Label lblUserHoatDong = new() { AutoSize = true, Font = UITheme.FontHeading(16), ForeColor = UITheme.Green };
    private readonly Label lblUserKhoa = new() { AutoSize = true, Font = UITheme.FontHeading(16), ForeColor = UITheme.Red };
    private readonly Label lblTongRole = new() { AutoSize = true, Font = UITheme.FontHeading(16), ForeColor = UITheme.Blue };

    public FrmDashboard()
    {
        Text = "Hệ thống Quản lý Thi thể & Xác minh Danh tính - Bàn làm việc";
        ClientSize = new Size(1180, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        LoadThongKe();
        _ = LoadStorageOverviewAsync();
    }

    private void BuildUI()
    {
        // 1. Top Navigation Bar (Chuẩn tone màu FrmLogin: Navy #0f2b4d)
        var pnlTopNav = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy };

        // Logo bên trái
        var pnlLogo = new Panel { Size = new Size(54, 54), Location = new Point(16, 5), BackColor = Color.Transparent };
        pnlLogo.Paint += DrawLogo;

        var lblBrand = new Label
        {
            Text = "HỆ THỐNG QUẢN LÝ THI THỂ VÀ XÁC MINH DANH TÍNH",
            Font = UITheme.FontBold(11),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(78, 14)
        };
        var lblSub = new Label
        {
            Text = "VIETNAM DISASTER VICTIM IDENTIFICATION & BODY RECOVERY INFORMATION SYSTEM",
            Font = UITheme.FontRegular(7.5f),
            ForeColor = UITheme.Gold,
            AutoSize = true,
            Location = new Point(78, 36)
        };
        pnlTopNav.Controls.AddRange(new Control[] { pnlLogo, lblBrand, lblSub });

        // Thông tin người đăng nhập bên phải (FlowLayoutPanel căn phải, có lề an toàn 20px, không bao giờ bị cắt chữ)
        var pnlUserRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 14, 20, 14)
        };

        var btnDangXuat = new Button
        {
            Text = "ĐĂNG XUẤT",
            Size = new Size(110, 36),
            Margin = new Padding(16, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = ColorTranslator.FromHtml("#c0392b"),
            ForeColor = Color.White,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        btnDangXuat.FlatAppearance.BorderSize = 0;
        btnDangXuat.Click += (s, e) =>
        {
            Session.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        };

        var tk = Session.TaiKhoan;
        var pnlUserInfo = new Panel
        {
            AutoSize = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 1, 0, 0)
        };

        var lblUser = new Label
        {
            Text = $"👤 {tk?.HoTen} [{tk?.TenVaiTro}]",
            Font = UITheme.FontBold(9.5f),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(0, 0)
        };
        var lblDonVi = new Label
        {
            Text = $"📍 {Session.DonVi}",
            Font = UITheme.FontRegular(8.5f),
            ForeColor = UITheme.Line,
            AutoSize = true,
            Location = new Point(0, 18)
        };

        pnlUserInfo.Controls.AddRange(new Control[] { lblUser, lblDonVi });
        pnlUserRight.Controls.Add(btnDangXuat);
        pnlUserRight.Controls.Add(pnlUserInfo);
        pnlTopNav.Controls.Add(pnlUserRight);

        // 2. Menu Điều hướng (MenuStrip chuẩn WinForms MDI/Navigation)
        var menuStrip = new MenuStrip
        {
            BackColor = Color.White,
            Font = UITheme.FontBold(9),
            Dock = DockStyle.Top,
            Padding = new Padding(15, 6, 0, 6)
        };
        menuStrip.Renderer = new ToolStripProfessionalRenderer(new CustomColorTable());

        var mnuHeThong = new ToolStripMenuItem("⚙ HỆ THỐNG");
        var mnuDoiMatKhau = new ToolStripMenuItem("Thay đổi mật khẩu...", null, (s, e) =>
        {
            using var f = new FrmDoiMatKhau();
            f.ShowDialog(this);
        });
        var mnuDangXuat = new ToolStripMenuItem("Đăng xuất tài khoản", null, (s, e) =>
        {
            Session.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        });
        mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMatKhau, new ToolStripSeparator(), mnuDangXuat });

        var mnuQuanTri = new ToolStripMenuItem("👥 QUẢN TRỊ NGƯỜI DÙNG & VAI TRÒ");
        var mnuUsers = new ToolStripMenuItem("Danh sách tài khoản & Phân quyền Role...", null, (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceAccount, ActionView)) return;   // <-- THÊM DÒNG NÀY
            using var f = new FrmQuanLyNguoiDung();
            f.ShowDialog(this);
            LoadThongKe();
        });
        mnuQuanTri.DropDownItems.Add(mnuUsers);

        // Ẩn/hiện theo quyền (chỉ là gợi ý giao diện; backend vẫn kiểm tra lại khi thao tác)
        var laAdmin = AccessControl.Can(ResourceAccount, ActionView);
        mnuQuanTri.Visible = laAdmin;

        var isCitizen = tk != null && (
            tk.TenVaiTro.Contains("Người dân", StringComparison.OrdinalIgnoreCase) ||
            tk.TenVaiTro.Contains("NGUOI_DAN", StringComparison.OrdinalIgnoreCase));

        var mnuNghiepVu = new ToolStripMenuItem("📋 QUẢN LÝ HỒ SƠ");
        var mnuTinBao = new ToolStripMenuItem("Tiếp nhận tin báo sự việc...", null, (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceIncident, ActionCreate)) return;
            using var f = new FrmTiepNhanTinBao();
            f.ShowDialog(this);
        })
        { Visible = AccessControl.Can(ResourceIncident, ActionCreate) };
        mnuNghiepVu.DropDownItems.Add(mnuTinBao);
        var mnuLapHoSoThiThe = new ToolStripMenuItem("Lập hồ sơ thi thể...", null, (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceBody, ActionCreate)) return;
            using var f = new FrmLapHoSoThiThe();
            f.ShowDialog(this);
        })
        { Visible = AccessControl.Can(ResourceBody, ActionCreate) };
        mnuNghiepVu.DropDownItems.Add(mnuLapHoSoThiThe);
        mnuNghiepVu.DropDownItems.Add(new ToolStripMenuItem("Hồ sơ người mất tích...")
        { Visible = AccessControl.Can(ResourceMissingPerson, ActionView) });
        mnuNghiepVu.DropDownItems.Add(new ToolStripMenuItem("Đối chiếu & Xác minh danh tính...")
        { Visible = AccessControl.Can(ResourceMatching, ActionView) });
        var mnuKetQuaAi = new ToolStripMenuItem("🤖 Phân tích AI & Hiển thị kết quả AI...", null, (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;
            using var f = new FrmKetQuaAI();
            f.ShowDialog(this);
        })
        { Visible = AccessControl.Can(ResourceAiResult, ActionView) };
        mnuNghiepVu.DropDownItems.Add(mnuKetQuaAi);
        mnuNghiepVu.DropDownItems.Add(new ToolStripMenuItem("Danh sách hồ sơ thi thể", null, (_, _) =>
        {
            if (!PermissionUi.Check(this, ResourceBody, ActionView)) return;
            using var form = new FrmQuanLyThiThe();
            form.ShowDialog(this);
        }) { Visible = AccessControl.Can(ResourceBody, ActionView) });
        mnuNghiepVu.DropDownItems.Add(new ToolStripSeparator());
        var mnuKhoAnh = new ToolStripMenuItem("🖼️ Kho hình ảnh & Tệp đính kèm...", null, (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceFile, ActionView)) return;
            using var f = new FrmQuanLyHinhAnh();
            f.ShowDialog(this);
        })
        { Visible = AccessControl.Can(ResourceFile, ActionView) };
        mnuNghiepVu.DropDownItems.Add(mnuKhoAnh);

        var mnuViTriLuuTru = new ToolStripMenuItem("Vị trí lưu trữ & Ngăn lạnh...", null, (s, e) =>
        {
            if (!PermissionUi.Check(this, ResourceStorage, ActionView)) return;
            using var f = new FrmQuanLyViTriLuuTru();
            f.ShowDialog(this);
            _ = LoadStorageOverviewAsync();
        })
        { Visible = AccessControl.Can(ResourceStorage, ActionView) };
        mnuNghiepVu.DropDownItems.Add(mnuViTriLuuTru);

        var mnuTroGiup = new ToolStripMenuItem("ℹ TRỢ GIÚP");
        mnuTroGiup.DropDownItems.Add(new ToolStripMenuItem("Thông tin phần mềm DVI Vietnam"));

        menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanTri, mnuNghiepVu, mnuTroGiup });

        // 3. Main Dashboard Body
        var pnlMainBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25), BackColor = UITheme.Bg };

        // Thống kê tài khoản & vai trò - CHỈ HIỂN THỊ CHO QUẢN TRỊ VIÊN HỆ THỐNG (ADMIN)
        // Cán bộ nghiệp vụ và Người dân không hiển thị mục quản trị tài khoản này
        Panel? pnlCards = null;
        if (laAdmin)
        {
            pnlCards = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.Transparent };
            int cardWidth = 260;
            int gap = 20;


        pnlCards.Controls.Add(CreateStatCard("TỔNG TÀI KHOẢN", lblTongUser, "Toàn hệ thống", UITheme.Navy, 0 * (cardWidth + gap)));
        pnlCards.Controls.Add(CreateStatCard("ĐANG HOẠT ĐỘNG", lblUserHoatDong, "Được phép đăng nhập", UITheme.Green, 1 * (cardWidth + gap)));
        pnlCards.Controls.Add(CreateStatCard("ĐANG BỊ KHÓA", lblUserKhoa, "Khóa tạm / vô hiệu hóa", UITheme.Red, 2 * (cardWidth + gap)));
        pnlCards.Controls.Add(CreateStatCard("DANH MỤC VAI TRÒ", lblTongRole, "Cấu hình phân quyền", UITheme.Blue, 3 * (cardWidth + gap)));
        pnlCards.Visible = laAdmin;   // thống kê tài khoản chỉ dành cho người có quyền ACCOUNT:VIEW
        }

        // Thống kê công suất kho lưu trữ - HIỂN THỊ CHO NHA_XAC, CONG_AN, CONG_AN_DUYET, ADMIN (STORAGE:VIEW)
        Panel? pnlStorageKpi = null;
        if (AccessControl.Can(ResourceStorage, ActionView))
        {
            pnlStorageKpi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 128,
                Padding = new Padding(0, 0, 0, 12),
                BackColor = Color.Transparent
            };

            var lblStorageSection = new Label
            {
                Text = "TỔNG QUAN CÔNG SUẤT KHO LƯU TRỮ NHÀ XÁC (THỜI GIAN THỰC)",
                Dock = DockStyle.Top,
                Height = 22,
                Font = UITheme.FontBold(8.5f),
                ForeColor = UITheme.Navy
            };

            pnlStorageKpi.Controls.Add(_storageKpiStrip);
            pnlStorageKpi.Controls.Add(lblStorageSection);
        }

        // Action Center Panel
        var pnlActionCenter = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 20, 0, 0)
        };
        pnlActionCenter.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlActionCenter.Width - 1, pnlActionCenter.Height - 1);
        };

        var lblActionTitle = new Label
        {
            Text = "TRUNG TÂM ĐIỀU HÀNH & TRUY CẬP NHANH CHỨC NĂNG",
            Font = UITheme.FontBold(10.5f),
            ForeColor = UITheme.Navy,
            Location = new Point(25, 20),
            AutoSize = true
        };

        var pnlButtons = new FlowLayoutPanel
        {
            Location = new Point(25, 60),
            Size = new Size(1100, 420),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoScroll = true
        };

        if (laAdmin)
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("Quản lý tài khoản & Phân quyền", UITheme.Navy, () =>
            {
                if (!PermissionUi.Check(this, ResourceAccount, ActionView)) return;
                using var f = new FrmQuanLyNguoiDung();
                f.ShowDialog(this);
                LoadThongKe();
            }));
        }

        if (AccessControl.Can(ResourceFile, ActionView))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("Quản lý kho hình ảnh & tệp đính kèm", ColorTranslator.FromHtml("#6c5ce7"), () =>
            {
                if (!PermissionUi.Check(this, ResourceFile, ActionView)) return;
                using var f = new FrmQuanLyHinhAnh();
                f.ShowDialog(this);
            }));
        }

        if (AccessControl.Can(ResourceAiResult, ActionView))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("Phân tích AI & Hiển thị kết quả AI", ColorTranslator.FromHtml("#0f2a4a"), () =>
            {
                if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;
                using var f = new FrmKetQuaAI();
                f.ShowDialog(this);
            }));
        }

        if (AccessControl.Can(ResourceStorage, ActionView))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("Quản lý vị trí lưu trữ & kho lạnh", ColorTranslator.FromHtml("#16a085"), () =>
            {
                if (!PermissionUi.Check(this, ResourceStorage, ActionView)) return;
                using var f = new FrmQuanLyViTriLuuTru();
                f.ShowDialog(this);
                _ = LoadStorageOverviewAsync();
            }));
        }

        pnlButtons.Controls.Add(CreateQuickActionButton("Thay đổi mật khẩu cá nhân", UITheme.Blue, () =>
        {
            using var f = new FrmDoiMatKhau();   // tự phục vụ: mọi vai trò đều được đổi mật khẩu của chính mình
            f.ShowDialog(this);
        }));

        if (AccessControl.Can(ResourceBody, ActionCreate))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("📁 Lập hồ sơ thi thể (Body)", ColorTranslator.FromHtml("#34495e"), () =>
            {
                if (!PermissionUi.Check(this, ResourceBody, ActionCreate)) return;
                using var f = new FrmLapHoSoThiThe();
                f.ShowDialog(this);
                _ = LoadStorageOverviewAsync();
            }));
        }

        if (AccessControl.Can(ResourceBody, ActionView))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("📋 Danh sách hồ sơ thi thể", ColorTranslator.FromHtml("#2c3e50"), () =>
            {
                if (!PermissionUi.Check(this, ResourceBody, ActionView)) return;
                using var f = new FrmQuanLyThiThe();
                f.ShowDialog(this);
                _ = LoadStorageOverviewAsync();
            }));
        }

        if (AccessControl.Can(ResourceIncident, ActionCreate))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton(isCitizen ? "📝 Khai báo tin báo sự việc / mất tích" : "📝 Tiếp nhận tin báo sự việc", ColorTranslator.FromHtml("#0984e3"), () =>
            {
                if (!PermissionUi.Check(this, ResourceIncident, ActionCreate)) return;
                using var f = new FrmTiepNhanTinBao();
                f.ShowDialog(this);
            }));
        }

        if (!isCitizen && AccessControl.Can(ResourceMatching, ActionView))
        {
            pnlButtons.Controls.Add(CreateQuickActionButton("Đối chiếu danh tính (AI Matching)", ColorTranslator.FromHtml("#27ae60"), () =>
            {
                if (!PermissionUi.Check(this, ResourceMatching, ActionView)) return;
                MessageBox.Show("Chức năng Đối chiếu danh tính AI đang sẵn sàng kết nối.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }));
        }

        pnlActionCenter.Controls.Add(lblActionTitle);
        pnlActionCenter.Controls.Add(pnlButtons);

        pnlMainBody.Controls.Add(pnlActionCenter);
        if (pnlStorageKpi != null)
        {
            pnlMainBody.Controls.Add(pnlStorageKpi);
        }
        if (pnlCards != null)
        {
            pnlMainBody.Controls.Add(pnlCards);
        }

        // Add All
        Controls.Add(pnlMainBody);
        Controls.Add(menuStrip);
        Controls.Add(pnlTopNav);
    }

    private Panel CreateStatCard(string title, Label lblValue, string sub, Color accentColor, int left)
    {
        var pnl = new Panel
        {
            Location = new Point(left, 0),
            Size = new Size(260, 95),
            BackColor = Color.White
        };
        pnl.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            using var brush = new SolidBrush(accentColor);
            e.Graphics.FillRectangle(brush, 0, 0, 5, pnl.Height);
        };

        var lblT = new Label
        {
            Text = title,
            Font = UITheme.FontBold(8),
            ForeColor = UITheme.Muted,
            Location = new Point(16, 12),
            AutoSize = true
        };
        lblValue.Location = new Point(14, 32);
        lblValue.Text = "...";

        var lblS = new Label
        {
            Text = sub,
            Font = UITheme.FontRegular(7.5f),
            ForeColor = Color.Gray,
            Location = new Point(16, 68),
            AutoSize = true
        };

        pnl.Controls.AddRange(new Control[] { lblT, lblValue, lblS });
        return pnl;
    }

    private Button CreateQuickActionButton(string title, Color btnColor, Action onClick)
    {
        var btn = new Button
        {
            Size = new Size(270, 52),
            Margin = new Padding(0, 0, 16, 16),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Soft,
            Cursor = Cursors.Hand,
            Text = title,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = UITheme.FontBold(9f),
            ForeColor = btnColor,
            Padding = new Padding(12, 0, 12, 0)
        };
        btn.FlatAppearance.BorderColor = UITheme.Line;
        btn.Click += (s, e) => onClick();

        btn.MouseEnter += (s, e) =>
        {
            btn.BackColor = ColorTranslator.FromHtml("#e8f0fe");
            btn.FlatAppearance.BorderColor = UITheme.Blue;
        };
        btn.MouseLeave += (s, e) =>
        {
            btn.BackColor = UITheme.Soft;
            btn.FlatAppearance.BorderColor = UITheme.Line;
        };

        return btn;
    }

    private void LoadThongKe()
    {
        if (!AccessControl.Can(ResourceAccount, ActionView))
        {
            lblTongUser.Text = lblUserHoatDong.Text = lblUserKhoa.Text = lblTongRole.Text = "-";
            return;
        }

        try
        {
            using var db = Program.NewDb();
            var total = db.Users.Count();
            var active = db.Users.Count(x => x.TrangThai == "HoatDong");
            var locked = db.Users.Count(x => x.TrangThai != "HoatDong");
            var roles = db.Roles.Count();

            lblTongUser.Text = total.ToString();
            lblUserHoatDong.Text = active.ToString();
            lblUserKhoa.Text = locked.ToString();
            lblTongRole.Text = roles.ToString();
        }
        catch (Exception ex)
        {
            lblTongUser.Text = "!";
            Console.WriteLine(ex.Message);
        }
    }

    private async Task LoadStorageOverviewAsync()
    {
        if (!AccessControl.Can(ResourceStorage, ActionView))
            return;

        try
        {
            var summary = await _mortuaryService.GetOverviewAsync();
            _storageKpiStrip.Bind(summary);
        }
        catch
        {
            _storageKpiStrip.SetError();
        }
    }

    private void DrawLogo(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(50f / 64, 50f / 64);

        using var navy = new SolidBrush(UITheme.Navy);
        using var gold = new SolidBrush(UITheme.Gold);
        using var whitePen = new Pen(Color.White, 1.6f);

        g.FillPolygon(navy, Pts("32,9 51,16 51,30 46,42 32,53 18,42 13,30 13,16"));
        g.DrawPolygon(whitePen, Pts("32,15 45,20 45,30 41,39 32,47 23,39 19,30 19,20"));
        g.FillPolygon(gold, Star());
    }

    static PointF[] Pts(string s) => s.Split(' ')
        .Select(p => p.Split(','))
        .Select(a => new PointF(float.Parse(a[0]), float.Parse(a[1])))
        .ToArray();

    static PointF[] Star() => Enumerable.Range(0, 10).Select(i =>
    {
        double a = -Math.PI / 2 + i * Math.PI / 5;
        double r = i % 2 == 0 ? 9 : 3.8;
        return new PointF((float)(32 + r * Math.Cos(a)), (float)(31 + r * Math.Sin(a)));
    }).ToArray();

    private class CustomColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => ColorTranslator.FromHtml("#e8f0fe");
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuBorder => UITheme.Line;
    }
}
