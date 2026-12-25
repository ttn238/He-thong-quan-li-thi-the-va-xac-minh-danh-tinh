using System.Data;
using System.Drawing.Drawing2D;
using System.Media;
using System.Text.RegularExpressions;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

public partial class FrmDashboard : Form
{
    private static readonly Color SidebarBg = ColorTranslator.FromHtml("#0D274D");
    private static readonly Color SidebarHover = ColorTranslator.FromHtml("#15396B");
    private static readonly Color SidebarActive = ColorTranslator.FromHtml("#1D63DC");

    private readonly IMortuaryService _mortuaryService = new MortuaryService();

    private readonly List<Button> _navButtons = new();
    private Button? _activeNav;
    private Form? _embeddedForm;
    private Button? _btnThongBao;
    private System.Windows.Forms.Timer? _notifTimer;
    private readonly HashSet<long> _alertedEmergencyIds = new();
    private bool _checkingNotifications;

    public FrmDashboard()
    {
        InitializeComponent();
        FormUi.Configure(this);
        var workArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1480, 860);
        ClientSize = new Size(Math.Min(1480, Math.Max(1200, workArea.Width - 40)), Math.Min(860, Math.Max(700, workArea.Height - 40)));

        BuildUI();
        Load += (_, _) => ShowTrangChu();
    }

    private static bool IsCitizenRole()
    {
        var role = AccessControl.RoleCode;
        if (string.Equals(role, RoleCitizen, StringComparison.OrdinalIgnoreCase)) return true;
        var ten = Session.TaiKhoan?.TenVaiTro ?? string.Empty;
        return ten.Contains("Người dân", StringComparison.OrdinalIgnoreCase)
            || ten.Contains("NGUOI_DAN", StringComparison.OrdinalIgnoreCase);
    }

    private void BuildUI()
    {
        var tk = Session.TaiKhoan;
        var isCitizen = IsCitizenRole();
        var isMorgue = string.Equals(AccessControl.RoleCode, RoleMorgue, StringComparison.OrdinalIgnoreCase);

        pnlBrand.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(30, 64, 115));
            e.Graphics.DrawLine(pen, 12, pnlBrand.Height - 1, pnlBrand.Width - 12, pnlBrand.Height - 1);
        };
        pnlLogo.Paint += DrawLogo;

        // Danh mục menu bên trái kiểm soát chặt chẽ theo phân quyền RBAC
        var btnHome = AddNavButton(pnlNavList, "🏠  Trang chủ", true, ShowTrangChu);
        AddNavButton(pnlNavList, "🔔  Thông báo của tôi", true, OpenNotificationsDialog);
        AddNavButton(pnlNavList, "Tin báo khẩn cấp", AccessControl.Can(ResourceIncident, ActionConfirm),
            () => EmbedForm("Tin báo khẩn cấp", new FrmDanhSachTinBao(true)));
        AddNavButton(pnlNavList, isCitizen ? "📢  Tin báo của tôi" : "📢  Quản lý tin báo",
            AccessControl.Can(ResourceIncident, ActionView) || AccessControl.Can(ResourceIncident, ActionCreate), ShowQuanLyTinBao);
        AddNavButton(pnlNavList, isCitizen ? "👤  Tìm người thân" : "👤  Người mất tích",
            AccessControl.Can(ResourceMissingPerson, ActionView), ShowQuanLyNguoiMatTich);
        AddNavButton(pnlNavList, "🪪  Kho công dân (CCCD)",
            !isCitizen && AccessControl.Can(ResourceMissingPerson, ActionView), ShowKhoCongDan);
        AddNavButton(pnlNavList, "🗂️  Thi thể", AccessControl.Can(ResourceBody, ActionView), ShowQuanLyThiThe);
        AddNavButton(pnlNavList, "🔍  Đối chiếu - Xác minh",
            !isCitizen && (AccessControl.Can(ResourceAiResult, ActionView) || AccessControl.Can(ResourceMatching, ActionView)), ShowDoiChieuXacMinh);
        AddNavButton(pnlNavList, "📦  Quản lý đồ vật",
            !isCitizen && AccessControl.Can(ResourceObject, ActionView),
            ShowQuanLyDoVat);
        AddNavButton(pnlNavList, "🧊  Vị trí lưu trữ", AccessControl.Can(ResourceStorage, ActionView), ShowViTriLuuTru);
        AddNavButton(pnlNavList, "🤝  Bàn giao thi thể",
            !isCitizen && (AccessControl.Can(ResourceHandover, ActionView) || AccessControl.Can(ResourceHandover, ActionCreate)),
            ShowBanGiaoThiThe);
        AddNavButton(pnlNavList, "🖼️  Kho hình ảnh",
            !isCitizen && AccessControl.Can(ResourceFile, ActionView), ShowKhoHinhAnh);
        AddNavButton(pnlNavList, "📊  Báo cáo - Thống kê",
            !isCitizen && !isMorgue && (AccessControl.Can(ResourceReport, ActionView) || AccessControl.Can(ResourceVerification, ActionApprove)),
            ShowBaoCaoThongKe);
        AddNavButton(pnlNavList, "⚙️  Quản trị hệ thống", AccessControl.Can(ResourceAccount, ActionView), ShowQuanTriHeThong);

        pnlTopBar.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line, 1.2f);
            e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
        };

        btnDangXuat.Click += (_, _) =>
        {
            _notifTimer?.Stop();
            WinFormsApiClient.ClearToken();
            Session.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        };

        btnDoiMatKhau.Click += (_, _) =>
        {
            using var f = new FrmDoiMatKhau();
            f.ShowDialog(this);
        };

        _btnThongBao = new Button
        {
            AutoSize = true,
            BackColor = Color.FromArgb(239, 246, 255),
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 64, 175),
            Margin = new Padding(8, 0, 0, 6),
            MinimumSize = new Size(124, 34),
            Name = "btnThongBao",
            Padding = new Padding(10, 0, 10, 0),
            Text = "🔔 Thông báo",
            UseVisualStyleBackColor = false
        };
        _btnThongBao.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
        _btnThongBao.Click += (_, _) => OpenNotificationsDialog();
        flowUser.Controls.Add(_btnThongBao);

        lblUserName.Text = $"👤 {tk?.HoTen ?? "Người dùng"}";
        lblUserRole.Text = $"{tk?.TenVaiTro ?? ""}" + (string.IsNullOrWhiteSpace(Session.DonVi) || isCitizen ? "" : $" · {Session.DonVi}");
        lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        _notifTimer = new System.Windows.Forms.Timer { Interval = 12_000 };
        _notifTimer.Tick += async (_, _) => await PollNotificationsAsync();
        Shown += async (_, _) =>
        {
            await PollNotificationsAsync();
            _notifTimer?.Start();
        };
        FormClosed += (_, _) =>
        {
            _notifTimer?.Stop();
            _notifTimer?.Dispose();
        };

        SetActiveNav(btnHome);
    }

    private void OpenNotificationsDialog()
    {
        using var frm = new FrmThongBao();
        frm.NotificationsChanged += () => UpdateBellAppearance(frm.UnreadCount, false);
        frm.ShowDialog(this);
        _ = PollNotificationsAsync();
    }

    private void UpdateBellAppearance(int unreadCount, bool hasEmergency)
    {
        if (_btnThongBao == null || IsDisposed) return;

        if (hasEmergency && unreadCount > 0)
        {
            _btnThongBao.Text = $"🚨 KHẨN CẤP ({unreadCount})";
            _btnThongBao.BackColor = Color.FromArgb(220, 38, 38);
            _btnThongBao.ForeColor = Color.White;
            _btnThongBao.FlatAppearance.BorderColor = Color.FromArgb(153, 27, 27);
        }
        else if (unreadCount > 0)
        {
            _btnThongBao.Text = $"🔔 Thông báo ({unreadCount})";
            _btnThongBao.BackColor = Color.FromArgb(254, 243, 199);
            _btnThongBao.ForeColor = Color.FromArgb(146, 64, 14);
            _btnThongBao.FlatAppearance.BorderColor = Color.FromArgb(245, 158, 11);
        }
        else
        {
            _btnThongBao.Text = "🔔 Thông báo";
            _btnThongBao.BackColor = Color.FromArgb(239, 246, 255);
            _btnThongBao.ForeColor = Color.FromArgb(30, 64, 175);
            _btnThongBao.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
        }
    }

    private async Task PollNotificationsAsync()
    {
        if (_checkingNotifications || IsDisposed || Session.TaiKhoan == null) return;
        _checkingNotifications = true;
        try
        {
            NotificationFeedDto feed;
            if (WinFormsApiClient.HasApiConfigured && WinFormsApiClient.HasToken)
            {
                feed = await WinFormsApiClient.GetNotificationsAsync(unreadOnly: false, limit: 20);
            }
            else
            {
                return;
            }

            var unreadEmergencies = feed.Items
                .Where(x => !x.TrangThaiDoc && FrmThongBao.IsEmergency(x.NoiDung))
                .ToList();

            UpdateBellAppearance(feed.UnreadCount, unreadEmergencies.Count > 0);

            var freshEmergency = unreadEmergencies.FirstOrDefault(x => !_alertedEmergencyIds.Contains(x.MaThongBao));
            if (freshEmergency != null)
            {
                foreach (var item in unreadEmergencies)
                    _alertedEmergencyIds.Add(item.MaThongBao);

                SystemSounds.Exclamation.Play();
                var answer = MessageBox.Show(
                    this,
                    $"CÓ TIN BÁO KHẨN CẤP MỚI ĐƯỢC CHUYỂN TỚI CƠ QUAN:\n\n{freshEmergency.NoiDung}\n\nBạn có muốn mở để tiếp nhận & xử lý ngay không?",
                    "🚨 CẢNH BÁO TIN BÁO KHẨN CẤP",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1);

                if (answer == DialogResult.Yes)
                {
                    try { await WinFormsApiClient.MarkNotificationReadAsync(freshEmergency.MaThongBao); } catch { }
                    var m = Regex.Match(freshEmergency.NoiDung, @"\bTB[-_]?(\d+)\b", RegexOptions.IgnoreCase);
                    if (m.Success && int.TryParse(m.Groups[1].Value, out var incidentId)
                        && AccessControl.Can(ResourceIncident, ActionView))
                    {
                        using var detail = new FrmChiTietTinBao(incidentId);
                        detail.ShowDialog(this);
                    }
                    else
                    {
                        OpenNotificationsDialog();
                    }
                }
            }
        }
        catch
        {
            // Bỏ qua lỗi mạng tạm thời khi polling nền
        }
        finally
        {
            _checkingNotifications = false;
        }
    }

    private Button AddNavButton(FlowLayoutPanel parent, string text, bool visible, Action onClick)
    {
        var btn = new Button
        {
            Text = "  " + text,
            Size = new Size(240, 40),
            Margin = new Padding(0, 0, 0, 6),
            FlatStyle = FlatStyle.Flat,
            BackColor = SidebarBg,
            ForeColor = ColorTranslator.FromHtml("#D6D0C4"),
            Font = UITheme.FontRegular(9.5f),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            Visible = visible
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.MouseEnter += (_, _) => { if (btn != _activeNav) btn.BackColor = SidebarHover; };
        btn.MouseLeave += (_, _) => { if (btn != _activeNav) btn.BackColor = SidebarBg; };
        btn.Click += (_, _) =>
        {
            SetActiveNav(btn);
            onClick();
        };

        _navButtons.Add(btn);
        parent.Controls.Add(btn);
        return btn;
    }

    private void SetActiveNav(Button active)
    {
        _activeNav = active;
        foreach (var b in _navButtons)
        {
            b.BackColor = b == active ? SidebarActive : SidebarBg;
            b.ForeColor = b == active ? Color.White : ColorTranslator.FromHtml("#CBD5E1");
            b.Font = b == active ? UITheme.FontBold(9.5f) : UITheme.FontRegular(9.5f);
        }
    }

    private void ClearContent()
    {
        if (_embeddedForm != null)
        {
            pnlContent.Controls.Remove(_embeddedForm);
            _embeddedForm.Close();
            _embeddedForm.Dispose();
            _embeddedForm = null;
        }
        foreach (Control c in pnlContent.Controls.Cast<Control>().ToList())
        {
            pnlContent.Controls.Remove(c);
            c.Dispose();
        }
    }

    private void EmbedForm(string title, Form form)
    {
        ClearContent();
        lblPageTitle.Text = title;
        _embeddedForm = form;
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(form);
        form.Show();
    }

    // ─────────────────────── 1. TRANG CHỦ (TỔNG QUAN THEO QUYỀN) ───────────────────────

    private void ShowTrangChu()
    {
        ClearContent();
        var isCitizen = IsCitizenRole();
        var isMorgue = string.Equals(AccessControl.RoleCode, RoleMorgue, StringComparison.OrdinalIgnoreCase);

        lblPageTitle.Text = isCitizen ? "Cổng thông tin công dân" : "Tổng quan hệ thống";

        var pnlCards = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 116,
            RowCount = 1,
            BackColor = UITheme.Bg
        };

        // Phân tách rõ thống kê được phép xem theo từng vai trò
        var lblCard1 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = UITheme.Navy };
        var lblCard2 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = UITheme.Green };
        var lblCard3 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = UITheme.Red };
        var lblCard4 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = ColorTranslator.FromHtml("#7c3aed") };
        var lblCard5 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = UITheme.Navy };
        var lblCard6 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = UITheme.Green };
        var lblCard7 = new Label { Text = "0", AutoSize = true, Font = UITheme.FontHeading(18f), ForeColor = ColorTranslator.FromHtml("#7c3aed") };

        if (isCitizen)
        {
            // Người dân chỉ được xem dữ liệu của chính mình (Scope = OWN), tuyệt đối không xem số liệu thi thể / điều tra nội bộ
            pnlCards.ColumnCount = 3;
            for (int i = 0; i < 3; i++) pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlCards.Controls.Add(CreateOverviewCard("📢 Tin báo đã gửi", lblCard1, "Số tin báo của bạn", UITheme.Blue), 0, 0);
            pnlCards.Controls.Add(CreateOverviewCard("⏳ Đang chờ xử lý", lblCard2, "Tin báo mới / đang xác minh", UITheme.Green), 1, 0);
            pnlCards.Controls.Add(CreateOverviewCard("🔔 Thông báo mới", lblCard3, "Thông báo gửi tới bạn", ColorTranslator.FromHtml("#7c3aed")), 2, 0);
        }
        else if (isMorgue)
        {
            // Nhà xác chỉ xem dữ liệu lưu trữ và hồ sơ thi thể (PARTIAL)
            pnlCards.ColumnCount = 3;
            for (int i = 0; i < 3; i++) pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            pnlCards.Controls.Add(CreateOverviewCard("🗂️ Thi thể đang lưu giữ", lblCard1, "Tại nhà xác / kho lạnh", UITheme.Navy, ShowQuanLyThiThe), 0, 0);
            pnlCards.Controls.Add(CreateOverviewCard("🧊 Ngăn lạnh còn trống", lblCard2, "Sẵn sàng tiếp nhận", UITheme.Green, ShowViTriLuuTru), 1, 0);
            pnlCards.Controls.Add(CreateOverviewCard("🔍 Đang xác minh", lblCard3, "Chờ kết quả đối chiếu", ColorTranslator.FromHtml("#7c3aed"), ShowDoiChieuXacMinh), 2, 0);
        }
        else
        {
            // 7 thẻ chỉ số từ view v_BangDieuKhien cho Cán bộ Công an / Quản trị viên (click chuyển hướng trực tiếp)
            pnlCards.Height = 196;
            pnlCards.RowCount = 2;
            pnlCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            pnlCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            pnlCards.ColumnCount = 4;
            for (int i = 0; i < 4; i++) pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            pnlCards.Controls.Add(CreateOverviewCard("📢 Tin báo chờ tiếp nhận", lblCard1, "Mới tiếp nhận", UITheme.ControlRed, ShowQuanLyTinBao), 0, 0);
            pnlCards.Controls.Add(CreateOverviewCard("🗂️ Thi thể đang xử lý", lblCard2, "Chưa bàn giao / đóng", UITheme.DeusGold, ShowQuanLyThiThe), 1, 0);
            pnlCards.Controls.Add(CreateOverviewCard("👤 Mất tích đang tìm", lblCard3, "Đang tìm kiếm / nghi vấn", UITheme.ControlRed, ShowQuanLyNguoiMatTich), 2, 0);
            pnlCards.Controls.Add(CreateOverviewCard("✅ Đã xác định danh tính", lblCard4, "Đã xác định / bàn giao", UITheme.MagnusGreen, ShowQuanLyThiThe), 3, 0);
            pnlCards.Controls.Add(CreateOverviewCard("📁 Tổng số hồ sơ thi thể", lblCard5, "Toàn bộ trên hệ thống", UITheme.Navy, ShowQuanLyThiThe), 0, 1);
            pnlCards.Controls.Add(CreateOverviewCard("🧊 Vị trí kho còn trống", lblCard6, "Ngăn lạnh sẵn sàng", UITheme.MagnusGreen, ShowViTriLuuTru), 1, 1);
            pnlCards.Controls.Add(CreateOverviewCard("⚖️ Xác minh chờ duyệt", lblCard7, "Chờ cấp trên phê duyệt", UITheme.DeusGold, ShowDoiChieuXacMinh), 2, 1);
        }

        // Khu vực dưới: Bảng bên trái + Thông báo mới bên phải
        var tblBottom = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 460,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 12, 0, 0),
            BackColor = UITheme.Bg
        };
        tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));
        tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));

        var leftTitle = isCitizen ? "Tin báo của bạn gần đây" : "Hồ sơ thi thể cần xử lý";
        var pnlLeftCard = CreateSectionCard(leftTitle);

        // Nếu là người dân: thêm nút khai báo nhanh ngay trên góc phải thẻ
        if (isCitizen && AccessControl.Can(ResourceIncident, ActionCreate))
        {
            var pnlQuick = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, FlowDirection = FlowDirection.RightToLeft, BackColor = Color.White };
            var btnGuiNhanh = new Button
            {
                Text = "+ Gửi tin báo mới",
                AutoSize = true,
                MinimumSize = new Size(150, 34),
                Padding = new Padding(12, 0, 12, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.Navy,
                ForeColor = Color.White,
                Font = UITheme.FontBold(9f),
                Cursor = Cursors.Hand
            };
            btnGuiNhanh.FlatAppearance.BorderSize = 0;
            btnGuiNhanh.Click += (_, _) =>
            {
                using var f = new FrmTiepNhanTinBao();
                if (f.ShowDialog(this) == DialogResult.OK) ShowTrangChu();
            };
            pnlQuick.Controls.Add(btnGuiNhanh);
            pnlLeftCard.Controls.Add(pnlQuick);
        }

        var dgvHoSo = CreateCleanGrid();
        if (isCitizen)
        {
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "STT", FillWeight = 32 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ma", HeaderText = "Mã tin", FillWeight = 70 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "TieuDe", HeaderText = "Nội dung / Địa điểm", FillWeight = 175 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời gian gửi", FillWeight = 95 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 85 });
        }
        else
        {
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "STT", FillWeight = 32 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "Loai", HeaderText = "Loại hồ sơ", FillWeight = 75 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ma", HeaderText = "Mã hồ sơ", FillWeight = 75 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời gian phát hiện", FillWeight = 105 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 95 });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaRaw", Visible = false });
            dgvHoSo.Columns.Add(new DataGridViewTextBoxColumn { Name = "StatusCode", Visible = false });

            dgvHoSo.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || dgvHoSo.Columns[e.ColumnIndex].Name != "TrangThai") return;
                var code = dgvHoSo.Rows[e.RowIndex].Cells["StatusCode"].Value?.ToString();
                if (!string.IsNullOrEmpty(code) && Body.IsValidStatus(code))
                {
                    e.CellStyle!.BackColor = ColorTranslator.FromHtml(Body.GetStatusColorHex(code));
                    e.CellStyle.ForeColor = ColorTranslator.FromHtml(Body.GetStatusTextColorHex(code));
                    e.CellStyle.Font = UITheme.FontBold(8.5f);
                }
            };

            dgvHoSo.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                if (dgvHoSo.Rows[e.RowIndex].Cells["MaRaw"].Value is long id &&
                    AccessControl.Can(ResourceBody, ActionView))
                {
                    using var f = new FrmChiTietThiThe(id);
                    if (f.ShowDialog(this) == DialogResult.OK) ShowTrangChu();
                }
            };
        }

        pnlLeftCard.Controls.Add(dgvHoSo);
        dgvHoSo.BringToFront();

        // Thông báo mới (tự co giãn theo chiều rộng, không thanh cuộn ngang)
        var pnlRightCard = CreateSectionCard("Thông báo mới");
        var flowThongBao = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(2, 4, 2, 4)
        };
        flowThongBao.Resize += (_, _) =>
        {
            var targetW = Math.Max(220, flowThongBao.ClientSize.Width - 18);
            foreach (Control c in flowThongBao.Controls)
                c.Width = targetW;
        };
        pnlRightCard.Controls.Add(flowThongBao);
        flowThongBao.BringToFront();

        tblBottom.Controls.Add(pnlLeftCard, 0, 0);
        tblBottom.Controls.Add(pnlRightCard, 1, 0);

        pnlContent.Controls.Add(tblBottom);

        // Tổng quan công suất kho lưu trữ (Task 7.3) - hiển thị cho vai trò có quyền STORAGE:VIEW (không áp dụng cho người dân)
        var showStorageKpi = !isCitizen && AccessControl.Can(ResourceStorage, ActionView);
        MortuaryKpiStrip? storageKpiStrip = null;
        if (showStorageKpi)
        {
            storageKpiStrip = new MortuaryKpiStrip { Dock = DockStyle.Fill };
            var pnlStorageKpi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 122,
                Padding = new Padding(0, 10, 0, 0),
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
            pnlStorageKpi.Controls.Add(storageKpiStrip);
            pnlStorageKpi.Controls.Add(lblStorageSection);
            pnlContent.Controls.Add(pnlStorageKpi);
        }

        pnlContent.Controls.Add(pnlCards);

        // Thanh lối tắt thao tác nhanh (Quick Actions) cho Cán bộ Công an / Quản trị viên (Task 10.5)
        if (!isCitizen && !isMorgue)
        {
            var pnlQuickActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 6, 0, 6),
                BackColor = Color.Transparent,
                WrapContents = true
            };

            void AddQuickAction(string text, Color bg, Action action, bool visible = true)
            {
                if (!visible) return;
                var btn = new Button
                {
                    Text = text,
                    AutoSize = true,
                    MinimumSize = new Size(155, 34),
                    Padding = new Padding(12, 0, 12, 0),
                    Margin = new Padding(0, 0, 10, 6),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = bg,
                    ForeColor = Color.White,
                    Font = UITheme.FontBold(8.5f),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (_, _) => action();
                pnlQuickActions.Controls.Add(btn);
            }

            AddQuickAction("🗂️ Lập hồ sơ thi thể", UITheme.Navy, ShowQuanLyThiThe, AccessControl.Can(ResourceBody, ActionView));
            AddQuickAction("📢 Tiếp nhận tin báo", UITheme.ControlRed, () =>
            {
                using var f = new FrmTiepNhanTinBao();
                if (f.ShowDialog(this) == DialogResult.OK) ShowTrangChu();
            }, AccessControl.Can(ResourceIncident, ActionCreate));
            AddQuickAction("🔎 Theo dõi tin báo", UITheme.Blue, () =>
            {
                using var f = new FrmTheoDoiTinBao();
                f.ShowDialog(this);
            }, AccessControl.Can(ResourceIncident, ActionView) || AccessControl.Can(ResourceIncident, ActionCreate));
            AddQuickAction("🔍 Đối sánh AI (gợi ý)", ColorTranslator.FromHtml("#9A7418"), ShowDoiChieuXacMinh,
                AccessControl.Can(ResourceMatching, ActionView) || AccessControl.Can(ResourceAiResult, ActionView));
            AddQuickAction("🧊 Xem kho lưu trữ", UITheme.MagnusGreen, ShowViTriLuuTru, AccessControl.Can(ResourceStorage, ActionView));
            AddQuickAction("📜 Lịch sử hồ sơ", UITheme.Navy, () =>
            {
                using var f = new FrmLichSuCase();
                f.ShowDialog(this);
            }, AccessControl.Can(ResourceBody, ActionView) || AccessControl.Can(ResourceAudit, ActionView));
            AddQuickAction("📊 Báo cáo thống kê", UITheme.Blue, () =>
            {
                using var f = new FrmThongKeBaoCao();
                f.ShowDialog(this);
            }, AccessControl.Can(ResourceReport, ActionView) || AccessControl.Can(ResourceVerification, ActionApprove));

            pnlContent.Controls.Add(pnlQuickActions);
            pnlContent.Controls.Add(new Label
            {
                AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(4, 8, 4, 8),
                ForeColor = UITheme.Navy, UseMnemonic = false,
                Text = "Tin khẩn → Tiếp nhận → Lập hồ sơ → Lưu giữ → Đối sánh → Xác minh và duyệt → Bàn giao"
            });
            pnlQuickActions.BringToFront();
            pnlCards.BringToFront();
        }

        // DockStyle.Top xếp theo thứ tự Z ngược, nên khối này phải ở trước để nằm dưới cùng.
        tblBottom.BringToFront();
        if (storageKpiStrip != null) _ = LoadStorageOverviewAsync(storageKpiStrip);

        _ = LoadOverviewDataAsync(isCitizen, isMorgue, lblCard1, lblCard2, lblCard3, lblCard4, lblCard5, lblCard6, lblCard7, dgvHoSo, flowThongBao);
    }

    private async Task LoadStorageOverviewAsync(MortuaryKpiStrip strip)
    {
        if (!AccessControl.Can(ResourceStorage, ActionView))
            return;

        try
        {
            var summary = await _mortuaryService.GetOverviewAsync();
            if (!IsDisposed && !strip.IsDisposed) strip.Bind(summary);
        }
        catch
        {
            if (!IsDisposed && !strip.IsDisposed) strip.SetError();
        }
    }
    private async Task LoadOverviewDataAsync(
        bool isCitizen, bool isMorgue,
        Label lblCard1, Label lblCard2, Label lblCard3, Label lblCard4,
        Label lblCard5, Label lblCard6, Label lblCard7,
        DataGridView dgvHoSo, FlowLayoutPanel flowThongBao)
    {
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();
            var uid = AccessControl.UserId ?? 0;

            if (isCitizen)
            {
                // Chỉ đếm tin báo và thông báo CỦA CHÍNH NGƯỜI DÂN
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = """
                        SELECT
                            (SELECT COUNT(*) FROM dbo.TinBao WHERE MaTaiKhoanTiepNhan = @uid) AS TongCuaToi,
                            (SELECT COUNT(*) FROM dbo.TinBao WHERE MaTaiKhoanTiepNhan = @uid AND TrangThai IN (N'MoiTiepNhan', N'DangXacMinh')) AS ChoXuLy,
                            (SELECT COUNT(*) FROM dbo.ThongBao WHERE MaTaiKhoan = @uid AND TrangThaiDoc = 0) AS ThongBaoChuaDoc
                        """;
                    AddParam(cmd, "@uid", uid);
                    using var r = await cmd.ExecuteReaderAsync();
                    if (await r.ReadAsync() && !IsDisposed)
                    {
                        lblCard1.Text = r.GetInt32(0).ToString();
                        lblCard2.Text = r.GetInt32(1).ToString();
                        lblCard3.Text = r.GetInt32(2).ToString();
                    }
                }

                using (var cmdMyIncidents = conn.CreateCommand())
                {
                    cmdMyIncidents.CommandText = """
                        SELECT TOP 10 MaTin, TieuDe, NgayTiepNhan, TrangThai
                        FROM dbo.TinBao
                        WHERE MaTaiKhoanTiepNhan = @uid
                        ORDER BY MaTinBao DESC
                        """;
                    AddParam(cmdMyIncidents, "@uid", uid);
                    using var ri = await cmdMyIncidents.ExecuteReaderAsync();
                    int stt = 1;
                    while (await ri.ReadAsync() && !IsDisposed)
                    {
                        dgvHoSo.Rows.Add(
                            stt++,
                            ri.GetString(0),
                            ri.GetString(1),
                            ri.GetDateTime(2).ToString("dd/MM/yyyy HH:mm"),
                            ri.GetString(3));
                    }
                }
            }
            else if (isMorgue)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT
                        (SELECT COUNT(*) FROM dbo.HoSoThiThe WHERE TrangThai IN (N'DangLuuGiu', N'TiepTucLuuGiu')) AS DangLuuGiu,
                        (SELECT COUNT(*) FROM dbo.v_TinhTrangViTri WHERE ConTrong > 0) AS NganTrong,
                        (SELECT COUNT(*) FROM dbo.HoSoThiThe WHERE TrangThai = N'DangXacMinh') AS DangXacMinh
                    """;
                using var r = await cmd.ExecuteReaderAsync();
                if (await r.ReadAsync() && !IsDisposed)
                {
                    lblCard1.Text = r.GetInt32(0).ToString();
                    lblCard2.Text = r.GetInt32(1).ToString();
                    lblCard3.Text = r.GetInt32(2).ToString();
                }
            }
            else
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = """
                    SELECT TOP (1)
                        ISNULL(TinBaoChoTiepNhan, 0),
                        ISNULL(ThiTheDangXuLy, 0),
                        ISNULL(MatTichDangTim, 0),
                        ISNULL(ThiTheDaXacDinh, 0),
                        ISNULL(TongThiThe, 0),
                        ISNULL(ViTriTrong, 0),
                        ISNULL(XacMinhChoDuyet, 0)
                    FROM dbo.v_BangDieuKhien;
                    """;
                using var r = await cmd.ExecuteReaderAsync();
                if (await r.ReadAsync() && !IsDisposed)
                {
                    lblCard1.Text = r.GetInt32(0).ToString();
                    lblCard2.Text = r.GetInt32(1).ToString();
                    lblCard3.Text = r.GetInt32(2).ToString();
                    lblCard4.Text = r.GetInt32(3).ToString();
                    lblCard5.Text = r.GetInt32(4).ToString();
                    lblCard6.Text = r.GetInt32(5).ToString();
                    lblCard7.Text = r.GetInt32(6).ToString();
                }
            }

            if (!isCitizen && AccessControl.Can(ResourceBody, ActionView))
            {
                using var cmdBodies = conn.CreateCommand();
                cmdBodies.CommandText = """
                    SELECT TOP 10 MaHoSoThiThe, ThoiGianPhatHien, TrangThai
                    FROM dbo.HoSoThiThe
                    WHERE TrangThai NOT IN (N'DongHoSo')
                    ORDER BY MaHoSoThiThe DESC
                    """;
                using var rb = await cmdBodies.ExecuteReaderAsync();
                int stt = 1;
                while (await rb.ReadAsync() && !IsDisposed)
                {
                    var id = rb.GetInt64(0);
                    var time = rb.GetDateTime(1);
                    var st = rb.GetString(2);
                    dgvHoSo.Rows.Add(stt++, "Thi thể", $"TT-{id:D6}", time.ToString("dd/MM/yyyy HH:mm"), Body.GetStatusLabel(st), id, st);
                }
            }

            using (var cmdTb = conn.CreateCommand())
            {
                cmdTb.CommandText = "SELECT TOP 8 NoiDung, ThoiGian FROM dbo.ThongBao WHERE MaTaiKhoan = @uid ORDER BY ThoiGian DESC";
                AddParam(cmdTb, "@uid", uid);

                using var rt = await cmdTb.ExecuteReaderAsync();
                int count = 0;
                while (await rt.ReadAsync() && !IsDisposed)
                {
                    count++;
                    AddNotificationItem(flowThongBao, rt.GetString(0), rt.GetDateTime(1).ToString("dd/MM/yyyy HH:mm"));
                }
                if (count == 0 && !IsDisposed)
                {
                    AddNotificationItem(flowThongBao, "Chưa có thông báo mới.", DateTime.Now.ToString("HH:mm"));
                }
            }
        }
        catch
        {
            if (!IsDisposed)
                AddNotificationItem(flowThongBao, "Không kết nối được cơ sở dữ liệu để tải thống kê trực tiếp.", DateTime.Now.ToString("HH:mm"));
        }
    }

    private static void AddNotificationItem(FlowLayoutPanel parent, string content, string time)
    {
        var itemWidth = Math.Max(240, parent.ClientSize.Width - 18);
        var item = new Panel
        {
            Width = itemWidth,
            AutoSize = true,
            MinimumSize = new Size(240, 56),
            Padding = new Padding(10, 8, 10, 8),
            Margin = new Padding(0, 0, 0, 8),
            BackColor = UITheme.Soft
        };
        item.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, item.Width - 1, item.Height - 1);
        };

        var lblTime = new Label
        {
            Text = "🕒 " + time,
            Font = UITheme.FontRegular(7.8f),
            ForeColor = UITheme.Muted,
            Dock = DockStyle.Bottom,
            Height = 18,
            TextAlign = ContentAlignment.MiddleRight
        };
        var lblText = new Label
        {
            Text = "• " + content,
            Font = UITheme.FontRegular(8.75f),
            ForeColor = UITheme.DarkText,
            Dock = DockStyle.Top,
            AutoSize = true,
            MaximumSize = new Size(itemWidth - 22, 0)
        };
        item.Resize += (_, _) => lblText.MaximumSize = new Size(Math.Max(180, item.Width - 22), 0);

        item.Controls.Add(lblText);
        item.Controls.Add(lblTime);
        parent.Controls.Add(item);
    }

    // ─────────────────────── 2. QUẢN LÝ TIN BÁO (THEO SCOPE ALL / OWN) ───────────────────────

    private void ShowQuanLyTinBao()
    {
        if (!PermissionUi.Check(this, ResourceIncident, ActionView) && !AccessControl.Can(ResourceIncident, ActionCreate))
            return;

        var isOwnOnly = AccessControl.ScopeOf(ResourceIncident, ActionView) == ScopeOwn;
        EmbedForm(isOwnOnly ? "Tin báo của tôi" : "Quản lý tin báo", new FrmDanhSachTinBao());
    }

    private async Task LoadTinBaoAsync(DataGridView dgv, bool ownOnly)
    {
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != ConnectionState.Open) await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            if (ownOnly)
            {
                cmd.CommandText = """
                    SELECT TOP 50 MaTin, ISNULL(HoTenNguoiBao, N'Ẩn danh'), TieuDe, DiaDiem, ThoiGianXayRa, TrangThai
                    FROM dbo.TinBao
                    WHERE MaTaiKhoanTiepNhan = @uid
                    ORDER BY MaTinBao DESC
                    """;
                AddParam(cmd, "@uid", AccessControl.UserId ?? 0);
            }
            else
            {
                cmd.CommandText = """
                    SELECT TOP 50 MaTin, ISNULL(HoTenNguoiBao, N'Ẩn danh'), TieuDe, DiaDiem, ThoiGianXayRa, TrangThai
                    FROM dbo.TinBao
                    ORDER BY MaTinBao DESC
                    """;
            }

            using var r = await cmd.ExecuteReaderAsync();
            dgv.Rows.Clear();
            while (await r.ReadAsync() && !IsDisposed)
            {
                dgv.Rows.Add(
                    r.GetString(0),
                    r.GetString(1),
                    r.GetString(2),
                    r.GetString(3),
                    r.GetDateTime(4).ToString("dd/MM/yyyy HH:mm"),
                    r.GetString(5));
            }
        }
        catch { /* bỏ qua nếu offline */ }
    }

    // ─────────────────────── 3. CÁC MODULE ĐÃ HOÀN THIỆN ───────────────────────

    private void ShowQuanLyNguoiMatTich()
    {
        if (!PermissionUi.Check(this, ResourceMissingPerson, ActionView)) return;
        EmbedForm("Quản lý hồ sơ người mất tích", new FrmQuanLyNguoiMatTich());
    }

    private void ShowKhoCongDan()
    {
        if (!PermissionUi.Check(this, ResourceMissingPerson, ActionView)) return;
        EmbedForm("Kho Hồ sơ Công dân (CCCD) & Đối chiếu", new FrmHoSoCongDan());
    }

    private void ShowQuanLyThiThe()
    {
        if (!PermissionUi.Check(this, ResourceBody, ActionView)) return;
        EmbedForm("Quản lý hồ sơ thi thể", new FrmQuanLyThiThe());
    }

    private void ShowViTriLuuTru()
    {
        if (!PermissionUi.Check(this, ResourceStorage, ActionView)) return;
        EmbedForm("Quản lý kho lưu trữ & điều phối ngăn lạnh", new FrmQuanLyKhoLuuTru());
    }

    private void ShowBanGiaoThiThe()
    {
        if (!PermissionUi.Check(this, ResourceHandover, ActionView)) return;
        EmbedForm("Quản lý bàn giao thi thể & đóng hồ sơ", new FrmBanGiaoThiThe());
    }

    private void ShowKhoHinhAnh()
    {
        if (!PermissionUi.Check(this, ResourceFile, ActionView)) return;
        EmbedForm("Kho hình ảnh & Tệp đính kèm", new FrmQuanLyHinhAnh());
    }

    private void ShowQuanTriHeThong()
    {
        if (!PermissionUi.Check(this, ResourceAccount, ActionView)) return;
        EmbedForm("Quản trị tài khoản & Phân quyền", new FrmQuanTriHeThongWrapper());
    }

    private void ShowQuanLyDoVat()
    {
        if (!PermissionUi.Check(this, ResourceObject, ActionView)) return;
        EmbedForm("Quản lý Đồ vật cá nhân & Di vật", new FrmQuanLyDoVat());
    }

    private void ShowBaoCaoThongKe()
    {
        if (!AccessControl.Can(ResourceReport, ActionView) && !AccessControl.Can(ResourceVerification, ActionApprove))
        {
            PermissionUi.Check(this, ResourceReport, ActionView);
            return;
        }
        EmbedForm("Báo cáo & Biểu đồ Dashboard", new FrmBieuDoDashboard());
    }

    // ─────────────────────── 4. ĐỐI CHIẾU - XÁC MINH (AI) ───────────────────────

    private void ShowDoiChieuXacMinh()
    {
        ClearContent();
        lblPageTitle.Text = "Đối chiếu - Xác minh danh tính";

        var canViewVerification = AccessControl.Can(ResourceVerification, ActionView)
            || AccessControl.Can(ResourceVerification, ActionApprove);
        var canRunMatching = AccessControl.Can(ResourceMatching, ActionCreate)
            && AccessControl.Can(ResourceBody, ActionView)
            && AccessControl.Can(ResourceMissingPerson, ActionView);

        // Thanh công cụ 1 dòng gọn gàng, đánh số rõ thứ tự bước
        var pnlTopActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(12, 10, 12, 10),
            Margin = new Padding(0, 0, 0, 12),
            WrapContents = true
        };
        pnlTopActions.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlTopActions.Width - 1, pnlTopActions.Height - 1);
        };

        var dgvAiCases = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        dgvAiCases.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Vụ việc / Hồ sơ", FillWeight = 32 });
        dgvAiCases.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ảnh hiện trường", FillWeight = 44 });
        dgvAiCases.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày tải", FillWeight = 24 });
        dgvAiCases.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColPath", Visible = false });
        dgvAiCases.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColLinked", Visible = false });

        void OpenSelectedAi()
        {
            if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;
            if (dgvAiCases.SelectedRows.Count == 0)
            {
                using var fEmpty = new FrmKetQuaAI();
                fEmpty.ShowDialog(this);
                return;
            }
            var row = dgvAiCases.SelectedRows[0];
            var path = row.Cells["ColPath"].Value?.ToString();
            var linked = row.Cells["ColLinked"].Value?.ToString();
            using var f = new FrmKetQuaAI(File.Exists(path) ? path : null, linked);
            f.ShowDialog(this);
        }
        dgvAiCases.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenSelectedAi(); };

        Button MakeStepBtn(string text, Color bg, Color fg, bool enabled, Action onClick)
        {
            var b = new Button
            {
                Text = text,
                UseMnemonic = false,
                AutoSize = true,
                MinimumSize = new Size(180, 36),
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(0, 0, 10, 6),
                FlatStyle = FlatStyle.Flat,
                BackColor = enabled ? bg : UITheme.Soft,
                ForeColor = enabled ? fg : UITheme.Muted,
                Font = UITheme.FontBold(9f),
                Cursor = enabled ? Cursors.Hand : Cursors.Default,
                AccessibleDescription = "Tài khoản chưa được cấp quyền thực hiện bước này.",
                Enabled = enabled
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (_, _) => onClick();
            return b;
        }

        pnlTopActions.Controls.Add(MakeStepBtn("1️⃣  Phân tích ảnh đã chọn (AI)", UITheme.Blue, Color.White,
            AccessControl.Can(ResourceAiResult, ActionView), OpenSelectedAi));
        pnlTopActions.Controls.Add(MakeStepBtn("2️⃣  Tìm danh tính / So sánh ảnh", UITheme.Navy, Color.White,
            canRunMatching, () =>
            {
                if (!PermissionUi.Check(this, ResourceMatching, ActionCreate)
                    || !PermissionUi.Check(this, ResourceBody, ActionView)
                    || !PermissionUi.Check(this, ResourceMissingPerson, ActionView)) return;
                using var f = new FrmDoiSanhXacMinh();
                f.ShowDialog(this);
            }));
        pnlTopActions.Controls.Add(MakeStepBtn("3️⃣  Xác minh và phê duyệt", UITheme.MagnusGreen, Color.White,
            canViewVerification, () =>
            {
                if (!canViewVerification) return;
                using var f = new FrmXacMinhDanhTinh();
                f.ShowDialog(this);
            }));
        pnlTopActions.Controls.Add(MakeStepBtn("📜  Lịch sử xác minh", UITheme.Soft, UITheme.Navy,
            canViewVerification, () =>
            {
                if (!canViewVerification) return;
                using var f = new FrmLichSuXacMinh();
                f.ShowDialog(this);
            }));
        pnlTopActions.Controls.Add(MakeStepBtn("📂  Chọn ảnh ngoài máy", UITheme.Soft, UITheme.Navy,
            AccessControl.Can(ResourceAiResult, ActionView), () =>
            {
                if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;
                using var f = new FrmKetQuaAI();
                f.ShowDialog(this);
            }));

        // 2 bảng song song cân đối toàn bộ không gian bên dưới
        var pnlSplit = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = UITheme.Bg,
            Padding = new Padding(0, 10, 0, 0)
        };
        pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        pnlSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        var cardAi = CreateSectionCard("🖼️ Ảnh vụ việc trong CSDL (bấm đúp để phân tích AI)");
        cardAi.Controls.Add(dgvAiCases);
        dgvAiCases.BringToFront();

        var cardRecentVerif = CreateSectionCard("⚖️ Ca xác minh chờ phê duyệt & gần đây (bấm đúp để mở)");
        cardRecentVerif.Margin = new Padding(12, 0, 0, 0);
        var dgvRecentVerif = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        dgvRecentVerif.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã XM", FillWeight = 14 });
        dgvRecentVerif.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thi thể", FillWeight = 18 });
        dgvRecentVerif.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Người mất tích", FillWeight = 28 });
        dgvRecentVerif.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", FillWeight = 20 });
        dgvRecentVerif.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cập nhật", FillWeight = 20 });
        dgvRecentVerif.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && canViewVerification)
            {
                using var f = new FrmXacMinhDanhTinh();
                f.ShowDialog(this);
            }
        };
        cardRecentVerif.Controls.Add(dgvRecentVerif);
        dgvRecentVerif.BringToFront();

        pnlSplit.Controls.Add(cardAi, 0, 0);
        pnlSplit.Controls.Add(cardRecentVerif, 1, 0);

        pnlContent.Controls.Add(pnlSplit);
        pnlContent.Controls.Add(pnlTopActions);

        _ = LoadCaseImagesForAiAsync(dgvAiCases);
        _ = LoadRecentVerificationsAsync(dgvRecentVerif);
    }

    private static async Task LoadRecentVerificationsAsync(DataGridView grid)
    {
        try
        {
            var data = await new VerificationService().GetVerificationHistoryAsync();
            if (grid.IsDisposed) return;
            grid.Rows.Clear();
            foreach (var r in data.PhienXacMinh.Take(8))
                grid.Rows.Add(r.MaXacMinh, $"TT-{r.MaHoSoThiThe}", r.HoTenNguoiMatTich, r.TrangThaiXacMinh, r.ThoiGianXacMinh.ToString("dd/MM/yyyy HH:mm"));
        }
        catch { /* bỏ qua nếu chưa kết nối DB */ }
    }

    private static async Task LoadCaseImagesForAiAsync(DataGridView grid)
    {
        try
        {
            await using var db = Program.NewDb();
            var imgService = new ImageService(db);
            var list = await db.Images.AsNoTracking()
                .Where(i => i.TrangThai == "HoatDong" && (i.MaHoSoThiThe != null || i.MaTinBao != null))
                .OrderByDescending(i => i.ThoiGianTaiLen)
                .Take(10)
                .ToListAsync();
            if (grid.IsDisposed) return;
            grid.Rows.Clear();
            foreach (var img in list)
            {
                var linked = img.MaHoSoThiThe.HasValue ? $"Body#{img.MaHoSoThiThe.Value}" : $"TinBao#{img.MaTinBao!.Value}";
                var label = img.MaHoSoThiThe.HasValue ? $"Thi thể TT-{img.MaHoSoThiThe.Value}" : $"Tin báo #{img.MaTinBao!.Value}";
                var fullPath = imgService.LayDuongDanVatLy(img.DuongDan);
                grid.Rows.Add(label, img.TenGoc, img.ThoiGianTaiLen.ToLocalTime().ToString("dd/MM HH:mm"), fullPath, linked);
            }
        }
        catch { /* bỏ qua nếu chưa kết nối DB */ }
    }

    // ─────────────────────── 5. MÀN HÌNH CHƯA CẬP NHẬT ───────────────────────

    private void ShowChuaCapNhat(string title, string description)
    {
        ClearContent();
        lblPageTitle.Text = title;

        var card = CreateSectionCard(title);
        var pnlCenter = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        var lblBadge = new Label
        {
            Text = "⏳  Chức năng chưa được cập nhật",
            Font = UITheme.FontHeading(15f),
            ForeColor = UITheme.Navy,
            AutoSize = false,
            Size = new Size(540, 48),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = UITheme.Soft,
            Location = new Point(220, 180)
        };
        var lblDesc = new Label
        {
            Text = description,
            Font = UITheme.FontRegular(10f),
            ForeColor = UITheme.Muted,
            AutoSize = false,
            Size = new Size(540, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(220, 238)
        };

        pnlCenter.Resize += (_, _) =>
        {
            lblBadge.Left = Math.Max(20, (pnlCenter.ClientSize.Width - lblBadge.Width) / 2);
            lblBadge.Top = Math.Max(40, (pnlCenter.ClientSize.Height - 100) / 2);
            lblDesc.Left = lblBadge.Left;
            lblDesc.Top = lblBadge.Bottom + 12;
        };

        pnlCenter.Controls.AddRange(new Control[] { lblBadge, lblDesc });
        card.Controls.Add(pnlCenter);
        pnlCenter.BringToFront();
        pnlContent.Controls.Add(card);
    }

    // ─────────────────────── TIỆN ÍCH UI ───────────────────────

    private static DataGridView CreateCleanGrid()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            BackgroundColor = UITheme.PaperCard,
            BorderStyle = BorderStyle.None,
            GridColor = UITheme.Line,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            EnableHeadersVisualStyles = false
        };
        g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.DeusGold;
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontMono(8.5f, FontStyle.Bold);
        g.ColumnHeadersHeight = 36;
        g.RowTemplate.Height = 34;
        g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#fafbfd");
        g.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#dbeafe");
        g.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
        return g;
    }

    private static Panel CreateOverviewCard(string title, Label lblValue, string sub, Color accent, Action? onClick = null)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 8),
            BackColor = UITheme.PaperCard,
            Cursor = onClick != null ? Cursors.Hand : Cursors.Default
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            using var brush = new SolidBrush(accent);
            e.Graphics.FillRectangle(brush, 0, 0, 5, card.Height);
        };
        card.Resize += (_, _) => card.Invalidate();
        var lblTitle = new Label { Text = title.ToUpperInvariant(), UseMnemonic = false, Font = UITheme.FontMono(8.5f, FontStyle.Bold), ForeColor = UITheme.Muted, Location = new Point(16, 10), AutoSize = true };
        lblValue.Location = new Point(16, 32);
        lblValue.Font = UITheme.FontMono(18f, FontStyle.Bold);
        var lblSub = new Label { Text = sub, UseMnemonic = false, Font = UITheme.FontRegular(8f), ForeColor = UITheme.Muted, Location = new Point(16, 72), AutoSize = true };
        card.Controls.AddRange(new Control[] { lblTitle, lblValue, lblSub });
        if (onClick != null)
        {
            card.Click += (_, _) => onClick();
            lblTitle.Click += (_, _) => onClick();
            lblValue.Click += (_, _) => onClick();
            lblSub.Click += (_, _) => onClick();
        }
        return card;
    }

    private static Panel CreateSectionCard(string title)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = UITheme.PaperCard, Padding = new Padding(16), Margin = new Padding(0, 0, 12, 0) };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            using var accent = new SolidBrush(UITheme.Navy);
            e.Graphics.FillRectangle(accent, 0, 0, card.Width, 3);
        };
        card.Resize += (_, _) => card.Invalidate();
        var lbl = new Label
        {
            Text = title.ToUpperInvariant(),
            UseMnemonic = false,
            AutoEllipsis = false,
            Dock = DockStyle.Top,
            Height = 38,
            Font = UITheme.FontMono(9.5f, FontStyle.Bold),
            ForeColor = UITheme.Navy
        };
        card.Controls.Add(lbl);
        return card;
    }

    private static void AddParam(System.Data.Common.DbCommand cmd, string name, object value)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = name;
        p.Value = value;
        cmd.Parameters.Add(p);
    }

    private static void DrawLogo(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(38f / 64f, 38f / 64f);

        using var red = new SolidBrush(UITheme.Red);
        using var gold = new SolidBrush(UITheme.Gold);
        using var goldPen = new Pen(UITheme.Gold, 2.2f);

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

    private sealed class FrmQuanTriHeThongWrapper : FrmQuanLyNguoiDung { }
}
