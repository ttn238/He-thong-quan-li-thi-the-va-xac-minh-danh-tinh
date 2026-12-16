using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Báo cáo Thống kê chuyên đề theo thời gian và địa bàn (Task 11.3 / QLTT-113):
/// Tin báo, Thi thể (Đã xác định vs Chưa xác định), Người mất tích, Tỷ lệ đối sánh &amp; xác minh.
/// </summary>
public sealed class FrmThongKeBaoCao : Form
{
    private readonly IReportService _service;
    private readonly DateTimePicker dtpTuNgay = new() { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly DateTimePicker dtpDenNgay = new() { ShowCheckBox = true, Checked = false, Format = DateTimePickerFormat.Short, Width = 115 };
    private readonly TextBox txtDiaBan = new() { Width = 190, PlaceholderText = "Tỉnh/TP hoặc Quận/Huyện..." };
    private readonly Button btnLoc = new() { Text = "📊 THỐNG KÊ", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Button btnReset = new() { Text = "Đặt lại", AutoSize = true, Padding = new Padding(10, 6, 10, 6), BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Label lblStatus = new() { AutoSize = true, ForeColor = UITheme.Muted, Padding = new Padding(8, 7, 0, 0) };

    private readonly Label lblKpiTinBao = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Blue };
    private readonly Label lblKpiThiThe = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = ColorTranslator.FromHtml("#d97706") };
    private readonly Label lblKpiMatTich = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Navy };
    private readonly Label lblKpiTyLe = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Green };

    private readonly DataGridView gridBreakdown = CreateGrid();
    private readonly DataGridView gridDiaBan = CreateGrid();
    private readonly DataGridView gridChuaXacDinh = CreateGrid();

    public FrmThongKeBaoCao(IReportService? service = null)
    {
        _service = service ?? new ReportService();
        Text = "Báo cáo Thống kê Chuyên đề (Task 11.3)";
        Size = new Size(1280, 820);
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUi();
        Shown += async (_, _) => await LoadStatsAsync();
        btnLoc.Click += async (_, _) => await LoadStatsAsync();
        btnReset.Click += async (_, _) =>
        {
            dtpTuNgay.Checked = dtpDenNgay.Checked = false;
            txtDiaBan.Text = "";
            await LoadStatsAsync();
        };
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = UITheme.Navy, Padding = new Padding(18, 10, 18, 8) };
        header.Controls.Add(new Label { Text = "THỐNG KÊ CHUYÊN ĐỀ: TIN BÁO, THI THỂ & TỶ LỆ XÁC MINH", Font = UITheme.FontHeading(12.5f), ForeColor = Color.White, AutoSize = true, Location = new Point(18, 10) });
        header.Controls.Add(new Label { Text = "Lọc theo khoảng thời gian & địa bàn; đối chiếu thi thể đã/chưa xác định danh tính, người mất tích và tỷ lệ xác minh khớp.", Font = UITheme.FontRegular(8.8f), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(20, 38) });

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(14, 12, 14, 8), BackColor = Color.White, WrapContents = true };
        toolbar.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(2, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(dtpTuNgay);
        toolbar.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(8, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(dtpDenNgay);
        toolbar.Controls.Add(new Label { Text = "Địa bàn:", AutoSize = true, Margin = new Padding(8, 6, 4, 0), Font = UITheme.FontBold(9) });
        toolbar.Controls.Add(txtDiaBan);
        btnLoc.FlatAppearance.BorderSize = 0;
        btnReset.FlatAppearance.BorderSize = 0;
        toolbar.Controls.Add(btnLoc);
        toolbar.Controls.Add(btnReset);
        toolbar.Controls.Add(lblStatus);

        var kpiRow = new TableLayoutPanel { Dock = DockStyle.Top, Height = 86, ColumnCount = 4, RowCount = 1, Padding = new Padding(12, 8, 12, 4), BackColor = UITheme.Bg };
        for (int i = 0; i < 4; i++) kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        kpiRow.Controls.Add(CreateKpiCard("TỔNG TIN BÁO", lblKpiTinBao), 0, 0);
        kpiRow.Controls.Add(CreateKpiCard("THI THỂ CHƯA XÁC ĐỊNH / TỔNG", lblKpiThiThe), 1, 0);
        kpiRow.Controls.Add(CreateKpiCard("MẤT TÍCH ĐANG TÌM / TÌM THẤY", lblKpiMatTich), 2, 0);
        kpiRow.Controls.Add(CreateKpiCard("TỶ LỆ XÁC MINH KHỚP", lblKpiTyLe), 3, 0);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(12, 6) };

        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Group", HeaderText = "Nhóm thống kê", FillWeight = 85 });
        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Label", HeaderText = "Tiêu chí", FillWeight = 120 });
        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Count", HeaderText = "Số lượng", FillWeight = 45 });
        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Pct", HeaderText = "Tỷ lệ (%)", FillWeight = 45 });
        var tab1 = new TabPage("Phân bố Tin báo / Thi thể / Mất tích");
        tab1.Controls.Add(gridBreakdown);

        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaBan", HeaderText = "Địa bàn", FillWeight = 120 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "TinBao", HeaderText = "Tin báo", FillWeight = 45 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "ChuaXacDinh", HeaderText = "Thi thể chưa XĐ", FillWeight = 55 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DaXacDinh", HeaderText = "Thi thể đã XĐ", FillWeight = 55 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DangTim", HeaderText = "Mất tích đang tìm", FillWeight = 55 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DaTim", HeaderText = "Đã tìm thấy", FillWeight = 55 });
        var tab2 = new TabPage("Thống kê theo Địa bàn");
        tab2.Controls.Add(gridDiaBan);

        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHS", HeaderText = "Mã HS", FillWeight = 35 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời gian phát hiện", FillWeight = 70 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaDiem", HeaderText = "Địa điểm", FillWeight = 120 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "GioiTinh", HeaderText = "Giới tính / Tuổi", FillWeight = 60 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 60 });
        var tab3 = new TabPage("Thi thể chưa xác định danh tính");
        tab3.Controls.Add(gridChuaXacDinh);

        tabs.TabPages.AddRange([tab1, tab2, tab3]);

        var bodyWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12), BackColor = UITheme.Bg };
        bodyWrap.Controls.Add(tabs);

        Controls.Add(bodyWrap);
        Controls.Add(kpiRow);
        Controls.Add(toolbar);
        Controls.Add(header);
    }

    private static Panel CreateKpiCard(string title, Label valueLabel)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12, 8, 12, 8) };
        p.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
        };
        var lblTitle = new Label { Text = title, Dock = DockStyle.Top, Height = 20, Font = UITheme.FontBold(8f), ForeColor = UITheme.Muted };
        valueLabel.Dock = DockStyle.Fill;
        p.Controls.Add(valueLabel);
        p.Controls.Add(lblTitle);
        return p;
    }

    private static DataGridView CreateGrid()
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
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None
        };
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        g.RowTemplate.Height = 30;
        return g;
    }

    private async Task LoadStatsAsync()
    {
        btnLoc.Enabled = btnReset.Enabled = false;
        lblStatus.Text = "Đang tổng hợp số liệu…";
        try
        {
            var filter = new ThematicStatisticsFilterRequest
            {
                TuNgay = dtpTuNgay.Checked ? dtpTuNgay.Value.Date : null,
                DenNgay = dtpDenNgay.Checked ? dtpDenNgay.Value.Date : null,
                DiaBan = string.IsNullOrWhiteSpace(txtDiaBan.Text) ? null : txtDiaBan.Text.Trim()
            };
            var data = await _service.GetThematicStatisticsAsync(filter);

            lblKpiTinBao.Text = $"{data.TongTinBao}";
            lblKpiThiThe.Text = $"{data.ThiTheChuaXacDinh} / {data.TongThiThe} (XĐ {data.TyLeXacDinhDanhTinh:0.#}%)";
            lblKpiMatTich.Text = $"{data.MatTichDangTimKiem} / {data.MatTichDaTimThay}";
            lblKpiTyLe.Text = $"{data.TyLeXacMinhThanhCong:0.#}% ({data.XacMinhKhop}/{data.TongPhienXacMinh})";

            gridBreakdown.Rows.Clear();
            void AddGroup(string gName, IEnumerable<CountBreakdownItemDto> items)
            {
                foreach (var it in items)
                    gridBreakdown.Rows.Add(gName, it.Label, it.Count, $"{it.Percentage:0.#}%");
            }
            AddGroup("Tin báo (Trạng thái)", data.TinBaoTheoTrangThai);
            AddGroup("Tin báo (Ưu tiên)", data.TinBaoTheoMucDoUuTien);
            AddGroup("Hồ sơ thi thể", data.ThiTheTheoTrangThai);
            AddGroup("Người mất tích", data.MatTichTheoTrangThai);

            gridDiaBan.Rows.Clear();
            foreach (var r in data.ThongKeTheoDiaBan)
                gridDiaBan.Rows.Add(r.DiaBan, r.SoTinBao, r.ThiTheChuaXacDinh, r.ThiTheDaXacDinh, r.NguoiMatTichDangTim, r.NguoiMatTichDaTimThay);

            gridChuaXacDinh.Rows.Clear();
            foreach (var b in data.ThiTheChuaXacDinhGanDay)
                gridChuaXacDinh.Rows.Add($"#{b.MaHoSoThiThe}", b.ThoiGianPhatHien.ToString("dd/MM/yyyy HH:mm"), b.DiaDiem, $"{b.GioiTinh}{(b.TuoiUocLuong.HasValue ? $" · ~{b.TuoiUocLuong}t" : "")}", b.TrangThai);

            lblStatus.Text = $"Cập nhật lúc {data.ThoiGianTaoBaoCao:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Lỗi: " + ex.Message;
        }
        finally
        {
            btnLoc.Enabled = btnReset.Enabled = true;
        }
    }
}
