using System.Diagnostics;
using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Chi tiết tin báo & Bảng điều khiển xử lý của cán bộ công an (Task 10.7).
/// Thiết kế lấy cảm hứng Bureau / Case-File (Daylight paper #F4EFE6 + Noir header #14171C + Consolas + dải nhấn Control/Deus/Magnus).
/// </summary>
public sealed class FrmChiTietTinBao : Form
{
    private static readonly Color BureauNoir = ColorTranslator.FromHtml("#14171C");
    private static readonly Color BureauPaper = ColorTranslator.FromHtml("#F4EFE6");
    private static readonly Color BureauCard = ColorTranslator.FromHtml("#FAF7F0");
    private static readonly Color BureauBorder = ColorTranslator.FromHtml("#CFC6B4");
    private static readonly Color BureauRed = ColorTranslator.FromHtml("#C92A2A");
    private static readonly Color BureauGreen = ColorTranslator.FromHtml("#1E8E5A");
    private static readonly Color BureauGold = ColorTranslator.FromHtml("#D4AF37");

    private static Font MonoBold(float size) => new("Consolas", size, FontStyle.Bold);
    private static Font MonoRegular(float size) => new("Consolas", size, FontStyle.Regular);

    private readonly int _maTinBao;
    private IncidentDetailDto? _detail;

    private readonly Label lblCaseCode = new() { AutoSize = true, Font = MonoBold(11f), ForeColor = BureauGold };
    private readonly Label lblStatusBadge = new() { AutoSize = true, Font = MonoBold(9f), Padding = new Padding(8, 3, 8, 3) };
    private readonly Label lblTitle = new() { AutoSize = true, Font = UITheme.FontHeading(12.5f), ForeColor = Color.White };
    private readonly Label lblMeta = new() { AutoSize = true, Font = MonoRegular(8.5f), ForeColor = ColorTranslator.FromHtml("#CBD5E1") };

    private readonly TextBox txtNoiDung = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = BureauCard,
        BorderStyle = BorderStyle.FixedSingle,
        Font = UITheme.FontRegular(9.5f)
    };
    private readonly Label lblReporter = new() { AutoSize = true, Font = UITheme.FontRegular(9f), ForeColor = UITheme.DarkText };
    private readonly Label lblDiaDiem = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy, MaximumSize = new Size(340, 0) };
    private readonly FlowLayoutPanel flpImages = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        BackColor = BureauCard,
        Padding = new Padding(6)
    };
    private readonly TextBox txtGhiChu = new()
    {
        Dock = DockStyle.Top,
        Height = 68,
        Multiline = true,
        MaxLength = 1000,
        PlaceholderText = "Nhập ghi chú xử lý / phản hồi cho người báo tin...",
        Font = UITheme.FontRegular(9.5f),
        BackColor = Color.White
    };

    private readonly Button btnTiepNhan = CreateProcessButton("✓ Tiếp nhận", BureauGreen, Color.White);
    private readonly Button btnBoSung = CreateProcessButton("? Yêu cầu bổ sung", BureauGold, BureauNoir);
    private readonly Button btnTuChoi = CreateProcessButton("✕ Từ chối tin giả", BureauRed, Color.White);
    private readonly Button btnXacMinh = CreateProcessButton("🔍 Chuyển xác minh", UITheme.Blue, Color.White);
    private readonly Button btnLapThiThe = CreateProcessButton("🗂️ Lập hồ sơ thi thể từ tin báo này", BureauNoir, BureauGold);

    public bool HasChanges { get; private set; }

    public FrmChiTietTinBao(int maTinBao)
    {
        AccessControl.Require(ResourceIncident, ActionView);
        _maTinBao = maTinBao;

        Text = $"Hồ sơ Tin báo #{maTinBao} [CASE-FILE]";
        ClientSize = new Size(1060, 700);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = BureauPaper;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        _ = LoadDetailAsync();
    }

    private void BuildUI()
    {
        // Header Noir kiểu Bureau Case-File
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = BureauNoir, Padding = new Padding(18, 12, 18, 12) };
        pnlHeader.Paint += (_, e) =>
        {
            using var accent = new SolidBrush(BureauRed);
            e.Graphics.FillRectangle(accent, 0, 0, 6, pnlHeader.Height);
            using var scan = new Pen(Color.FromArgb(24, 255, 255, 255));
            for (int y = 2; y < pnlHeader.Height; y += 4)
                e.Graphics.DrawLine(scan, 6, y, pnlHeader.Width, y);
        };

        lblCaseCode.Location = new Point(18, 10);
        lblStatusBadge.Location = new Point(210, 9);
        lblTitle.Location = new Point(18, 34);
        lblMeta.Location = new Point(18, 60);

        btnLapThiThe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLapThiThe.Location = new Point(pnlHeader.Width - 280, 24);
        btnLapThiThe.Visible = AccessControl.Can(ResourceBody, ActionCreate);
        btnLapThiThe.Click += (_, _) => OpenCreateBodyFromIncident();

        pnlHeader.Controls.AddRange(new Control[] { lblCaseCode, lblStatusBadge, lblTitle, lblMeta, btnLapThiThe });

        // Body 2 cột
        var tblBody = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(14),
            BackColor = BureauPaper
        };
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64f));
        tblBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));

        // Cột trái: Toàn văn + Ảnh đính kèm + Bảng xử lý
        var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };

        var grpContent = CreateCaseSection("TOÀN VĂN NỘI DUNG TIN BÁO", BureauRed);
        grpContent.Dock = DockStyle.Top;
        grpContent.Height = 190;
        grpContent.Controls.Add(txtNoiDung);
        txtNoiDung.BringToFront();

        var grpImages = CreateCaseSection("THƯ VIỆN ẢNH & TỆP ĐÍNH KÈM", BureauGold);
        grpImages.Dock = DockStyle.Fill;
        grpImages.Controls.Add(flpImages);
        flpImages.BringToFront();

        var grpProcess = CreateCaseSection("BẢNG ĐIỀU KHIỂN XỬ LÝ (sp_XuLyTinBao)", BureauGreen);
        grpProcess.Dock = DockStyle.Bottom;
        grpProcess.Height = 165;
        var flpProcessBtns = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            Padding = new Padding(0, 8, 0, 0),
            WrapContents = false
        };
        var canConfirm = AccessControl.Can(ResourceIncident, ActionConfirm);
        flpProcessBtns.Visible = canConfirm;
        btnTiepNhan.Click += async (_, _) => await ProcessAsync("DaTiepNhan");
        btnBoSung.Click += async (_, _) => await ProcessAsync("YeuCauBoSung");
        btnTuChoi.Click += async (_, _) => await ProcessAsync("TuChoi");
        btnXacMinh.Click += async (_, _) => await ProcessAsync("DangXacMinh");
        flpProcessBtns.Controls.AddRange(new Control[] { btnTiepNhan, btnBoSung, btnTuChoi, btnXacMinh });

        grpProcess.Controls.Add(flpProcessBtns);
        grpProcess.Controls.Add(txtGhiChu);
        txtGhiChu.BringToFront();

        pnlLeft.Controls.Add(grpImages);
        pnlLeft.Controls.Add(grpContent);
        pnlLeft.Controls.Add(grpProcess);

        // Cột phải: Người trình báo + Địa điểm bản đồ
        var pnlRight = new Panel { Dock = DockStyle.Fill };

        var grpReporter = CreateCaseSection("THÔNG TIN NGƯỜI TRÌNH BÁO", BureauNoir);
        grpReporter.Dock = DockStyle.Top;
        grpReporter.Height = 165;
        lblReporter.Location = new Point(12, 36);
        grpReporter.Controls.Add(lblReporter);

        var grpLocation = CreateCaseSection("ĐỊA ĐIỂM & BẢN ĐỒ", BureauGreen);
        grpLocation.Dock = DockStyle.Fill;
        lblDiaDiem.Location = new Point(12, 36);
        var btnOpenMap = CreateProcessButton("📍 Mở vị trí trên Google Maps", UITheme.Navy, BureauGold);
        btnOpenMap.Location = new Point(12, 110);
        btnOpenMap.Click += (_, _) =>
        {
            if (_detail == null) return;
            var url = $"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(_detail.DiaDiem)}";
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        };
        grpLocation.Controls.AddRange(new Control[] { lblDiaDiem, btnOpenMap });

        pnlRight.Controls.Add(grpLocation);
        pnlRight.Controls.Add(grpReporter);

        tblBody.Controls.Add(pnlLeft, 0, 0);
        tblBody.Controls.Add(pnlRight, 1, 0);

        Controls.Add(tblBody);
        Controls.Add(pnlHeader);
    }

    private async Task LoadDetailAsync()
    {
        try
        {
            using var db = Program.NewDb();
            var conn = db.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = """
                    SELECT TOP (1)
                        t.MaTinBao,
                        ISNULL(t.MaTin, CONCAT('TB', RIGHT('000000' + CAST(t.MaTinBao AS VARCHAR(10)), 6))) AS MaTin,
                        t.MaLoaiTinBao, l.TenLoaiTinBao, t.TieuDe, t.NoiDung,
                        t.ThoiGianXayRa, t.DiaDiem, t.NguonTin,
                        t.HoTenNguoiBao, t.SoDienThoaiNguoiBao, t.EmailNguoiBao,
                        t.MucDoUuTien, t.TrangThai, t.PhanHoiNguoiBao, t.NgayTiepNhan, t.NgayCapNhat
                    FROM dbo.TinBao t
                    INNER JOIN dbo.LoaiTinBao l ON l.MaLoaiTinBao = t.MaLoaiTinBao
                    WHERE t.MaTinBao = @id
                    """;
                var p = cmd.CreateParameter();
                p.ParameterName = "@id";
                p.Value = _maTinBao;
                cmd.Parameters.Add(p);

                using var r = await cmd.ExecuteReaderAsync();
                if (!await r.ReadAsync())
                {
                    MessageBox.Show(this, $"Không tìm thấy tin báo #{_maTinBao}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                _detail = new IncidentDetailDto
                {
                    MaTinBao = r.GetInt32(0),
                    MaTin = r.GetString(1),
                    MaLoaiTinBao = r.GetInt32(2),
                    TenLoaiTinBao = r.GetString(3),
                    TieuDe = r.GetString(4),
                    NoiDung = r.GetString(5),
                    ThoiGianXayRa = r.GetDateTime(6),
                    DiaDiem = r.GetString(7),
                    NguonTin = r.GetString(8),
                    HoTenNguoiBao = r.IsDBNull(9) ? null : r.GetString(9),
                    SoDienThoaiNguoiBao = r.IsDBNull(10) ? null : r.GetString(10),
                    EmailNguoiBao = r.IsDBNull(11) ? null : r.GetString(11),
                    MucDoUuTien = r.GetString(12),
                    TrangThai = r.GetString(13),
                    PhanHoiNguoiBao = r.IsDBNull(14) ? null : r.GetString(14),
                    NgayTiepNhan = r.GetDateTime(15),
                    NgayCapNhat = r.GetDateTime(16)
                };
            }

            // Nạp ảnh từ HinhAnh
            using (var cmdImg = conn.CreateCommand())
            {
                cmdImg.CommandText = "SELECT MaHinhAnh, TenGoc, DuongDan FROM dbo.HinhAnh WHERE MaTinBao = @id ORDER BY NgayTaiLen DESC";
                var p = cmdImg.CreateParameter();
                p.ParameterName = "@id";
                p.Value = _maTinBao;
                cmdImg.Parameters.Add(p);

                using var ri = await cmdImg.ExecuteReaderAsync();
                while (await ri.ReadAsync())
                {
                    _detail.TepDinhKem.Add(new IncidentAttachmentDto
                    {
                        MaHinhAnh = ri.GetInt64(0),
                        TenFile = ri.GetString(1),
                        DuongDan = ri.GetString(2),
                        LoaiTep = "IMAGE"
                    });
                }
            }

            if (!IsDisposed) BindDetail();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(this, $"Lỗi tải chi tiết tin báo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BindDetail()
    {
        if (_detail == null) return;
        lblCaseCode.Text = $"CASE-FILE // {_detail.MaTin}";
        lblStatusBadge.Text = $"[{_detail.NhanTrangThai.ToUpperInvariant()}]";
        lblStatusBadge.BackColor = _detail.TrangThai == "TuChoi" ? BureauRed : BureauGreen;
        lblStatusBadge.ForeColor = Color.White;
        lblTitle.Text = _detail.TieuDe;
        lblMeta.Text = $"Loại: {_detail.TenLoaiTinBao} | Nguồn: {_detail.NhanNguonTin} | Ưu tiên: {_detail.NhanMucDoUuTien} | Xảy ra: {_detail.ThoiGianXayRa:dd/MM/yyyy HH:mm}";

        txtNoiDung.Text = _detail.NoiDung;
        txtGhiChu.Text = _detail.PhanHoiNguoiBao ?? string.Empty;
        lblReporter.Text =
            $"Họ tên: {(_detail.HoTenNguoiBao ?? "Ẩn danh")}\r\n" +
            $"SĐT:    {(_detail.SoDienThoaiNguoiBao ?? "Không cung cấp")}\r\n" +
            $"Email:  {(_detail.EmailNguoiBao ?? "Không cung cấp")}\r\n" +
            $"Gửi lúc: {_detail.NgayTiepNhan:dd/MM/yyyy HH:mm}";
        lblDiaDiem.Text = _detail.DiaDiem;

        flpImages.Controls.Clear();
        if (_detail.TepDinhKem.Count == 0)
        {
            flpImages.Controls.Add(new Label { Text = "Không có ảnh hoặc tệp đính kèm.", AutoSize = true, ForeColor = UITheme.Muted, Padding = new Padding(6) });
        }
        else
        {
            foreach (var att in _detail.TepDinhKem)
            {
                var card = new Panel { Size = new Size(146, 148), Margin = new Padding(4), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
                var pic = new PictureBox { Dock = DockStyle.Top, Height = 86, SizeMode = PictureBoxSizeMode.Zoom, Cursor = Cursors.Hand };
                if (File.Exists(att.DuongDan))
                {
                    try { pic.Image = Image.FromFile(att.DuongDan); } catch { /* ignore unreadable image */ }
                }
                pic.Click += (_, _) =>
                {
                    if (File.Exists(att.DuongDan))
                        Process.Start(new ProcessStartInfo(att.DuongDan) { UseShellExecute = true });
                };
                var lbl = new Label { Text = att.TenFile, Dock = DockStyle.Fill, Font = MonoRegular(7.5f), TextAlign = ContentAlignment.MiddleCenter };
                var btnAi = new Button
                {
                    Text = "🤖 Phân tích AI",
                    Dock = DockStyle.Bottom,
                    Height = 26,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = BureauNoir,
                    ForeColor = BureauGold,
                    Font = MonoBold(7.5f),
                    Cursor = Cursors.Hand
                };
                btnAi.FlatAppearance.BorderSize = 0;
                btnAi.Visible = AccessControl.Can(ResourceAiResult, ActionView);
                btnAi.Click += (_, _) => OpenAiAnalysisForImage(att.DuongDan);
                card.Controls.Add(lbl);
                card.Controls.Add(btnAi);
                card.Controls.Add(pic);
                flpImages.Controls.Add(card);
            }
        }
    }

    private async Task ProcessAsync(string quyetDinh)
    {
        if (_detail == null) return;
        var note = txtGhiChu.Text.Trim();
        if ((quyetDinh == "YeuCauBoSung" || quyetDinh == "TuChoi") && string.IsNullOrEmpty(note))
        {
            MessageBox.Show(this, "Vui lòng nhập ghi chú / phản hồi lý do trước khi yêu cầu bổ sung hoặc từ chối.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var db = Program.NewDb();
            await new TinBaoService(db).XuLyTinBaoAsync(_detail.MaTinBao, quyetDinh, string.IsNullOrEmpty(note) ? null : note);
            HasChanges = true;
            MessageBox.Show(this, "Đã cập nhật trạng thái tin báo thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadDetailAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể xử lý tin báo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenAiAnalysisForImage(string filePath)
    {
        if (_detail == null) return;
        if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;

        using var frmAi = new FrmKetQuaAI(File.Exists(filePath) ? filePath : null, _detail.MaTin);
        frmAi.LocationApplied += loc =>
        {
            var text = string.Join(", ", new[] { loc.Name, loc.AdminArea }.Where(s => !string.IsNullOrWhiteSpace(s)));
            if (!string.IsNullOrWhiteSpace(text))
                txtGhiChu.Text = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? $"Địa điểm AI: {text}" : $"{txtGhiChu.Text.Trim()}\r\nĐịa điểm AI: {text}";
        };
        frmAi.ProfileApplied += payload =>
        {
            var summary = payload.BuildSummary();
            if (!string.IsNullOrWhiteSpace(summary))
                txtGhiChu.Text = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? summary : $"{txtGhiChu.Text.Trim()}\r\n{summary}";
        };
        frmAi.ShowDialog(this);
    }

    private void OpenCreateBodyFromIncident()
    {
        if (_detail == null) return;
        if (!PermissionUi.Check(this, ResourceBody, ActionCreate)) return;

        using var frm = new FrmLapHoSoThiThe();
        frm.PrefillFromIncident(
            _detail.MaTinBao,
            _detail.ThoiGianXayRa,
            _detail.DiaDiem,
            $"Tiếp nhận từ tin báo {_detail.MaTin}: {_detail.TieuDe}");
        if (frm.ShowDialog(this) == DialogResult.OK && frm.MaHoSoVuaTao.HasValue)
        {
            HasChanges = true;
            MessageBox.Show(
                this,
                $"Đã lập hồ sơ thi thể #{frm.MaHoSoVuaTao.Value} và kế thừa thông tin + ảnh từ tin báo {_detail.MaTin}!",
                "Hoàn tất",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private static Panel CreateCaseSection(string title, Color accent)
    {
        var p = new Panel { BackColor = BureauCard, Padding = new Padding(10, 30, 10, 10), Margin = new Padding(0, 0, 0, 10) };
        p.Paint += (_, e) =>
        {
            using var border = new Pen(BureauBorder);
            e.Graphics.DrawRectangle(border, 0, 0, p.Width - 1, p.Height - 1);
            using var bar = new SolidBrush(accent);
            e.Graphics.FillRectangle(bar, 0, 0, 4, p.Height);
        };
        p.Controls.Add(new Label
        {
            Text = title,
            Font = MonoBold(8.5f),
            ForeColor = BureauNoir,
            Location = new Point(10, 8),
            AutoSize = true
        });
        return p;
    }

    private static Button CreateProcessButton(string text, Color bg, Color fg)
    {
        var btn = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(115, 32),
            Padding = new Padding(10, 2, 10, 2),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = fg,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
