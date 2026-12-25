using DeathManagement.API.DTOs.Body;
using DeathManagement.API.Helpers;
using DeathManagement.API.Repositories;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Forms;

/// <summary>
/// Form WinForms lập hồ sơ thi thể mới (Task 6.1 — EPIC 6).
/// Cán bộ nhập đầy đủ thông tin rồi bấm [Lập hồ sơ] để gọi sp_LapHoSoThiThe.
/// </summary>
public partial class FrmLapHoSoThiThe : Form
{
    // ───── Kết quả trả về ─────
    /// <summary>Mã hồ sơ vừa tạo thành công (null nếu hủy).</summary>
    public long? MaHoSoVuaTao { get; private set; }

    // ───── Controls ─────
    private readonly ErrorProvider _err = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

    // ───────────── Constructor ─────────────
    private int? _prefillMaTinBao;

    public FrmLapHoSoThiThe()
    {
        InitializeComponent();
        FormUi.Configure(this);
        btnLap.AccessibleDescription = "Cần quyền lập hồ sơ thi thể. Nếu đã gửi, hãy chờ lưu xong.";
        KhoiTaoForm();
        GanSuKien();
    }

    /// <summary>
    /// Điền sẵn dữ liệu từ Tin báo (Task 10.7: thời gian, địa điểm, đặc điểm và liên kết mã tin báo để kế thừa ảnh).
    /// </summary>
    public void PrefillFromIncident(int maTinBao, DateTime thoiGianXayRa, string diaDiem, string? dacDiemGoiY = null)
    {
        _prefillMaTinBao = maTinBao;
        dtpThoiGian.Value = thoiGianXayRa > DateTime.Now ? DateTime.Now : thoiGianXayRa;
        txtDiaDiem.Text = diaDiem;
        if (!string.IsNullOrWhiteSpace(dacDiemGoiY))
            txtDacDiem.Text = dacDiemGoiY;
    }

    // ───────────── Khởi tạo giao diện ─────────────
    private void KhoiTaoForm()
    {
        cboGioiTinh.Items.AddRange(new object[] { "KhongXacDinh", "Nam", "Nu", "Khac" });
        cboGioiTinh.SelectedIndex = 0;

        tbl.SetColumnSpan(lblTitle, 2);
        tbl.Controls.Add(lblTitle);

        ThemDong(tbl, "Thời gian phát hiện (*)", dtpThoiGian);

        btnGps.Click += (_, _) =>
        {
            double? lat = null, lon = null;
            if (GpsLocationHelper.TryExtractGpsTag(txtDiaDiem.Text, out var exLat, out var exLon))
            {
                lat = exLat;
                lon = exLon;
            }
            using var picker = new FrmGpsPicker(txtDiaDiem.Text, lat, lon);
            if (picker.ShowDialog(this) == DialogResult.OK && picker.SelectedLocation is { } loc)
            {
                var baseAddr = string.Join(", ",
                    new[] { loc.DiaChiCuThe, loc.XaPhuong, loc.QuanHuyen, loc.TinhThanh }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));
                if (string.IsNullOrWhiteSpace(baseAddr)) baseAddr = txtDiaDiem.Text;
                txtDiaDiem.Text = GpsLocationHelper.AppendOrReplaceGpsTag(baseAddr, loc.Latitude, loc.Longitude, 255);
            }
        };
        ThemDong(tbl, "Địa điểm phát hiện (*)", pnlDiaDiem);
        ThemDong(tbl, "Giới tính ước tính", cboGioiTinh);
        ThemDong(tbl, "Tuổi ước lượng (0–130)", pnlTuoi);
        ThemDong(tbl, "Chiều cao", pnlChieuCao);
        ThemDong(tbl, "Đặc điểm cơ thể", txtDacDiem);
        cboTinBao.Dock = DockStyle.Fill;
        ThemDong(tbl, "Liên kết Tin báo", cboTinBao);
    }

    // ───────────── Gắn sự kiện ─────────────
    private void GanSuKien()
    {
        chkTuoiKhongXacDinh.CheckedChanged += (_, _) => nudTuoi.Enabled = !chkTuoiKhongXacDinh.Checked;
        chkChieuCaoKhongXacDinh.CheckedChanged += (_, _) => nudChieuCao.Enabled = !chkChieuCaoKhongXacDinh.Checked;
        btnHuy.Click += (_, _) => Close();
        FormUi.ConfirmDiscard(this, "Hủy lập hồ sơ và bỏ thông tin chưa lưu?");
        btnLap.Click += async (_, _) => await XuLyLapHoSoAsync();

        Load += (_, _) =>
        {
            if (!AccessControl.Can("BODY", "CREATE"))
            {
                btnLap.Enabled = false;
                lblTrangThai.Text = "⛔ Bạn không có quyền lập hồ sơ thi thể.";
                lblTrangThai.ForeColor = UITheme.Red;
            }
        };
        Load += async (_, _) => await TaiDanhSachTinBaoAsync();
    }

    private async Task TaiDanhSachTinBaoAsync()
    {
        try
        {
            using var db = Program.NewDb();
            var connection = db.Database.GetDbConnection();
            await connection.OpenAsync();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT MaTinBao, MaTin, TieuDe FROM dbo.TinBao ORDER BY NgayTiepNhan DESC";
            using var reader = await command.ExecuteReaderAsync();

            var options = new List<TinBaoOption> { new(null, "Không liên kết tin báo") };
            while (await reader.ReadAsync())
                options.Add(new TinBaoOption(reader.GetInt32(0), $"{reader.GetString(1)} — {reader.GetString(2)}"));

            cboTinBao.DisplayMember = nameof(TinBaoOption.TenHienThi);
            cboTinBao.ValueMember = nameof(TinBaoOption.MaTinBao);
            cboTinBao.DataSource = options;
            if (options.Count == 1) cboTinBao.Enabled = false;
            if (_prefillMaTinBao.HasValue)
            {
                var matched = options.FirstOrDefault(o => o.MaTinBao == _prefillMaTinBao.Value);
                if (matched != null) cboTinBao.SelectedItem = matched;
            }
        }
        catch (Exception ex)
        {
            cboTinBao.Enabled = false;
            lblTrangThai.Text = "Không tải được danh sách tin báo: " + ex.Message;
            lblTrangThai.ForeColor = UITheme.Red;
        }
    }

    // ───────────── Lập hồ sơ ─────────────
    private async Task XuLyLapHoSoAsync()
    {
        _err.Clear();
        lblTrangThai.Text = "";
        btnLap.Enabled = false;

        try
        {
            // Validate giao diện
            var diaDiem = txtDiaDiem.Text.Trim();
            if (string.IsNullOrEmpty(diaDiem))
            {
                _err.SetError(pnlDiaDiem, "Vui lòng nhập địa điểm phát hiện.");
                lblTrangThai.Text = "⚠ Vui lòng kiểm tra lại thông tin.";
                lblTrangThai.ForeColor = UITheme.Red;
                return;
            }

            if (dtpThoiGian.Value > DateTime.Now)
            {
                _err.SetError(dtpThoiGian, "Thời gian không được ở tương lai.");
                lblTrangThai.Text = "⚠ Thời gian phát hiện không hợp lệ.";
                lblTrangThai.ForeColor = UITheme.Red;
                return;
            }

            var request = new CreateBodyRequest
            {
                ThoiGianPhatHien = dtpThoiGian.Value,
                DiaDiem          = diaDiem,
                GioiTinh         = cboGioiTinh.SelectedItem?.ToString() ?? "KhongXacDinh",
                TuoiUocLuong     = chkTuoiKhongXacDinh.Checked ? null : (short)nudTuoi.Value,
                ChieuCao         = chkChieuCaoKhongXacDinh.Checked ? null : nudChieuCao.Value,
                DacDiemCoThe     = string.IsNullOrWhiteSpace(txtDacDiem.Text) ? null : txtDacDiem.Text.Trim(),
                MaTinBao         = (cboTinBao.SelectedItem as TinBaoOption)?.MaTinBao
            };

            lblTrangThai.Text = "⏳ Đang lập hồ sơ…";
            lblTrangThai.ForeColor = UITheme.Blue;

            using var db = Program.NewDb();
            var service = new BodyService(new BodyRepository(db));
            var maHoSo = await service.TaoHoSoAsync(request);

            MaHoSoVuaTao = maHoSo;
            lblTrangThai.Text = $"✅ Đã lập hồ sơ thi thể #{maHoSo} thành công!";
            lblTrangThai.ForeColor = UITheme.Green;

            MessageBox.Show(
                $"Hồ sơ thi thể đã được lập thành công.\n\nMã hồ sơ: #{maHoSo}",
                "Lập hồ sơ thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (UnauthenticatedException ex)
        {
            lblTrangThai.Text = "⛔ " + ex.Message;
            lblTrangThai.ForeColor = UITheme.Red;
        }
        catch (ForbiddenException ex)
        {
            lblTrangThai.Text = "⛔ " + ex.Message;
            lblTrangThai.ForeColor = UITheme.Red;
        }
        catch (ArgumentException ex)
        {
            lblTrangThai.Text = "⚠ " + ex.Message;
            lblTrangThai.ForeColor = UITheme.Red;
        }
        catch (Exception ex)
        {
            lblTrangThai.Text = "❌ Lỗi: " + ex.Message;
            lblTrangThai.ForeColor = UITheme.Red;
        }
        finally
        {
            btnLap.Enabled = AccessControl.Can("BODY", "CREATE");
        }
    }

    // ───────────── Tiện ích ─────────────
    private static void ThemDong(TableLayoutPanel tbl, string nhan, Control control)
    {
        var lbl = new Label
        {
            Text = nhan,
            Font = UITheme.FontBold(9),
            ForeColor = UITheme.DarkText,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 8, 0)
        };
        tbl.Controls.Add(lbl);
        tbl.Controls.Add(control);
    }

    private static Button TaoNut(string text, int width, Color back, Color fore) => new()
    {
        Text = text,
        Width = width,
        Height = 34,
        BackColor = back,
        ForeColor = fore,
        FlatStyle = FlatStyle.Flat,
        Font = UITheme.FontBold(9),
        Cursor = Cursors.Hand,
        Margin = new Padding(4, 4, 4, 4)
    };

    private sealed record TinBaoOption(int? MaTinBao, string TenHienThi);
}
