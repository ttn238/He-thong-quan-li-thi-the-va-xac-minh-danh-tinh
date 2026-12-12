using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Giao diện Thẩm tra, Xác minh & Phê duyệt danh tính 2 cấp (Task 9.8 — QLTT-92).
/// Hiển thị cặp đối sánh, Phương pháp xác minh, Mức độ chắc chắn (0-100%), Nhận xét, Bằng chứng đính kèm,
/// cùng các nút Kết luận (Khớp / Không khớp) và Phê duyệt (Duyệt / Từ chối).
/// </summary>
public sealed class FrmXacMinhDanhTinh : Form
{
    private static readonly string[] Methods =
    [
        "Nhận dạng trực tiếp",
        "ADN",
        "Vân tay",
        "Răng",
        "Giấy tờ/Đồ vật"
    ];

    private readonly IVerificationService _verificationService;
    private List<VerificationHistoryItemDto> _allItems = [];
    private VerificationHistoryItemDto? _selected;

    private readonly ComboBox cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 175 };
    private readonly DataGridView dgvPhien = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        AutoGenerateColumns = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        BackgroundColor = UITheme.PaperCard,
        BorderStyle = BorderStyle.FixedSingle,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    private readonly Label lblPairTitle = new() { AutoSize = true, Font = UITheme.FontBold(10.5f), ForeColor = UITheme.Navy };
    private readonly Label lblPairMeta = new() { AutoSize = true, Font = UITheme.FontMono(8.5f), ForeColor = UITheme.Muted };

    private readonly ComboBox cboPhuongPhap = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly TrackBar trkChacChan = new() { Minimum = 0, Maximum = 100, Value = 85, TickFrequency = 10, Dock = DockStyle.Fill };
    private readonly NumericUpDown nudChacChan = new() { Minimum = 0, Maximum = 100, Value = 85, Width = 68, Dock = DockStyle.Right };
    private readonly TextBox txtNhanXet = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly TextBox txtBangChung = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly TextBox txtYKienDuyet = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = Color.White };

    private readonly Button btnChonBangChung = MakeBtn("+ Chọn tệp bằng chứng", UITheme.Soft, UITheme.Navy);
    private readonly Button btnKetLuanKhop = MakeBtn("✓ Kết luận: Khớp", UITheme.MagnusGreen, Color.White);
    private readonly Button btnKetLuanKhongKhop = MakeBtn("✕ Kết luận: Không khớp", UITheme.ControlRed, Color.White);
    private readonly Button btnDuyet = MakeBtn("✔ Duyệt kết luận", UITheme.Navy, UITheme.DeusGold);
    private readonly Button btnTuChoiDuyet = MakeBtn("✖ Từ chối duyệt", UITheme.ControlRed, Color.White);

    public FrmXacMinhDanhTinh(IVerificationService? verificationService = null)
    {
        AccessControl.RequireAny((ResourceVerification, ActionView), (ResourceVerification, ActionApprove));
        _verificationService = verificationService ?? new VerificationService();

        Text = "Thẩm tra, Xác minh & Phê duyệt danh tính [CASE-VERIFICATION]";
        ClientSize = new Size(1180, 740);
        MinimumSize = new Size(960, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        _ = LoadSessionsAsync();
    }

    private void BuildUI()
    {
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy, Padding = new Padding(16, 10, 16, 10) };
        pnlHeader.Paint += (_, e) =>
        {
            using var bar = new SolidBrush(UITheme.ControlRed);
            e.Graphics.FillRectangle(bar, 0, 0, 5, pnlHeader.Height);
        };
        pnlHeader.Controls.Add(new Label
        {
            Text = "PHIÊN THẨM TRA, XÁC MINH & PHÊ DUYỆT DANH TÍNH",
            UseMnemonic = false,
            ForeColor = Color.White,
            Font = UITheme.FontMono(11f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(16, 10)
        });
        pnlHeader.Controls.Add(new Label
        {
            Text = "Đánh giá cặp đối sánh, phương pháp giám định, mức độ chắc chắn và phê duyệt 2 cấp",
            ForeColor = UITheme.DeusGold,
            Font = UITheme.FontRegular(8.5f),
            AutoSize = true,
            Location = new Point(16, 36)
        });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            BackColor = UITheme.Bg,
            Padding = new Padding(12)
        };
        Shown += (_, _) =>
        {
            if (split.Width >= 840)
            {
                split.Panel1MinSize = 320;
                split.Panel2MinSize = 480;
                split.SplitterDistance = Math.Clamp(430, split.Panel1MinSize, split.Width - split.Panel2MinSize);
            }
            else if (split.Width > 200)
            {
                split.SplitterDistance = Math.Clamp(split.Width * 40 / 100, split.Panel1MinSize, split.Width - split.Panel2MinSize);
            }
        };

        // Left: Danh sách phiên xác minh
        var pnlLeftFilter = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = UITheme.PaperCard,
            Padding = new Padding(8, 6, 8, 6),
            WrapContents = false
        };
        cboTrangThai.Items.AddRange(["-- Tất cả trạng thái --", "DangXacMinh", "ChoDuyet", "DaDuyet", "TuChoiDuyet"]);
        cboTrangThai.SelectedIndex = 0;
        cboTrangThai.SelectedIndexChanged += (_, _) => RenderGrid();

        var btnLamMoi = MakeBtn("↻ Làm mới", UITheme.Soft, UITheme.Navy);
        btnLamMoi.Click += async (_, _) => await LoadSessionsAsync();
        pnlLeftFilter.Controls.AddRange([cboTrangThai, btnLamMoi]);

        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Phiên", DataPropertyName = "MaXacMinh", FillWeight = 45 });
        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cặp đối sánh", DataPropertyName = "CapHienThi", FillWeight = 115 });
        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Điểm", DataPropertyName = "DiemHienThi", FillWeight = 50 });
        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", DataPropertyName = "TrangThai", FillWeight = 75 });
        dgvPhien.SelectionChanged += (_, _) => OnSelectRow();

        split.Panel1.Controls.Add(dgvPhien);
        split.Panel1.Controls.Add(pnlLeftFilter);

        // Right: Chi tiết & thao tác
        var pnlRight = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UITheme.PaperCard, Padding = new Padding(16) };
        pnlRight.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlRight.Width - 1, pnlRight.Height - 1);
        };

        var pnlPairInfo = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Soft, Padding = new Padding(10) };
        lblPairTitle.Location = new Point(10, 8);
        lblPairMeta.Location = new Point(10, 34);
        pnlPairInfo.Controls.AddRange([lblPairTitle, lblPairMeta]);

        // Form thẩm tra
        var pnlForm = new TableLayoutPanel { Dock = DockStyle.Top, Height = 365, ColumnCount = 2, Padding = new Padding(0, 12, 0, 0) };
        pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        cboPhuongPhap.Items.AddRange(Methods);
        cboPhuongPhap.SelectedIndex = 0;
        trkChacChan.Scroll += (_, _) => nudChacChan.Value = trkChacChan.Value;
        nudChacChan.ValueChanged += (_, _) => trkChacChan.Value = (int)nudChacChan.Value;

        var pnlConfidence = new Panel { Dock = DockStyle.Fill, Height = 40 };
        pnlConfidence.Controls.Add(trkChacChan);
        pnlConfidence.Controls.Add(nudChacChan);

        var pnlEvidence = new Panel { Dock = DockStyle.Fill, Height = 68 };
        btnChonBangChung.Dock = DockStyle.Right;
        btnChonBangChung.Width = 155;
        btnChonBangChung.Click += (_, _) =>
        {
            using var ofd = new OpenFileDialog { Title = "Chọn tệp bằng chứng xác minh" };
            if (ofd.ShowDialog(this) == DialogResult.OK)
                txtBangChung.Text = string.IsNullOrWhiteSpace(txtBangChung.Text) ? ofd.FileName : $"{txtBangChung.Text.Trim()}\r\n{ofd.FileName}";
        };
        pnlEvidence.Controls.Add(txtBangChung);
        pnlEvidence.Controls.Add(btnChonBangChung);

        AddRow(pnlForm, 0, 36, "Phương pháp xác minh:", cboPhuongPhap);
        AddRow(pnlForm, 1, 44, "Mức độ chắc chắn (%):", pnlConfidence);
        AddRow(pnlForm, 2, 74, "Nhận xét chuyên môn:", txtNhanXet);
        AddRow(pnlForm, 3, 74, "Bằng chứng đính kèm:", pnlEvidence);
        AddRow(pnlForm, 4, 66, "Ý kiến phê duyệt:", txtYKienDuyet);

        var flpButtons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 92, Padding = new Padding(0, 10, 0, 0) };
        btnKetLuanKhop.Click += async (_, _) => await ConcludeAsync("Khop");
        btnKetLuanKhongKhop.Click += async (_, _) => await ConcludeAsync("KhongKhop");
        btnDuyet.Click += async (_, _) => await ApproveAsync("Duyet");
        btnTuChoiDuyet.Click += async (_, _) => await ApproveAsync("TuChoi");
        flpButtons.Controls.AddRange([btnKetLuanKhop, btnKetLuanKhongKhop, btnDuyet, btnTuChoiDuyet]);

        pnlRight.Controls.Add(flpButtons);
        pnlRight.Controls.Add(pnlForm);
        pnlRight.Controls.Add(pnlPairInfo);
        flpButtons.BringToFront();

        split.Panel2.Controls.Add(pnlRight);

        Controls.Add(split);
        Controls.Add(pnlHeader);
        UpdateActionButtons();
    }

    private async Task LoadSessionsAsync()
    {
        try
        {
            var history = await _verificationService.GetVerificationHistoryAsync();
            if (IsDisposed) return;
            _allItems = history.PhienXacMinh;
            RenderGrid();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(this, $"Không thể tải danh sách phiên xác minh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RenderGrid()
    {
        var filter = cboTrangThai.SelectedIndex > 0 ? cboTrangThai.SelectedItem?.ToString() : null;
        var rows = _allItems
            .Where(x => filter == null || string.Equals(x.TrangThaiXacMinh, filter, StringComparison.OrdinalIgnoreCase))
            .Select(x => new GridRow
            {
                MaXacMinh = x.MaXacMinh,
                CapHienThi = $"TT#{x.MaHoSoThiThe} ↔ {x.HoTenNguoiMatTich}",
                DiemHienThi = x.DiemDoiSanh.HasValue ? $"{x.DiemDoiSanh:0.##}%" : "-",
                TrangThai = x.TrangThaiXacMinh,
                Source = x
            })
            .ToList();

        dgvPhien.DataSource = rows;
        OnSelectRow();
    }

    private void OnSelectRow()
    {
        _selected = (dgvPhien.CurrentRow?.DataBoundItem as GridRow)?.Source;
        if (_selected == null)
        {
            lblPairTitle.Text = "Chưa chọn phiên xác minh";
            lblPairMeta.Text = "Chọn một phiên ở danh sách bên trái";
            UpdateActionButtons();
            return;
        }

        lblPairTitle.Text = $"Phiên #{_selected.MaXacMinh}: Thi thể #{_selected.MaHoSoThiThe} ↔ {_selected.HoTenNguoiMatTich} (#{_selected.MaHoSoMatTich})";
        lblPairMeta.Text = $"Điểm: {_selected.DiemDoiSanhHienThi} | Trạng thái: {_selected.NhanTrangThaiXacMinh} | Kết quả: {_selected.NhanKetQua} | Người thực hiện: {_selected.NguoiThucHien}";

        var methodIdx = Array.IndexOf(Methods, _selected.PhuongPhap);
        cboPhuongPhap.SelectedIndex = methodIdx >= 0 ? methodIdx : 0;
        var conf = (int)Math.Clamp(Math.Round(_selected.MucDoChacChan ?? 85m), 0, 100);
        nudChacChan.Value = conf;
        trkChacChan.Value = conf;
        txtNhanXet.Text = _selected.NhanXet ?? string.Empty;
        txtBangChung.Text = _selected.BangChung ?? string.Empty;
        txtYKienDuyet.Text = _selected.YKienPheDuyet ?? string.Empty;

        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        var canConfirm = _selected != null
            && AccessControl.Can(ResourceVerification, ActionConfirm)
            && (_selected.TrangThaiXacMinh is "DangXacMinh" or "TuChoiDuyet");
        var canApprove = _selected != null
            && AccessControl.Can(ResourceVerification, ActionApprove)
            && _selected.TrangThaiXacMinh == "ChoDuyet";

        SetEnabled(btnKetLuanKhop, canConfirm, UITheme.MagnusGreen, Color.White);
        SetEnabled(btnKetLuanKhongKhop, canConfirm, UITheme.ControlRed, Color.White);
        SetEnabled(btnDuyet, canApprove, UITheme.Navy, UITheme.DeusGold);
        SetEnabled(btnTuChoiDuyet, canApprove, UITheme.ControlRed, Color.White);
    }

    private async Task ConcludeAsync(string ketLuan)
    {
        if (_selected == null) return;
        var nhanXet = txtNhanXet.Text.Trim();
        if (ketLuan == "KhongKhop" && string.IsNullOrEmpty(nhanXet))
        {
            MessageBox.Show(this, "Vui lòng nhập nhận xét chuyên môn khi kết luận Không khớp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var userId = AccessControl.UserId ?? 0;
            var method = cboPhuongPhap.SelectedItem?.ToString() ?? Methods[0];
            var conf = nudChacChan.Value;
            var evidence = string.IsNullOrWhiteSpace(txtBangChung.Text) ? null : txtBangChung.Text.Trim();

            using var db = Program.NewDb();
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                UPDATE dbo.XacMinh SET PhuongPhap = {method} WHERE MaXacMinh = {_selected.MaXacMinh};
                EXEC dbo.sp_KetLuanXacMinh
                    @MaXacMinh = {_selected.MaXacMinh},
                    @MaTaiKhoan = {userId},
                    @KetLuan = {ketLuan},
                    @NhanXet = {(string.IsNullOrEmpty(nhanXet) ? null : nhanXet)},
                    @MucDoChacChan = {conf},
                    @BangChung = {evidence};
                """);

            MessageBox.Show(this, "Đã lưu kết luận xác minh và chuyển trình phê duyệt.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadSessionsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi kết luận xác minh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task ApproveAsync(string quyetDinh)
    {
        if (_selected == null) return;
        var yKien = txtYKienDuyet.Text.Trim();
        if (quyetDinh == "TuChoi" && string.IsNullOrEmpty(yKien))
        {
            MessageBox.Show(this, "Vui lòng nhập ý kiến chỉ đạo khi từ chối duyệt.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var userId = AccessControl.UserId ?? 0;
            using var db = Program.NewDb();
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                EXEC dbo.sp_DuyetKetLuan
                    @MaXacMinh = {_selected.MaXacMinh},
                    @MaNguoiDuyet = {userId},
                    @QuyetDinh = {quyetDinh},
                    @YKien = {(string.IsNullOrEmpty(yKien) ? null : yKien)};
                """);

            MessageBox.Show(this, quyetDinh == "Duyet" ? "Đã phê duyệt kết luận xác minh." : "Đã từ chối kết luận xác minh.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadSessionsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi phê duyệt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void AddRow(TableLayoutPanel tbl, int row, int height, string label, Control ctrl)
    {
        tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        tbl.Controls.Add(new Label { Text = label, AutoSize = true, Font = UITheme.FontBold(8.5f), ForeColor = UITheme.Navy, Padding = new Padding(0, 6, 0, 0) }, 0, row);
        tbl.Controls.Add(ctrl, 1, row);
    }

    private static Button MakeBtn(string text, Color bg, Color fg)
    {
        var b = new Button
        {
            Text = text,
            AutoSize = true,
            MinimumSize = new Size(120, 34),
            Padding = new Padding(10, 2, 10, 2),
            Margin = new Padding(0, 0, 8, 6),
            FlatStyle = FlatStyle.Flat,
            BackColor = bg,
            ForeColor = fg,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderSize = 0;
        return b;
    }

    private static void SetEnabled(Button btn, bool enabled, Color bg, Color fg)
    {
        btn.Enabled = enabled;
        btn.BackColor = enabled ? bg : UITheme.Soft;
        btn.ForeColor = enabled ? fg : UITheme.Muted;
        btn.Cursor = enabled ? Cursors.Hand : Cursors.Default;
    }

    private sealed class GridRow
    {
        public long MaXacMinh { get; init; }
        public string CapHienThi { get; init; } = string.Empty;
        public string DiemHienThi { get; init; } = string.Empty;
        public string TrangThai { get; init; } = string.Empty;
        public VerificationHistoryItemDto Source { get; init; } = null!;
    }
}
