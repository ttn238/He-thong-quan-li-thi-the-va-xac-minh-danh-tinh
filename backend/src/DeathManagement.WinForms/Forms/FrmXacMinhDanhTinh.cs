using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Entities;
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
public partial class FrmXacMinhDanhTinh : Form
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

    public FrmXacMinhDanhTinh(IVerificationService? verificationService = null)
    {
        AccessControl.RequireAny((ResourceVerification, ActionView), (ResourceVerification, ActionApprove));
        _verificationService = verificationService ?? new VerificationService();

        InitializeComponent();
        FormUi.Configure(this);
        BuildUI();
        UpdateActionButtons();
        Load += async (_, _) => await LoadSessionsAsync();
    }

    private void BuildUI()
    {
        pnlHeader.Paint += (_, e) =>
        {
            using var bar = new SolidBrush(UITheme.ControlRed);
            e.Graphics.FillRectangle(bar, 0, 0, 5, pnlHeader.Height);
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

        cboTrangThai.Items.Add("Tất cả trạng thái");
        foreach (var status in Verification.ValidStatuses)
            cboTrangThai.Items.Add(Verification.GetStatusLabel(status));
        cboTrangThai.SelectedIndex = 0;
        cboTrangThai.SelectedIndexChanged += (_, _) => RenderGrid();

        btnLamMoi.Click += async (_, _) => await LoadSessionsAsync();

        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Phiên", DataPropertyName = "MaXacMinh", FillWeight = 45 });
        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cặp đối sánh", DataPropertyName = "CapHienThi", FillWeight = 115 });
        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Điểm", DataPropertyName = "DiemHienThi", FillWeight = 50 });
        dgvPhien.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", DataPropertyName = "TrangThai", FillWeight = 75 });
        dgvPhien.SelectionChanged += (_, _) => OnSelectRow();

        pnlRight.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlRight.Width - 1, pnlRight.Height - 1);
        };

        cboPhuongPhap.Items.AddRange(Methods);
        cboPhuongPhap.SelectedIndex = 0;
        trkChacChan.Scroll += (_, _) => nudChacChan.Value = trkChacChan.Value;
        nudChacChan.ValueChanged += (_, _) => trkChacChan.Value = (int)nudChacChan.Value;

        btnChonBangChung.Click += (_, _) =>
        {
            using var ofd = new OpenFileDialog { Title = "Chọn tệp bằng chứng xác minh" };
            if (ofd.ShowDialog(this) == DialogResult.OK)
                txtBangChung.Text = string.IsNullOrWhiteSpace(txtBangChung.Text) ? ofd.FileName : $"{txtBangChung.Text.Trim()}\r\n{ofd.FileName}";
        };

        AddRow(pnlForm, 0, 36, "Phương pháp xác minh:", cboPhuongPhap);
        AddRow(pnlForm, 1, 44, "Mức độ chắc chắn (%):", pnlConfidence);
        AddRow(pnlForm, 2, 74, "Nhận xét chuyên môn:", txtNhanXet);
        AddRow(pnlForm, 3, 74, "Bằng chứng đính kèm:", pnlEvidence);
        AddRow(pnlForm, 4, 66, "Ý kiến phê duyệt:", txtYKienDuyet);

        btnKetLuanKhop.Click += async (_, _) => await ConcludeAsync("Khop");
        btnKetLuanKhongKhop.Click += async (_, _) => await ConcludeAsync("KhongKhop");
        btnDuyet.Click += async (_, _) => await ApproveAsync("Duyet");
        btnTuChoiDuyet.Click += async (_, _) => await ApproveAsync("TuChoi");
        flpButtons.BringToFront();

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
        var filter = cboTrangThai.SelectedIndex > 0 ? Verification.ValidStatuses[cboTrangThai.SelectedIndex - 1] : null;
        var rows = _allItems
            .Where(x => filter == null || string.Equals(x.TrangThaiXacMinh, filter, StringComparison.OrdinalIgnoreCase))
            .Select(x => new GridRow
            {
                MaXacMinh = x.MaXacMinh,
                CapHienThi = $"TT#{x.MaHoSoThiThe} ↔ {x.HoTenNguoiMatTich}",
                DiemHienThi = x.DiemDoiSanh.HasValue ? $"{x.DiemDoiSanh:0.##}%" : "-",
                TrangThai = x.NhanTrangThaiXacMinh,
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
        var own = _selected?.MaTaiKhoanThucHien == AccessControl.UserId;
        var canConfirm = _selected != null && own
            && AccessControl.Can(ResourceVerification, ActionConfirm)
            && (_selected.TrangThaiXacMinh is "DangXacMinh" or "TuChoiDuyet");
        var canApprove = _selected != null && !own
            && AccessControl.Can(ResourceVerification, ActionApprove)
            && _selected.TrangThaiXacMinh == "ChoDuyet";

        btnKetLuanKhop.AccessibleDescription = btnKetLuanKhongKhop.AccessibleDescription =
            !AccessControl.Can(ResourceVerification, ActionConfirm) ? "Bạn không có quyền kết luận."
            : _selected != null && !own ? "Chỉ người thực hiện phiên này được kết luận."
            : "Chọn phiên đang xác minh hoặc bị từ chối duyệt.";
        btnDuyet.AccessibleDescription = btnTuChoiDuyet.AccessibleDescription =
            !AccessControl.Can(ResourceVerification, ActionApprove) ? "Chỉ cán bộ phê duyệt được thực hiện bước này."
            : _selected != null && own ? "Cần cán bộ khác duyệt kết luận của bạn."
            : "Chọn phiên đang chờ duyệt.";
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
            var decision = ketLuan == "Khop" ? "Trình duyệt kết luận khớp" : "Kết luận không khớp và loại cặp đối sánh";
            if (!FormUi.Confirm(this, $"{decision} cho phiên xác minh #{_selected.MaXacMinh}?")) return;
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

            MessageBox.Show(this, ketLuan == "Khop" ? "Đã chuyển kết luận cho cán bộ phê duyệt." : "Đã ghi nhận không khớp và loại cặp đối sánh.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        if (!FormUi.Confirm(this, $"{(quyetDinh == "Duyet" ? "Phê duyệt" : "Từ chối")} kết luận của phiên #{_selected.MaXacMinh}?")) return;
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
