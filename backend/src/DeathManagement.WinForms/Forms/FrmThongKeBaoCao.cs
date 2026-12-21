using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Báo cáo Thống kê chuyên đề theo thời gian và địa bàn (Task 11.3 / QLTT-113):
/// Tin báo, Thi thể (Đã xác định vs Chưa xác định), Người mất tích, Tỷ lệ đối sánh &amp; xác minh.
/// </summary>
public partial class FrmThongKeBaoCao : Form
{
    private readonly IReportService _service;

    public FrmThongKeBaoCao(IReportService? service = null)
    {
        _service = service ?? new ReportService();
        InitializeComponent();
        FormUi.Configure(this);
        SetupGridColumns();
        WireCardBorders();

        Shown += async (_, _) => await LoadStatsAsync();
        btnLoc.Click += async (_, _) => await LoadStatsAsync();
        btnReset.Click += async (_, _) =>
        {
            dtpTuNgay.Checked = dtpDenNgay.Checked = false;
            txtDiaBan.Text = "";
            await LoadStatsAsync();
        };
    }

    private void WireCardBorders()
    {
        foreach (var p in new[] { pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4 })
        {
            p.Paint += (_, e) =>
            {
                using var pen = new Pen(UITheme.Line);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }
    }

    private void SetupGridColumns()
    {
        foreach (var g in new[] { gridBreakdown, gridDiaBan, gridChuaXacDinh })
        {
            g.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Navy;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
            g.RowTemplate.Height = 30;
        }

        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Group", HeaderText = "Nhóm thống kê", FillWeight = 85 });
        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Label", HeaderText = "Tiêu chí", FillWeight = 120 });
        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Count", HeaderText = "Số lượng", FillWeight = 45 });
        gridBreakdown.Columns.Add(new DataGridViewTextBoxColumn { Name = "Pct", HeaderText = "Tỷ lệ (%)", FillWeight = 45 });

        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaBan", HeaderText = "Địa bàn", FillWeight = 120 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "TinBao", HeaderText = "Tin báo", FillWeight = 45 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "ChuaXacDinh", HeaderText = "Thi thể chưa XĐ", FillWeight = 55 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DaXacDinh", HeaderText = "Thi thể đã XĐ", FillWeight = 55 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DangTim", HeaderText = "Mất tích đang tìm", FillWeight = 55 });
        gridDiaBan.Columns.Add(new DataGridViewTextBoxColumn { Name = "DaTim", HeaderText = "Đã tìm thấy", FillWeight = 55 });

        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHS", HeaderText = "Mã HS", FillWeight = 35 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời gian phát hiện", FillWeight = 70 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiaDiem", HeaderText = "Địa điểm", FillWeight = 120 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "GioiTinh", HeaderText = "Giới tính / Tuổi", FillWeight = 60 });
        gridChuaXacDinh.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 60 });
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
