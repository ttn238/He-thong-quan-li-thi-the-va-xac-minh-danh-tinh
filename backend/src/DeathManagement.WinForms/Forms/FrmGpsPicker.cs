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
public partial class FrmGpsPicker : Form
{
    private string _source = "Manual";
    private double? _accuracy;

    public GpsLocationResult? SelectedLocation { get; private set; }

    public FrmGpsPicker(string? initialAddress = null, double? initialLat = null, double? initialLon = null)
    {
        InitializeComponent();
        FormUi.Configure(this);

        if (!string.IsNullOrWhiteSpace(initialAddress))
            txtQuery.Text = initialAddress.Trim();
        if (initialLat.HasValue && initialLon.HasValue && GpsLocationHelper.IsValidCoordinate(initialLat.Value, initialLon.Value))
        {
            txtLat.Text = initialLat.Value.ToString("F6", CultureInfo.InvariantCulture);
            txtLon.Text = initialLon.Value.ToString("F6", CultureInfo.InvariantCulture);
        }

        BindEvents();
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
