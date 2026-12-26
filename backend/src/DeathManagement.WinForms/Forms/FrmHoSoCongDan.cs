using DeathManagement.API.DTOs.Citizen;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Forms;

public partial class FrmHoSoCongDan : Form
{
    private List<CitizenProfileDto> _items = new();
    private List<BodyPickItem> _bodies = new();

    private sealed record BodyPickItem(long MaHoSoThiThe, string Display)
    {
        public override string ToString() => Display;
    }

    public FrmHoSoCongDan()
    {
        InitializeComponent();
        FormUi.Configure(this);

        cboGioiTinh.Items.AddRange(new object[] { "Tất cả", "Nam", "Nữ" });
        cboGioiTinh.SelectedIndex = 0;
        cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Hoạt động", "Đang mất tích", "Đã mất" });
        cboTrangThai.SelectedIndex = 0;

        btnTim.Click += async (_, _) => await LoadCitizensAsync();
        txtSearch.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await LoadCitizensAsync(); } };
        cboGioiTinh.SelectedIndexChanged += async (_, _) => await LoadCitizensAsync();
        cboTrangThai.SelectedIndexChanged += async (_, _) => await LoadCitizensAsync();
        btnDoiChieu.Click += async (_, _) => await MatchWithSelectedBodyAsync();
        btnThem.Click += async (_, _) => await ShowCitizenEditorAsync(null);
        btnSua.Click += async (_, _) => await EditSelectedCitizenAsync();
        btnXoa.Click += async (_, _) => await DeleteSelectedCitizenAsync();
        dgv.SelectionChanged += (_, _) => ShowSelectedDetails();

        var canManageCitizens = string.Equals(
            AccessControl.ScopeOf(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate),
            AuthorizationPolicies.ScopeAll,
            StringComparison.OrdinalIgnoreCase);
        btnThem.Visible = canManageCitizens && string.Equals(
            AccessControl.ScopeOf(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionCreate),
            AuthorizationPolicies.ScopeAll,
            StringComparison.OrdinalIgnoreCase);
        btnSua.Visible = canManageCitizens;
        btnXoa.Visible = canManageCitizens;

        Load += async (_, _) =>
        {
            await LoadBodiesAsync();
            await LoadCitizensAsync();
        };
    }

    private async Task LoadBodiesAsync()
    {
        try
        {
            using var db = Program.NewDb();
            var list = await db.Bodies.AsNoTracking()
                .OrderByDescending(x => x.MaHoSoThiThe)
                .Take(30)
                .Select(x => new { x.MaHoSoThiThe, x.GioiTinh, x.TuoiUocLuong, x.DiaDiem })
                .ToListAsync();

            _bodies = list.Select(b => new BodyPickItem(
                b.MaHoSoThiThe,
                $"TT#{b.MaHoSoThiThe} · {b.GioiTinh ?? "?"} · ~{b.TuoiUocLuong?.ToString() ?? "?"}t · {b.DiaDiem}"
            )).ToList();

            cboThiThe.Items.Clear();
            foreach (var b in _bodies) cboThiThe.Items.Add(b);
            if (cboThiThe.Items.Count > 0) cboThiThe.SelectedIndex = 0;
        }
        catch { }
    }

    private async Task LoadCitizensAsync()
    {
        try
        {
            using var db = Program.NewDb();
            var gtFilter = cboGioiTinh.Text == "Nữ" ? "Nu" : cboGioiTinh.Text;
            var ttFilter = cboTrangThai.Text switch
            {
                "Hoạt động" => "HoatDong",
                "Đang mất tích" => "MatTich",
                "Đã mất" => "DaMat",
                _ => "Tất cả"
            };
            _items = await new CitizenService(db).GetAllAsync(txtSearch.Text, gtFilter, ttFilter);
            lblMatchInfo.Text = $"Danh sách kho công dân: {_items.Count} hồ sơ";
            dgv.DataSource = _items.Select(x => new
            {
                x.MaCongDan,
                x.CCCD,
                HọTên = x.HoTen,
                NgàySinh = x.NgaySinh?.ToString("dd/MM/yyyy") ?? "",
                GiớiTính = x.GioiTinh == "Nu" ? "Nữ" : (x.GioiTinh ?? ""),
                Cao = x.ChieuCao?.ToString("0") ?? "",
                NhómMáu = x.NhomMau ?? "",
                TrạngThái = x.TrangThai switch
                {
                    "HoatDong" => "Hoạt động",
                    "MatTich" => "Đang mất tích",
                    "DaMat" => "Đã mất",
                    _ => x.TrangThai
                }
            }).ToList();
            ShowSelectedDetails();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Lỗi tải kho công dân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task MatchWithSelectedBodyAsync()
    {
        if (cboThiThe.SelectedItem is not BodyPickItem body) return;
        try
        {
            using var db = Program.NewDb();
            var matches = await new CitizenService(db).MatchBodyWithCitizensAsync(body.MaHoSoThiThe);
            lblMatchInfo.Text = $"Gợi ý đối chiếu {body.Display} · Cần xác minh ({matches.Count} kết quả)";
            dgv.DataSource = matches.Select(m => new
            {
                m.MaCongDan,
                m.CCCD,
                HọTên = m.HoTen,
                GiớiTính = m.GioiTinh ?? "",
                Tuổi = m.Tuoi?.ToString() ?? "",
                Điểm = $"{m.DiemPhuHop:0.0}%",
                MứcĐộ = m.MucDoPhuHop,
                LýDoKhớp = m.LyDoKhop
            }).ToList();

            // Giữ _items đồng bộ để ShowSelectedDetails vẫn tra được ảnh theo MaCongDan
            _items = await new CitizenService(db).GetAllAsync();
            ShowSelectedDetails();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Lỗi đối chiếu kho công dân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowSelectedDetails()
    {
        var old = picAnh.Image;
        picAnh.Image = null;
        old?.Dispose();

        if (dgv.CurrentRow is null)
        {
            lblChiTiet.Text = "Chọn một công dân ở bảng bên trái để xem thông tin chi tiết và ảnh CCCD.";
            return;
        }

        if (!long.TryParse(dgv.CurrentRow.Cells["MaCongDan"]?.Value?.ToString(), out var id)) return;
        var c = _items.FirstOrDefault(x => x.MaCongDan == id);
        if (c is null) return;

        lblChiTiet.Text =
            $"CCCD: {c.CCCD}\n" +
            $"Họ và tên: {c.HoTen}\n" +
            $"Ngày sinh: {c.NgaySinh?.ToString("dd/MM/yyyy") ?? "—"}   |   Giới tính: {c.GioiTinh ?? "—"}\n" +
            $"Chiều cao: {(c.ChieuCao.HasValue ? $"{c.ChieuCao:0} cm" : "—")}   |   Nhóm máu: {c.NhomMau ?? "—"}\n" +
            $"Quê quán: {c.QueQuan ?? "—"}\n" +
            $"Thường trú: {c.NoiThuongTru ?? "—"}\n" +
            $"SĐT: {c.SoDienThoai ?? "—"}\n" +
            $"Liên hệ khẩn cấp: {c.NguoiLienHeKhanCap ?? "—"} ({c.SDTLienHeKhanCap ?? "—"})\n" +
            $"Trạng thái: {c.TrangThai}\n\n" +
            $"Dấu hiệu nhận dạng:\n{c.DacDiemNhanDang ?? "Không có ghi chú"}";

        if (!string.IsNullOrWhiteSpace(c.AnhChanDung))
        {
            var root = Program.Config["Storage:RootPath"] ?? @"D:\DeathManagementStorage";
            var rel = c.AnhChanDung.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.IsPathRooted(c.AnhChanDung) && File.Exists(c.AnhChanDung)
                ? c.AnhChanDung
                : Path.Combine(root, rel);

            if (File.Exists(fullPath))
            {
                using var fs = File.OpenRead(fullPath);
                using var ms = new MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;
                picAnh.Image = System.Drawing.Image.FromStream(ms);
            }
        }
    }

    private CitizenProfileDto? GetSelectedCitizen()
    {
        if (dgv.CurrentRow is null) return null;
        if (!long.TryParse(dgv.CurrentRow.Cells["MaCongDan"]?.Value?.ToString(), out var id)) return null;
        return _items.FirstOrDefault(x => x.MaCongDan == id);
    }

    private async Task EditSelectedCitizenAsync()
    {
        var selected = GetSelectedCitizen();
        if (selected is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một hồ sơ công dân để chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        await ShowCitizenEditorAsync(selected);
    }

    private async Task DeleteSelectedCitizenAsync()
    {
        var selected = GetSelectedCitizen();
        if (selected is null)
        {
            MessageBox.Show(this, "Vui lòng chọn một hồ sơ công dân để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show(this,
                $"Xác nhận xóa hồ sơ công dân {selected.HoTen} (CCCD: {selected.CCCD})?",
                "Xác nhận xóa CCCD", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        try
        {
            using var db = Program.NewDb();
            await new CitizenService(db).DeleteAsync(selected.MaCongDan);
            await LoadCitizensAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Không thể xóa hồ sơ công dân: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ShowCitizenEditorAsync(CitizenProfileDto? existing)
    {
        using var dlg = new Form
        {
            Text = existing is null ? "Thêm mới hồ sơ công dân (CCCD)" : $"Cập nhật hồ sơ công dân #{existing.MaCongDan}",
            ClientSize = new Size(560, 610),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9F)
        };

        var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(16) };
        var bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Color.FromArgb(248, 250, 252)
        };
        dlg.Controls.Add(panel);
        dlg.Controls.Add(bottom);

        int y = 12;
        TextBox AddRow(string label, string? val = null, bool readOnly = false)
        {
            panel.Controls.Add(new Label { Text = label, Location = new Point(16, y + 3), Size = new Size(155, 22) });
            var tb = new TextBox { Text = val ?? "", Location = new Point(176, y), Width = 345, ReadOnly = readOnly };
            panel.Controls.Add(tb);
            y += 32;
            return tb;
        }

        var txtCccd = AddRow("Số CCCD (12 số) *:", existing?.CCCD);
        var txtHoTen = AddRow("Họ và tên *:", existing?.HoTen);

        panel.Controls.Add(new Label { Text = "Ngày sinh:", Location = new Point(16, y + 3), Size = new Size(155, 22) });
        var dtpNgaySinh = new DateTimePicker
        {
            Location = new Point(176, y),
            Width = 170,
            Format = DateTimePickerFormat.Short,
            ShowCheckBox = true,
            Checked = existing?.NgaySinh.HasValue == true,
            Value = existing?.NgaySinh ?? DateTime.Today.AddYears(-25)
        };
        panel.Controls.Add(dtpNgaySinh);

        panel.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(358, y + 3), Size = new Size(62, 22) });
        var cboGt = new ComboBox { Location = new Point(422, y), Width = 99, DropDownStyle = ComboBoxStyle.DropDownList };
        cboGt.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
        cboGt.SelectedIndex = existing?.GioiTinh == "Nu" ? 1 : existing?.GioiTinh == "Khac" ? 2 : 0;
        panel.Controls.Add(cboGt);
        y += 34;

        var txtQueQuan = AddRow("Quê quán:", existing?.QueQuan);
        var txtThuongTru = AddRow("Nơi thường trú:", existing?.NoiThuongTru);
        var txtChieuCao = AddRow("Chiều cao (cm):", existing?.ChieuCao?.ToString("0.##"));
        var txtNhomMau = AddRow("Nhóm máu:", existing?.NhomMau);
        var txtDacDiem = AddRow("Đặc điểm nhận dạng:", existing?.DacDiemNhanDang);
        var txtSdt = AddRow("Số điện thoại:", existing?.SoDienThoai);
        var txtNguoiLh = AddRow("Liên hệ khẩn cấp:", existing?.NguoiLienHeKhanCap);
        var txtSdtLh = AddRow("SĐT liên hệ khẩn cấp:", existing?.SDTLienHeKhanCap);

        panel.Controls.Add(new Label { Text = "Ảnh chân dung:", Location = new Point(16, y + 3), Size = new Size(155, 22) });
        var txtAnh = new TextBox { Text = existing?.AnhChanDung ?? "", Location = new Point(176, y), Width = 250 };
        var btnChonAnh = new Button { Text = "Chọn ảnh...", Location = new Point(432, y - 1), Size = new Size(89, 26) };
        btnChonAnh.Click += (_, _) =>
        {
            using var ofd = new OpenFileDialog { Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png" };
            if (ofd.ShowDialog(dlg) == DialogResult.OK)
                txtAnh.Text = ofd.FileName;
        };
        panel.Controls.Add(txtAnh);
        panel.Controls.Add(btnChonAnh);
        y += 34;

        ComboBox? cboSt = null;
        if (existing is not null)
        {
            panel.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(16, y + 3), Size = new Size(155, 22) });
            cboSt = new ComboBox { Location = new Point(176, y), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboSt.Items.AddRange(new object[] { "Hoạt động", "Đang mất tích", "Đã mất" });
            cboSt.SelectedIndex = existing.TrangThai switch { "MatTich" => 1, "DaMat" => 2, _ => 0 };
            panel.Controls.Add(cboSt);
        }

        var btnLuu = new Button
        {
            Text = "Lưu",
            Size = new Size(96, 30),
            BackColor = Color.FromArgb(21, 101, 192),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnLuu.FlatAppearance.BorderSize = 0;
        var btnHuy = new Button { Text = "Hủy", Size = new Size(84, 30) };
        btnHuy.Click += (_, _) => dlg.DialogResult = DialogResult.Cancel;

        bottom.Controls.Add(btnLuu);
        bottom.Controls.Add(btnHuy);

        btnLuu.Click += async (_, _) =>
        {
            var cccd = txtCccd.Text.Trim();
            var hoTen = txtHoTen.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(cccd, @"^\d{12}$"))
            {
                MessageBox.Show(dlg, "Số CCCD phải gồm đúng 12 chữ số.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show(dlg, "Vui lòng nhập họ và tên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal? chieuCao = null;
            if (!string.IsNullOrWhiteSpace(txtChieuCao.Text))
            {
                if (!decimal.TryParse(txtChieuCao.Text.Trim(), out var parsedHeight) || parsedHeight <= 0)
                {
                    MessageBox.Show(dlg, "Chiều cao không hợp lệ.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                chieuCao = parsedHeight;
            }

            var gioiTinh = cboGt.SelectedIndex == 1 ? "Nu" : cboGt.SelectedIndex == 2 ? "Khac" : "Nam";
            var ngaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : (DateTime?)null;

            try
            {
                btnLuu.Enabled = false;
                using var db = Program.NewDb();
                var svc = new CitizenService(db);
                if (existing is null)
                {
                    await svc.CreateAsync(new CreateCitizenRequest(
                        cccd, hoTen, ngaySinh, gioiTinh, txtQueQuan.Text, txtThuongTru.Text,
                        chieuCao, txtNhomMau.Text, txtDacDiem.Text, txtSdt.Text,
                        txtNguoiLh.Text, txtSdtLh.Text, txtAnh.Text));
                }
                else
                {
                    var statusCode = cboSt?.SelectedIndex switch { 1 => "MatTich", 2 => "DaMat", _ => "HoatDong" };
                    await svc.UpdateAsync(existing.MaCongDan, new UpdateCitizenRequest(
                        cccd, hoTen, ngaySinh, gioiTinh, txtQueQuan.Text, txtThuongTru.Text,
                        chieuCao, txtNhomMau.Text, txtDacDiem.Text, txtSdt.Text,
                        txtNguoiLh.Text, txtSdtLh.Text, txtAnh.Text, statusCode));
                }
                dlg.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(dlg, ex.Message, "Lỗi lưu hồ sơ công dân", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLuu.Enabled = true;
            }
        };

        if (dlg.ShowDialog(this) == DialogResult.OK)
            await LoadCitizensAsync();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        picAnh.Image?.Dispose();
        picAnh.Image = null;
        base.OnFormClosed(e);
    }
}

