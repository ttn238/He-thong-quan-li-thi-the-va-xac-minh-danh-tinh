using DeathManagement.API.DTOs.Verification;
using DeathManagement.API.Repositories;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Bảng Lịch sử Xác minh & Phê duyệt danh tính (Task 9.10).
/// Hiển thị toàn bộ lịch sử thẩm tra, kết luận, trình duyệt, phê duyệt / từ chối duyệt
/// từ XacMinh, PheDuyet, DoiSanh và dòng thời gian NhatKyHeThong.
/// </summary>
public sealed class FrmLichSuXacMinh : Form
{
    private readonly IVerificationService? _injectedService;
    private readonly long? _fixedBodyId;
    private readonly long? _fixedMissingPersonId;

    // Filter controls
    private readonly TextBox txtMaThiThe = new() { Width = 110, PlaceholderText = "VD: 1" };
    private readonly TextBox txtMaMatTich = new() { Width = 110, PlaceholderText = "VD: 1" };
    private readonly Button btnTimKiem = new()
    {
        Text = "🔍 Tra cứu",
        AutoSize = true,
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Blue,
        ForeColor = Color.White,
        Font = UITheme.FontBold(8.5f),
        Padding = new Padding(8, 2, 8, 2),
        Cursor = Cursors.Hand
    };
    private readonly Button btnLamMoi = new()
    {
        Text = "🔄 Làm mới",
        AutoSize = true,
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Soft,
        ForeColor = UITheme.Navy,
        Font = UITheme.FontBold(8.5f),
        Padding = new Padding(8, 2, 8, 2),
        Cursor = Cursors.Hand
    };

    // Summary labels
    private readonly Label lblTongPhien = MakeStatLabel();
    private readonly Label lblDaDuyet = MakeStatLabel();
    private readonly Label lblChoDuyet = MakeStatLabel();
    private readonly Label lblTuChoi = MakeStatLabel();

    // Tabs
    private readonly TabControl tabMain = new() { Dock = DockStyle.Fill, Font = UITheme.FontBold(9.5f), Padding = new Point(14, 6) };
    private readonly TabPage tabPhien = new("Lịch sử phiên xác minh & phê duyệt") { BackColor = UITheme.Bg, Padding = new Padding(10) };
    private readonly TabPage tabNhatKy = new("Nhật ký hệ thống (NhatKyHeThong)") { BackColor = UITheme.Bg, Padding = new Padding(10) };

    // Grids & Detail preview
    private readonly DataGridView dgvPhien = CreateStyledGrid();
    private readonly DataGridView dgvNhatKy = CreateStyledGrid();
    private readonly TextBox txtChiTietPhien = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White,
        BorderStyle = BorderStyle.None,
        Font = UITheme.FontRegular(9f),
        ForeColor = UITheme.DarkText
    };
    private readonly Label lblTrangThai = new() { AutoSize = true, Font = UITheme.FontRegular(9f), ForeColor = UITheme.Muted };

    private List<VerificationHistoryItemDto> _items = new();

    public FrmLichSuXacMinh(
        long? maHoSoThiThe = null,
        long? maHoSoMatTich = null,
        IVerificationService? service = null)
    {
        _fixedBodyId = maHoSoThiThe;
        _fixedMissingPersonId = maHoSoMatTich;
        _injectedService = service;

        Text = BuildWindowTitle();
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1340, 780);
        MinimumSize = new Size(1060, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        if (_fixedBodyId.HasValue)
        {
            txtMaThiThe.Text = _fixedBodyId.Value.ToString();
            txtMaThiThe.ReadOnly = true;
        }
        if (_fixedMissingPersonId.HasValue)
        {
            txtMaMatTich.Text = _fixedMissingPersonId.Value.ToString();
            txtMaMatTich.ReadOnly = true;
        }

        BuildUI();
        BindEvents();
        Shown += async (_, _) => await TaiDuLieuAsync();
    }

    private string BuildWindowTitle()
    {
        if (_fixedBodyId.HasValue)
            return $"Lịch sử xác minh — Hồ sơ thi thể #{_fixedBodyId.Value}";
        if (_fixedMissingPersonId.HasValue)
            return $"Lịch sử xác minh — Hồ sơ người mất tích #{_fixedMissingPersonId.Value}";
        return "Lịch sử xác minh & Phê duyệt danh tính";
    }

    private static Label MakeStatLabel() => new()
    {
        AutoSize = true,
        Font = UITheme.FontBold(9f),
        ForeColor = UITheme.Navy,
        Margin = new Padding(0, 6, 18, 0)
    };

    private static DataGridView CreateStyledGrid()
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
            MultiSelect = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false
        };
        g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(8.8f);
        g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        g.RowTemplate.Height = 32;
        g.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
        return g;
    }

    private static DataGridViewTextBoxColumn MakeCol(string prop, string header, int fillWeight = 100, string? format = null)
    {
        var col = new DataGridViewTextBoxColumn
        {
            DataPropertyName = prop,
            HeaderText = header,
            FillWeight = fillWeight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (!string.IsNullOrEmpty(format))
            col.DefaultCellStyle.Format = format;
        return col;
    }

    private void BuildUI()
    {
        // Header Banner
        var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = UITheme.Navy };
        pnlHeader.Controls.Add(new Label
        {
            Text = "LỊCH SỬ XÁC MINH & PHÊ DUYỆT DANH TÍNH",
            UseMnemonic = false,
            Font = UITheme.FontBold(11.5f),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(18, 10)
        });
        pnlHeader.Controls.Add(new Label
        {
            Text = "Truy vết đầy đủ các lần thẩm tra, kết luận, trình duyệt, phê duyệt/từ chối và nhật ký hệ thống",
            UseMnemonic = false,
            Font = UITheme.FontRegular(8.5f),
            ForeColor = UITheme.Gold,
            AutoSize = true,
            Location = new Point(18, 36)
        });

        // Filter + Stats bar
        var pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.White, Padding = new Padding(14, 8, 14, 6) };

        var rowFilter = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 34, WrapContents = false };
        btnTimKiem.FlatAppearance.BorderSize = 0;
        btnLamMoi.FlatAppearance.BorderColor = UITheme.Line;
        rowFilter.Controls.AddRange(
        [
            new Label { Text = "Mã HS Thi thể:", AutoSize = true, Margin = new Padding(0, 6, 4, 0) },
            txtMaThiThe,
            new Label { Text = "Mã HS Mất tích:", AutoSize = true, Margin = new Padding(12, 6, 4, 0) },
            txtMaMatTich,
            btnTimKiem,
            btnLamMoi
        ]);

        var rowStats = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 30, WrapContents = false };
        rowStats.Controls.AddRange([lblTongPhien, lblDaDuyet, lblChoDuyet, lblTuChoi]);

        pnlTopBar.Controls.Add(rowStats);
        pnlTopBar.Controls.Add(rowFilter);

        // Tab 1: Phiên xác minh + Khung chi tiết nhận xét / ý kiến duyệt
        dgvPhien.Columns.AddRange(
            MakeCol(nameof(VerificationHistoryItemDto.MaXacMinh), "Mã XM", 48),
            MakeCol(nameof(VerificationHistoryItemDto.MaHoSoThiThe), "HS Thi thể", 62),
            MakeCol(nameof(VerificationHistoryItemDto.HoTenNguoiMatTich), "Người mất tích", 115),
            MakeCol(nameof(VerificationHistoryItemDto.DiemDoiSanhHienThi), "Điểm ĐS", 62),
            MakeCol(nameof(VerificationHistoryItemDto.PhuongPhap), "Phương pháp", 95),
            MakeCol(nameof(VerificationHistoryItemDto.NguoiThucHien), "Người thẩm tra", 115),
            MakeCol(nameof(VerificationHistoryItemDto.ThoiGianXacMinh), "Thời gian XM", 95, "dd/MM/yyyy HH:mm"),
            MakeCol(nameof(VerificationHistoryItemDto.NhanKetQua), "Kết luận", 85),
            MakeCol(nameof(VerificationHistoryItemDto.MucDoChacChanHienThi), "Độ chắc chắn", 72),
            MakeCol(nameof(VerificationHistoryItemDto.NhanTrangThaiXacMinh), "Trạng thái XM", 95),
            MakeCol(nameof(VerificationHistoryItemDto.NguoiDuyet), "Người duyệt", 110),
            MakeCol(nameof(VerificationHistoryItemDto.NhanTrangThaiPheDuyet), "Trạng thái duyệt", 92),
            MakeCol(nameof(VerificationHistoryItemDto.ThoiGianPheDuyet), "Thời gian duyệt", 95, "dd/MM/yyyy HH:mm"));

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            BackColor = UITheme.Bg
        };
        Shown += (_, _) =>
        {
            if (split.Height > 100)
                split.SplitterDistance = Math.Clamp(330, split.Panel1MinSize, split.Height - split.Panel2MinSize);
        };
        split.Panel1.Controls.Add(dgvPhien);

        var grpDetail = new GroupBox
        {
            Text = "Chi tiết nhận xét thẩm tra, bằng chứng và ý kiến phê duyệt",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(10)
        };
        grpDetail.Controls.Add(txtChiTietPhien);
        split.Panel2.Controls.Add(grpDetail);
        tabPhien.Controls.Add(split);

        // Tab 2: Nhật ký hệ thống
        dgvNhatKy.Columns.AddRange(
            MakeCol(nameof(VerificationAuditEntryDto.MaNhatKy), "Mã NK", 55),
            MakeCol(nameof(VerificationAuditEntryDto.ThoiGian), "Thời gian", 105, "dd/MM/yyyy HH:mm:ss"),
            MakeCol(nameof(VerificationAuditEntryDto.LoaiSuKien), "Loại sự kiện", 105),
            MakeCol(nameof(VerificationAuditEntryDto.HanhDong), "Hành động", 110),
            MakeCol(nameof(VerificationAuditEntryDto.DoiTuongTacDong), "Đối tượng tác động", 180),
            MakeCol(nameof(VerificationAuditEntryDto.NguoiThaoTac), "Người thao tác", 130));
        tabNhatKy.Controls.Add(dgvNhatKy);

        tabMain.TabPages.AddRange([tabPhien, tabNhatKy]);

        // Footer
        var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 32, BackColor = Color.White, Padding = new Padding(14, 6, 14, 4) };
        pnlFooter.Controls.Add(lblTrangThai);

        Controls.Add(tabMain);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTopBar);
        Controls.Add(pnlHeader);
    }

    private void BindEvents()
    {
        btnTimKiem.Click += async (_, _) => await TaiDuLieuAsync();
        btnLamMoi.Click += async (_, _) =>
        {
            if (!_fixedBodyId.HasValue) txtMaThiThe.Clear();
            if (!_fixedMissingPersonId.HasValue) txtMaMatTich.Clear();
            await TaiDuLieuAsync();
        };

        dgvPhien.SelectionChanged += (_, _) => ShowSelectedItemDetails();
    }

    private void ShowSelectedItemDetails()
    {
        if (dgvPhien.CurrentRow?.DataBoundItem is not VerificationHistoryItemDto item)
        {
            txtChiTietPhien.Text = "Chọn một phiên xác minh ở bảng trên để xem đầy đủ nhận xét, bằng chứng và ý kiến phê duyệt.";
            return;
        }

        txtChiTietPhien.Text = string.Join(Environment.NewLine,
        [
            $"Phiên xác minh #{item.MaXacMinh} (Cặp đối sánh #{item.MaDoiSanh}: Thi thể #{item.MaHoSoThiThe} ↔ Người mất tích #{item.MaHoSoMatTich} - {item.HoTenNguoiMatTich})",
            $"• Phương pháp: {item.PhuongPhap ?? "Chưa ghi nhận"}  |  Kết luận: {item.NhanKetQua}  |  Độ chắc chắn: {item.MucDoChacChanHienThi}",
            $"• Người thẩm tra: {item.NguoiThucHien} (lúc {item.ThoiGianXacMinh:dd/MM/yyyy HH:mm})",
            $"• Nhận xét thẩm tra: {item.NhanXet ?? "Không có nhận xét."}",
            $"• Bằng chứng: {item.BangChung ?? "Không có bằng chứng đính kèm."}",
            $"• Phê duyệt: {item.NhanTrangThaiPheDuyet}" + (item.NguoiDuyet != null ? $" — {item.NguoiDuyet} (lúc {item.ThoiGianPheDuyet:dd/MM/yyyy HH:mm})" : ""),
            $"• Ý kiến người duyệt: {item.YKienPheDuyet ?? "Chưa có ý kiến phê duyệt."}"
        ]);
    }

    public async Task TaiDuLieuAsync()
    {
        btnTimKiem.Enabled = btnLamMoi.Enabled = false;
        lblTrangThai.Text = "Đang tải lịch sử xác minh...";

        try
        {
            long? bodyId = _fixedBodyId;
            if (!bodyId.HasValue && !string.IsNullOrWhiteSpace(txtMaThiThe.Text))
            {
                if (!long.TryParse(txtMaThiThe.Text.Trim(), out var parsedBody) || parsedBody <= 0)
                {
                    MessageBox.Show("Mã hồ sơ thi thể phải là số nguyên dương.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bodyId = parsedBody;
            }

            long? missingId = _fixedMissingPersonId;
            if (!missingId.HasValue && !string.IsNullOrWhiteSpace(txtMaMatTich.Text))
            {
                if (!long.TryParse(txtMaMatTich.Text.Trim(), out var parsedMissing) || parsedMissing <= 0)
                {
                    MessageBox.Show("Mã hồ sơ người mất tích phải là số nguyên dương.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                missingId = parsedMissing;
            }

            VerificationHistoryDto dto;
            if (_injectedService != null)
            {
                dto = await _injectedService.GetVerificationHistoryAsync(bodyId, missingId);
            }
            else
            {
                await using var db = Program.NewDb();
                var service = new VerificationService(new VerificationRepository(db));
                dto = await service.GetVerificationHistoryAsync(bodyId, missingId);
            }

            if (IsDisposed) return;

            _items = dto.PhienXacMinh;
            dgvPhien.DataSource = _items;
            dgvNhatKy.DataSource = dto.NhatKyLienQuan;

            lblTongPhien.Text = $"Tổng số phiên: {dto.TongSoPhien}";
            lblDaDuyet.Text = $"Đã duyệt: {dto.SoPhienDaDuyet}";
            lblDaDuyet.ForeColor = ColorTranslator.FromHtml("#15803d");
            lblChoDuyet.Text = $"Chờ duyệt: {dto.SoPhienChoDuyet}";
            lblChoDuyet.ForeColor = ColorTranslator.FromHtml("#b45309");
            lblTuChoi.Text = $"Từ chối / Không khớp: {dto.SoPhienTuChoi}";
            lblTuChoi.ForeColor = ColorTranslator.FromHtml("#b91c1c");

            tabPhien.Text = $"Lịch sử phiên xác minh & phê duyệt ({dto.TongSoPhien})";
            tabNhatKy.Text = $"Nhật ký hệ thống ({dto.NhatKyLienQuan.Count})";

            ShowSelectedItemDetails();
            lblTrangThai.Text = $"Đã tải {dto.TongSoPhien} phiên xác minh và {dto.NhatKyLienQuan.Count} dòng nhật ký lúc {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            lblTrangThai.Text = ex.Message;
            MessageBox.Show(ex.Message, "Lỗi tải lịch sử xác minh", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnTimKiem.Enabled = btnLamMoi.Enabled = true;
        }
    }
}
