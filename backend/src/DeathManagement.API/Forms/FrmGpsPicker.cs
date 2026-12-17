using System.Diagnostics;
using System.Globalization;
using DeathManagement.API.Helpers;

namespace DeathManagement.API.Forms;

/// <summary>
/// Hộp thoại Định vị GPS &amp; Bản đồ GIS chính xác cho WinForms:
/// - Bắt GPS thiết bị (Windows Location API / IP fallback)
/// - Tìm tọa độ từ địa chỉ (Forward Geocoding) &amp; Reverse Geocoding ra Tỉnh/Huyện/Xã
/// - Kiểm tra hợp lệ WGS84 &amp; lãnh thổ Việt Nam, mở bản đồ xác nhận trực quan.
/// </summary>
public sealed class FrmGpsPicker : Form
{
    private readonly TextBox txtQuery = new() { Width = 360, PlaceholderText = "Nhập địa chỉ cần tìm tọa độ (VD: Bến Thành, Quận 1, TP.HCM)..." };
    private readonly Button btnFindAddress = new() { Text = "🔍 Tìm từ địa chỉ", AutoSize = true, Padding = new Padding(10, 5, 10, 5), BackColor = UITheme.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Button btnGetGps = new() { Text = "📡 Bắt GPS thiết bị", AutoSize = true, Padding = new Padding(10, 5, 10, 5), BackColor = ColorTranslator.FromHtml("#0f766e"), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Button btnOpenMap = new() { Text = "🗺️ Xem trên Bản đồ", AutoSize = true, Padding = new Padding(10, 5, 10, 5), BackColor = UITheme.Soft, ForeColor = UITheme.Navy, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };

    private readonly TextBox txtLat = new() { Width = 140, PlaceholderText = "Vĩ độ (VD: 10.776889)" };
    private readonly TextBox txtLon = new() { Width = 140, PlaceholderText = "Kinh độ (VD: 106.700806)" };
    private readonly TextBox txtTinh = new() { Width = 175 };
    private readonly TextBox txtHuyen = new() { Width = 175 };
    private readonly TextBox txtXa = new() { Width = 175 };
    private readonly TextBox txtCuThe = new() { Width = 380 };
    private readonly Label lblStatus = new() { AutoSize = false, Height = 44, Dock = DockStyle.Top, ForeColor = UITheme.Navy, Padding = new Padding(4, 6, 4, 4) };

    private readonly Button btnConfirm = new() { Text = "✅ Xác nhận vị trí", AutoSize = true, Padding = new Padding(14, 6, 14, 6), BackColor = UITheme.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
    private readonly Button btnCancel = new() { Text = "Hủy", AutoSize = true, Padding = new Padding(12, 6, 12, 6), BackColor = UITheme.Soft, ForeColor = UITheme.DarkText, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };

    private string _source = "Manual";
    private double? _accuracy;

    public GpsLocationResult? SelectedLocation { get; private set; }

    public FrmGpsPicker(string? initialAddress = null, double? initialLat = null, double? initialLon = null)
    {
        Text = "Định vị GPS & Chuẩn hóa Địa chỉ GIS";
        ClientSize = new Size(640, 420);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        if (!string.IsNullOrWhiteSpace(initialAddress))
            txtQuery.Text = initialAddress.Trim();
        if (initialLat.HasValue && initialLon.HasValue && GpsLocationHelper.IsValidCoordinate(initialLat.Value, initialLon.Value))
        {
            txtLat.Text = initialLat.Value.ToString("F6", CultureInfo.InvariantCulture);
            txtLon.Text = initialLon.Value.ToString("F6", CultureInfo.InvariantCulture);
        }

        BuildUi();
        BindEvents();
    }

    private void BuildUi()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = UITheme.Navy, Padding = new Padding(16, 8, 16, 8) };
        header.Controls.Add(new Label { Text = "ĐỊNH VỊ TỌA ĐỘ GPS & CHUẨN HÓA ĐỊA CHỈ", Font = UITheme.FontBold(11), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 10) });
        header.Controls.Add(new Label { Text = "Bắt GPS từ thiết bị Windows hoặc tìm tọa độ chính xác theo địa điểm xảy ra.", Font = UITheme.FontRegular(8.5f), ForeColor = UITheme.Gold, AutoSize = true, Location = new Point(16, 34) });

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Color.White };

        var rowSearch = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, WrapContents = false };
        btnFindAddress.FlatAppearance.BorderSize = 0;
        rowSearch.Controls.AddRange([txtQuery, btnFindAddress]);

        var rowActions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, WrapContents = false, Padding = new Padding(0, 4, 0, 4) };
        btnGetGps.FlatAppearance.BorderSize = 0;
        btnOpenMap.FlatAppearance.BorderSize = 0;
        rowActions.Controls.AddRange([btnGetGps, btnOpenMap]);

        var grid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 195, ColumnCount = 4, RowCount = 4, Padding = new Padding(0, 8, 0, 4) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        grid.Controls.Add(new Label { Text = "Vĩ độ (Lat):", AutoSize = true, Margin = new Padding(0, 6, 0, 0), Font = UITheme.FontBold(9) }, 0, 0);
        grid.Controls.Add(txtLat, 1, 0);
        grid.Controls.Add(new Label { Text = "Kinh độ (Lon):", AutoSize = true, Margin = new Padding(8, 6, 0, 0), Font = UITheme.FontBold(9) }, 2, 0);
        grid.Controls.Add(txtLon, 3, 0);

        grid.Controls.Add(new Label { Text = "Tỉnh / Thành phố:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) }, 0, 1);
        grid.Controls.Add(txtTinh, 1, 1);
        grid.Controls.Add(new Label { Text = "Quận / Huyện:", AutoSize = true, Margin = new Padding(8, 6, 0, 0) }, 2, 1);
        grid.Controls.Add(txtHuyen, 3, 1);

        grid.Controls.Add(new Label { Text = "Xã / Phường:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) }, 0, 2);
        grid.Controls.Add(txtXa, 1, 2);

        grid.Controls.Add(new Label { Text = "Địa chỉ cụ thể:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) }, 0, 3);
        grid.SetColumnSpan(txtCuThe, 3);
        grid.Controls.Add(txtCuThe, 1, 3);

        content.Controls.Add(lblStatus);
        content.Controls.Add(grid);
        content.Controls.Add(rowActions);
        content.Controls.Add(rowSearch);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(16, 8, 16, 8), BackColor = UITheme.Bg };
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.BorderSize = 0;
        footer.Controls.AddRange([btnConfirm, btnCancel]);

        Controls.Add(content);
        Controls.Add(footer);
        Controls.Add(header);
    }

    private void BindEvents()
    {
        btnGetGps.Click += async (_, _) => await DetectGpsAsync();
        btnFindAddress.Click += async (_, _) => await GeocodeAddressAsync();
        btnOpenMap.Click += (_, _) => OpenExternalMap();
        btnCancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnConfirm.Click += (_, _) => ConfirmSelection();
    }

    private async Task DetectGpsAsync()
    {
        btnGetGps.Enabled = btnFindAddress.Enabled = false;
        lblStatus.ForeColor = UITheme.Navy;
        lblStatus.Text = "⏳ Đang bắt tín hiệu GPS thiết bị và đối chiếu địa giới hành chính…";
        try
        {
            var res = await GpsLocationHelper.GetCurrentLocationAsync();
            ApplyResult(res);
            var accInfo = res.AccuracyMeters.HasValue ? $" (sai số ~{res.AccuracyMeters:0}m)" : "";
            var vnWarn = res.IsInVietnam ? "" : " ⚠ Ngoài phạm vi lãnh thổ Việt Nam!";
            lblStatus.ForeColor = res.IsInVietnam ? UITheme.Green : ColorTranslator.FromHtml("#b45309");
            lblStatus.Text = $"✅ Đã bắt tọa độ [{res.Source}]{accInfo}: {res.FormatCoordinates()}{vnWarn}";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = UITheme.Red;
            lblStatus.Text = "❌ " + ex.Message;
        }
        finally
        {
            btnGetGps.Enabled = btnFindAddress.Enabled = true;
        }
    }

    private async Task GeocodeAddressAsync()
    {
        if (string.IsNullOrWhiteSpace(txtQuery.Text))
        {
            lblStatus.ForeColor = UITheme.Red;
            lblStatus.Text = "Vui lòng nhập địa chỉ trước khi tìm tọa độ.";
            return;
        }
        btnGetGps.Enabled = btnFindAddress.Enabled = false;
        lblStatus.ForeColor = UITheme.Navy;
        lblStatus.Text = "⏳ Đang tìm tọa độ từ địa chỉ…";
        try
        {
            var res = await GpsLocationHelper.GeocodeAddressAsync(txtQuery.Text);
            if (res == null)
            {
                lblStatus.ForeColor = ColorTranslator.FromHtml("#b45309");
                lblStatus.Text = "Không tìm thấy tọa độ cho địa chỉ này. Hãy thử nhập rõ Quận/Huyện, Tỉnh/Thành.";
                return;
            }
            ApplyResult(res);
            lblStatus.ForeColor = UITheme.Green;
            lblStatus.Text = $"✅ Đã tìm thấy tọa độ: {res.FormatCoordinates()}";
        }
        catch (Exception ex)
        {
            lblStatus.ForeColor = UITheme.Red;
            lblStatus.Text = "❌ Lỗi tra cứu địa chỉ: " + ex.Message;
        }
        finally
        {
            btnGetGps.Enabled = btnFindAddress.Enabled = true;
        }
    }

    private void ApplyResult(GpsLocationResult res)
    {
        _source = res.Source;
        _accuracy = res.AccuracyMeters;
        txtLat.Text = res.Latitude.ToString("F6", CultureInfo.InvariantCulture);
        txtLon.Text = res.Longitude.ToString("F6", CultureInfo.InvariantCulture);
        if (!string.IsNullOrWhiteSpace(res.TinhThanh)) txtTinh.Text = res.TinhThanh;
        if (!string.IsNullOrWhiteSpace(res.QuanHuyen)) txtHuyen.Text = res.QuanHuyen;
        if (!string.IsNullOrWhiteSpace(res.XaPhuong)) txtXa.Text = res.XaPhuong;
        if (!string.IsNullOrWhiteSpace(res.DiaChiCuThe)) txtCuThe.Text = res.DiaChiCuThe;
    }

    private void OpenExternalMap()
    {
        if (!TryReadCoords(out var lat, out var lon))
        {
            MessageBox.Show(this, "Vui lòng nhập hoặc bắt tọa độ hợp lệ trước khi mở bản đồ.", "Chưa có tọa độ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var url = $"https://www.openstreetmap.org/?mlat={lat.ToString(CultureInfo.InvariantCulture)}&mlon={lon.ToString(CultureInfo.InvariantCulture)}#map=17/{lat.ToString(CultureInfo.InvariantCulture)}/{lon.ToString(CultureInfo.InvariantCulture)}";
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }

    private void ConfirmSelection()
    {
        if (!TryReadCoords(out var lat, out var lon))
        {
            MessageBox.Show(this, "Tọa độ GPS không hợp lệ (Vĩ độ: -90..90, Kinh độ: -180..180, khác 0,0).", "Tọa độ không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!GpsLocationHelper.IsInVietnamBounds(lat, lon))
        {
            var confirm = MessageBox.Show(this,
                $"Tọa độ ({lat:F6}, {lon:F6}) nằm ngoài phạm vi lãnh thổ Việt Nam. Bạn vẫn muốn sử dụng tọa độ này?",
                "Xác nhận tọa độ ngoài Việt Nam", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
        }

        SelectedLocation = new GpsLocationResult
        {
            Latitude = lat,
            Longitude = lon,
            AccuracyMeters = _accuracy,
            Source = _source,
            TinhThanh = txtTinh.Text.Trim(),
            QuanHuyen = txtHuyen.Text.Trim(),
            XaPhuong = txtXa.Text.Trim(),
            DiaChiCuThe = txtCuThe.Text.Trim()
        };
        DialogResult = DialogResult.OK;
        Close();
    }

    private bool TryReadCoords(out double lat, out double lon)
    {
        lat = lon = 0;
        return double.TryParse(txtLat.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out lat)
            && double.TryParse(txtLon.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out lon)
            && GpsLocationHelper.IsValidCoordinate(lat, lon);
    }
}
