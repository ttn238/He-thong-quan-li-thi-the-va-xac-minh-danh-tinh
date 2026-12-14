using System.Drawing.Drawing2D;
using DeathManagement.API.DTOs.Report;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Dashboard biểu đồ thống kê trực quan phục vụ lãnh đạo (Task 10.14).
/// Gồm 3 biểu đồ GDI+ có ToolTip chi tiết khi rê chuột:
/// (1) Cột/Đường 12 tháng, (2) Tròn trạng thái hồ sơ thi thể, (3) Thanh ngang công suất kho theo Khu vực.
/// </summary>
public sealed class FrmBieuDoDashboard : Form
{
    private readonly IReportService? _injectedService;
    private readonly NumericUpDown nudNam = new()
    {
        Minimum = 2000,
        Maximum = 2100,
        Value = DateTime.Now.Year,
        Width = 78,
        Font = UITheme.FontBold(9.5f)
    };
    private readonly Button btnTaiLai = new()
    {
        Text = "Tải lại",
        AutoSize = true,
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Navy,
        ForeColor = Color.White,
        Font = UITheme.FontBold(8.5f),
        Padding = new Padding(12, 2, 12, 2),
        Cursor = Cursors.Hand
    };
    private readonly ComboBox cboDataset = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 175,
        Font = UITheme.FontRegular(8.8f),
        Margin = new Padding(10, 2, 4, 0)
    };
    private readonly Button btnXuatBaoCao = new()
    {
        Text = "Xuất báo cáo",
        AutoSize = true,
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.FromArgb(16, 124, 65),
        ForeColor = Color.White,
        Font = UITheme.FontBold(8.5f),
        Padding = new Padding(12, 2, 12, 2),
        Margin = new Padding(4, 0, 0, 0),
        Cursor = Cursors.Hand
    };
    private readonly Label lblKpi = new()
    {
        AutoSize = true,
        Font = UITheme.FontBold(9f),
        ForeColor = UITheme.Navy,
        Margin = new Padding(16, 6, 0, 0)
    };

    private readonly MonthlyTrendChartControl _monthlyChart = new() { Dock = DockStyle.Fill };
    private readonly StatusPieChartControl _pieChart = new() { Dock = DockStyle.Fill };
    private readonly ZoneBarChartControl _zoneChart = new() { Dock = DockStyle.Fill };

    public FrmBieuDoDashboard(IReportService? service = null)
    {
        _injectedService = service;
        Text = "Dashboard Biểu đồ Thống kê Lãnh đạo";
        Size = new Size(1220, 760);
        MinimumSize = new Size(960, 620);
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        btnTaiLai.Click += async (_, _) => await TaiDuLieuAsync();
        btnXuatBaoCao.Click += async (_, _) => await XuatBaoCaoAsync();
        nudNam.ValueChanged += async (_, _) => await TaiDuLieuAsync();
        Shown += async (_, _) => await TaiDuLieuAsync();
    }

    private void BuildUI()
    {
        // Thanh điều khiển trên cùng
        var pnlTop = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(14, 8, 14, 6),
            WrapContents = false
        };
        btnTaiLai.FlatAppearance.BorderSize = 0;
        btnXuatBaoCao.FlatAppearance.BorderSize = 0;
        cboDataset.Items.AddRange(
        [
            ReportDatasets.ThongKe,
            ReportDatasets.HoSoThiThe,
            ReportDatasets.HoSoNguoiMatTich,
            ReportDatasets.XacMinh,
            ReportDatasets.NhatKyHeThong
        ]);
        cboDataset.SelectedIndex = 0;

        pnlTop.Controls.AddRange(
        [
            new Label { Text = "Năm thống kê:", AutoSize = true, Font = UITheme.FontBold(9f), Margin = new Padding(0, 6, 6, 0) },
            nudNam,
            btnTaiLai,
            cboDataset,
            btnXuatBaoCao,
            lblKpi
        ]);

        // Bố cục 2 hàng: Hàng trên là Biểu đồ 12 tháng, Hàng dưới chia 2 cột (Tròn + Thanh ngang)
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(10),
            BackColor = UITheme.Bg
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));

        var cardMonthly = WrapCard("Biểu đồ 1: Tin báo, Thi thể tiếp nhận && Xác minh thành công theo từng tháng", _monthlyChart);
        var cardPie = WrapCard("Biểu đồ 2: Tỷ lệ phân bổ trạng thái hồ sơ thi thể", _pieChart);
        var cardZone = WrapCard("Biểu đồ 3: Tỷ lệ lấp đầy công suất kho lưu trữ theo từng Khu vực", _zoneChart);

        layout.Controls.Add(cardMonthly, 0, 0);
        layout.SetColumnSpan(cardMonthly, 2);
        layout.Controls.Add(cardPie, 0, 1);
        layout.Controls.Add(cardZone, 1, 1);

        Controls.Add(layout);
        Controls.Add(pnlTop);
    }

    private static GroupBox WrapCard(string title, Control chart)
    {
        var grp = new GroupBox
        {
            Text = title,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9.2f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(10),
            Margin = new Padding(6)
        };
        grp.Controls.Add(chart);
        return grp;
    }

    public async Task TaiDuLieuAsync()
    {
        btnTaiLai.Enabled = false;
        try
        {
            var year = (int)nudNam.Value;
            DashboardChartsDto data;
            if (_injectedService != null)
            {
                data = await _injectedService.GetDashboardChartsAsync(year);
            }
            else
            {
                await using var db = Program.NewDb();
                data = await new ReportService(db).GetDashboardChartsAsync(year);
            }

            if (IsDisposed) return;

            lblKpi.Text = $"Năm {data.Nam}:  {data.TongTinBaoNam} tin báo  |  {data.TongThiTheNam} thi thể tiếp nhận  |  {data.TongXacMinhThanhCongNam} ca xác minh thành công  |  Tổng kho hồ sơ: {data.TongHoSoThiThe}";
            _monthlyChart.SetData(data.ThongKeTheoThang);
            _pieChart.SetData(data.PhanBoTrangThaiThiThe);
            _zoneChart.SetData(data.CongSuatTheoKhu);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show($"Không thể tải dữ liệu biểu đồ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnTaiLai.Enabled = true;
        }
    }

    private async Task XuatBaoCaoAsync()
    {
        var dataset = cboDataset.SelectedItem?.ToString() ?? ReportDatasets.ThongKe;
        var year = (int)nudNam.Value;

        using var sfd = new SaveFileDialog
        {
            Title = "Chọn nơi lưu báo cáo",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV UTF-8 BOM (*.csv)|*.csv|Mẫu in ấn / PDF (*.html)|*.html",
            FileName = $"bao-cao-{dataset.ToLowerInvariant()}-{year}.xlsx"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        btnXuatBaoCao.Enabled = false;
        try
        {
            var ext = Path.GetExtension(sfd.FileName).ToLowerInvariant();
            ExportFileResultDto file;
            if (_injectedService != null)
            {
                file = ext == ".html"
                    ? await _injectedService.ExportSummaryReportAsync(dataset, year)
                    : await _injectedService.ExportToExcelCsvAsync(dataset, ext == ".csv" ? "csv" : "xlsx", year);
            }
            else
            {
                await using var db = Program.NewDb();
                var svc = new ReportService(db);
                file = ext == ".html"
                    ? await svc.ExportSummaryReportAsync(dataset, year)
                    : await svc.ExportToExcelCsvAsync(dataset, ext == ".csv" ? "csv" : "xlsx", year);
            }

            await File.WriteAllBytesAsync(sfd.FileName, file.Content);
            MessageBox.Show(this, $"Đã xuất báo cáo thành công:\n{sfd.FileName}", "Xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể xuất báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnXuatBaoCao.Enabled = true;
        }
    }

    // ─────────────────────── BIỂU ĐỒ 1: CỘT / ĐƯỜNG 12 THÁNG ───────────────────────
    private sealed class MonthlyTrendChartControl : Panel
    {
        private List<MonthlyTrendPointDto> _data = new();
        private readonly ToolTip _tip = new() { AutoPopDelay = 4000, InitialDelay = 120, ReshowDelay = 80 };
        private readonly List<(Rectangle Bounds, MonthlyTrendPointDto Point)> _hitAreas = new();
        private int _hoveredMonth = -1;

        public MonthlyTrendChartControl()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
            MouseMove += OnChartMouseMove;
            MouseLeave += (_, _) => { _hoveredMonth = -1; _tip.Hide(this); Invalidate(); };
        }

        public void SetData(List<MonthlyTrendPointDto> data)
        {
            _data = data ?? new();
            Invalidate();
        }

        private void OnChartMouseMove(object? sender, MouseEventArgs e)
        {
            foreach (var (rect, pt) in _hitAreas)
            {
                if (rect.Contains(e.Location))
                {
                    if (_hoveredMonth != pt.Thang)
                    {
                        _hoveredMonth = pt.Thang;
                        _tip.Show(
                            $"Tháng {pt.Thang}:\n• Tin báo: {pt.SoTinBao}\n• Thi thể tiếp nhận: {pt.SoThiTheTiepNhan}\n• Xác minh thành công: {pt.SoXacMinhThanhCong}",
                            this, e.X + 14, e.Y + 14);
                        Invalidate();
                    }
                    return;
                }
            }
            if (_hoveredMonth != -1)
            {
                _hoveredMonth = -1;
                _tip.Hide(this);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            _hitAreas.Clear();

            // Chú thích (Legend)
            var legendY = 6;
            DrawLegendItem(g, 16, legendY, ColorTranslator.FromHtml("#2563eb"), "Tin báo");
            DrawLegendItem(g, 110, legendY, ColorTranslator.FromHtml("#f59e0b"), "Thi thể tiếp nhận");
            DrawLegendItem(g, 260, legendY, ColorTranslator.FromHtml("#10b981"), "Xác minh thành công (đường)");

            if (_data.Count == 0) return;

            int left = 44, top = 32, right = Width - 18, bottom = Height - 32;
            if (right <= left + 40 || bottom <= top + 40) return;

            int chartW = right - left;
            int chartH = bottom - top;
            int maxVal = Math.Max(1, _data.Max(x => Math.Max(x.SoTinBao, Math.Max(x.SoThiTheTiepNhan, x.SoXacMinhThanhCong))));
            int gridSteps = Math.Min(5, maxVal);

            using var gridPen = new Pen(ColorTranslator.FromHtml("#e2e8f0"));
            using var axisFont = UITheme.FontRegular(8f);
            using var textBrush = new SolidBrush(ColorTranslator.FromHtml("#475569"));

            for (int i = 0; i <= gridSteps; i++)
            {
                float y = bottom - (chartH * i / (float)gridSteps);
                g.DrawLine(gridPen, left, y, right, y);
                int val = (int)Math.Round(maxVal * i / (float)gridSteps);
                g.DrawString(val.ToString(), axisFont, textBrush, 4, y - 7);
            }

            float slotW = chartW / (float)_data.Count;
            float barW = Math.Max(6f, Math.Min(18f, slotW * 0.28f));

            using var bTinBao = new SolidBrush(ColorTranslator.FromHtml("#2563eb"));
            using var bThiThe = new SolidBrush(ColorTranslator.FromHtml("#f59e0b"));
            using var bHover = new SolidBrush(Color.FromArgb(24, 37, 99, 235));
            using var linePen = new Pen(ColorTranslator.FromHtml("#10b981"), 2.4f);
            using var dotBrush = new SolidBrush(ColorTranslator.FromHtml("#10b981"));

            var linePts = new List<PointF>();

            for (int i = 0; i < _data.Count; i++)
            {
                var pt = _data[i];
                float x0 = left + i * slotW;
                var hitRect = new Rectangle((int)x0, top, (int)slotW, chartH);
                _hitAreas.Add((hitRect, pt));

                if (_hoveredMonth == pt.Thang)
                    g.FillRectangle(bHover, hitRect);

                float centerX = x0 + slotW / 2f;
                float hTinBao = chartH * (pt.SoTinBao / (float)maxVal);
                float hThiThe = chartH * (pt.SoThiTheTiepNhan / (float)maxVal);
                float hXacMinh = chartH * (pt.SoXacMinhThanhCong / (float)maxVal);

                g.FillRectangle(bTinBao, centerX - barW - 2, bottom - hTinBao, barW, hTinBao);
                g.FillRectangle(bThiThe, centerX + 2, bottom - hThiThe, barW, hThiThe);

                linePts.Add(new PointF(centerX, bottom - hXacMinh));

                var lblSize = g.MeasureString(pt.NhanThang, axisFont);
                g.DrawString(pt.NhanThang, axisFont, textBrush, centerX - lblSize.Width / 2f, bottom + 6);
            }

            if (linePts.Count > 1)
                g.DrawLines(linePen, linePts.ToArray());

            foreach (var p in linePts)
                g.FillEllipse(dotBrush, p.X - 4, p.Y - 4, 8, 8);
        }

        private static void DrawLegendItem(Graphics g, int x, int y, Color color, string text)
        {
            using var b = new SolidBrush(color);
            using var f = UITheme.FontRegular(8.5f);
            using var tb = new SolidBrush(ColorTranslator.FromHtml("#334155"));
            g.FillRectangle(b, x, y + 2, 12, 12);
            g.DrawString(text, f, tb, x + 16, y);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tip.Dispose();
            base.Dispose(disposing);
        }
    }

    // ─────────────────────── BIỂU ĐỒ 2: TRÒN TRẠNG THÁI THI THỂ ───────────────────────
    private sealed class StatusPieChartControl : Panel
    {
        private List<BodyStatusSliceDto> _slices = new();
        private readonly ToolTip _tip = new() { AutoPopDelay = 4000, InitialDelay = 120, ReshowDelay = 80 };
        private readonly List<(float StartAngle, float SweepAngle, BodyStatusSliceDto Slice)> _arcs = new();
        private RectangleF _pieRect;
        private string? _hoveredCode;

        public StatusPieChartControl()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
            MouseMove += OnPieMouseMove;
            MouseLeave += (_, _) => { _hoveredCode = null; _tip.Hide(this); Invalidate(); };
        }

        public void SetData(List<BodyStatusSliceDto> slices)
        {
            _slices = slices ?? new();
            Invalidate();
        }

        private void OnPieMouseMove(object? sender, MouseEventArgs e)
        {
            var cx = _pieRect.X + _pieRect.Width / 2f;
            var cy = _pieRect.Y + _pieRect.Height / 2f;
            var dx = e.X - cx;
            var dy = e.Y - cy;
            var dist = MathF.Sqrt(dx * dx + dy * dy);
            var radius = _pieRect.Width / 2f;

            if (radius > 0 && dist <= radius && dist >= radius * 0.42f)
            {
                var angle = MathF.Atan2(dy, dx) * (180f / MathF.PI);
                if (angle < 0) angle += 360f;
                // Chuyển về mốc -90 độ (12 giờ)
                var normalized = (angle + 90f) % 360f;

                foreach (var (start, sweep, slice) in _arcs)
                {
                    if (normalized >= start && normalized <= start + sweep)
                    {
                        if (_hoveredCode != slice.TrangThai)
                        {
                            _hoveredCode = slice.TrangThai;
                            _tip.Show($"{slice.NhanTrangThai}: {slice.SoLuong} hồ sơ ({slice.TyLePhanTram:0.#}%)", this, e.X + 14, e.Y + 14);
                            Invalidate();
                        }
                        return;
                    }
                }
            }

            if (_hoveredCode != null)
            {
                _hoveredCode = null;
                _tip.Hide(this);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            _arcs.Clear();

            var total = _slices.Sum(x => x.SoLuong);
            var diameter = Math.Max(80, Math.Min(Height - 36, Width / 2 - 24));
            _pieRect = new RectangleF(24, (Height - diameter) / 2f, diameter, diameter);

            if (total == 0)
            {
                using var emptyBrush = new SolidBrush(ColorTranslator.FromHtml("#e2e8f0"));
                g.FillEllipse(emptyBrush, _pieRect);
            }
            else
            {
                float current = 0f;
                foreach (var s in _slices.Where(x => x.SoLuong > 0))
                {
                    var sweep = 360f * s.SoLuong / total;
                    var color = ColorTranslator.FromHtml(s.MauHex);
                    using var brush = new SolidBrush(color);
                    g.FillPie(brush, _pieRect.X, _pieRect.Y, _pieRect.Width, _pieRect.Height, current - 90f, sweep);
                    _arcs.Add((current, sweep, s));
                    current += sweep;
                }
            }

            // Lỗ Donut ở tâm
            var hole = diameter * 0.52f;
            var holeRect = new RectangleF(_pieRect.X + (diameter - hole) / 2f, _pieRect.Y + (diameter - hole) / 2f, hole, hole);
            g.FillEllipse(Brushes.White, holeRect);

            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var bigFont = UITheme.FontBold(13f);
            using var smallFont = UITheme.FontRegular(8f);
            using var navyBrush = new SolidBrush(UITheme.Navy);
            using var mutedBrush = new SolidBrush(UITheme.Muted);
            g.DrawString(total.ToString(), bigFont, navyBrush, new RectangleF(holeRect.X, holeRect.Y + 4, holeRect.Width, holeRect.Height * 0.55f), sf);
            g.DrawString("hồ sơ", smallFont, mutedBrush, new RectangleF(holeRect.X, holeRect.Y + holeRect.Height * 0.48f, holeRect.Width, holeRect.Height * 0.4f), sf);

            // Legend bên phải
            float lx = _pieRect.Right + 24;
            float ly = Math.Max(14, (Height - _slices.Count * 26) / 2f);
            using var legFont = UITheme.FontRegular(8.8f);
            using var legBrush = new SolidBrush(ColorTranslator.FromHtml("#1e293b"));
            foreach (var s in _slices)
            {
                using var b = new SolidBrush(ColorTranslator.FromHtml(s.MauHex));
                g.FillRectangle(b, lx, ly + 3, 12, 12);
                g.DrawString($"{s.NhanTrangThai}: {s.SoLuong} ({s.TyLePhanTram:0.#}%)", legFont, legBrush, lx + 18, ly);
                ly += 25;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tip.Dispose();
            base.Dispose(disposing);
        }
    }

    // ─────────────────────── BIỂU ĐỒ 3: THANH NGANG CÔNG SUẤT KHO THEO KHU ───────────────────────
    private sealed class ZoneBarChartControl : Panel
    {
        private List<ZoneOccupancyBarDto> _zones = new();
        private readonly ToolTip _tip = new() { AutoPopDelay = 4000, InitialDelay = 120, ReshowDelay = 80 };
        private readonly List<(Rectangle Bounds, ZoneOccupancyBarDto Zone)> _hitAreas = new();
        private string? _hoveredKhu;

        public ZoneBarChartControl()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            ResizeRedraw = true;
            MouseMove += OnBarMouseMove;
            MouseLeave += (_, _) => { _hoveredKhu = null; _tip.Hide(this); Invalidate(); };
        }

        public void SetData(List<ZoneOccupancyBarDto> zones)
        {
            _zones = zones ?? new();
            Invalidate();
        }

        private void OnBarMouseMove(object? sender, MouseEventArgs e)
        {
            foreach (var (rect, z) in _hitAreas)
            {
                if (rect.Contains(e.Location))
                {
                    if (_hoveredKhu != z.Khu)
                    {
                        _hoveredKhu = z.Khu;
                        _tip.Show(
                            $"Khu {z.Khu}:\n• Đang chứa: {z.DangChua} / {z.TongSucChua} chỗ\n• Còn trống: {z.ConTrong} chỗ\n• Tỷ lệ lấp đầy: {z.TyLeLapDay:0.#}%",
                            this, e.X + 14, e.Y + 14);
                        Invalidate();
                    }
                    return;
                }
            }
            if (_hoveredKhu != null)
            {
                _hoveredKhu = null;
                _tip.Hide(this);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            _hitAreas.Clear();

            if (_zones.Count == 0)
            {
                using var f = UITheme.FontRegular(9f);
                using var b = new SolidBrush(UITheme.Muted);
                g.DrawString("Chưa có dữ liệu khu vực lưu trữ.", f, b, 16, 20);
                return;
            }

            int labelW = 76;
            int rightPad = 120;
            int barX = labelW + 12;
            int barMaxW = Math.Max(80, Width - barX - rightPad);
            int rowH = Math.Min(42, Math.Max(28, (Height - 24) / _zones.Count));

            using var lblFont = UITheme.FontBold(9f);
            using var valFont = UITheme.FontRegular(8.5f);
            using var darkBrush = new SolidBrush(ColorTranslator.FromHtml("#1e293b"));
            using var trackBrush = new SolidBrush(ColorTranslator.FromHtml("#e2e8f0"));

            for (int i = 0; i < _zones.Count; i++)
            {
                var z = _zones[i];
                int y = 14 + i * rowH;
                int barH = Math.Min(22, rowH - 10);
                var rowRect = new Rectangle(8, y, Width - 16, rowH - 4);
                _hitAreas.Add((rowRect, z));

                g.DrawString($"Khu {z.Khu}", lblFont, darkBrush, 12, y + 3);
                g.FillRectangle(trackBrush, barX, y + 2, barMaxW, barH);

                var pct = Math.Clamp((float)z.TyLeLapDay, 0f, 100f);
                var fillW = (int)Math.Round(barMaxW * pct / 100f);
                var colorHex = pct >= 85f ? "#dc2626" : pct >= 60f ? "#f59e0b" : "#0f766e";
                using var fillBrush = new SolidBrush(ColorTranslator.FromHtml(colorHex));
                if (fillW > 0)
                    g.FillRectangle(fillBrush, barX, y + 2, fillW, barH);

                g.DrawString($"{z.DangChua}/{z.TongSucChua} ({z.TyLeLapDay:0.#}%)", valFont, darkBrush, barX + barMaxW + 8, y + 4);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _tip.Dispose();
            base.Dispose(disposing);
        }
    }
}
