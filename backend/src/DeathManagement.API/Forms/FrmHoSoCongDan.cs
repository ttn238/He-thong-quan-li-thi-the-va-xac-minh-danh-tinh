using DeathManagement.API.DTOs.Citizen;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Forms;

public class FrmHoSoCongDan : Form
{
    private readonly TextBox txtSearch = new() { PlaceholderText = "Tìm CCCD, họ tên, quê quán, đặc điểm...", Width = 260 };
    private readonly ComboBox cboGioiTinh = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 95 };
    private readonly ComboBox cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly ComboBox cboThiThe = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
    private readonly Button btnTim = new() { Text = "🔍 Tìm kiếm", Width = 100, Height = 30 };
    private readonly Button btnDoiChieu = new() { Text = "⚖️ Đối chiếu thi thể", Width = 145, Height = 30 };
    private readonly DataGridView dgv = new();
    private readonly PictureBox picAnh = new() { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
    private readonly Label lblChiTiet = new() { AutoSize = false, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };
    private readonly Label lblMatchInfo = new() { AutoSize = false, Height = 32, Dock = DockStyle.Top, ForeColor = Color.FromArgb(15, 43, 77), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

    private List<CitizenProfileDto> _items = new();
    private List<BodyPickItem> _bodies = new();

    private sealed record BodyPickItem(long MaHoSoThiThe, string Display)
    {
        public override string ToString() => Display;
    }

    public FrmHoSoCongDan()
    {
        Text = "Kho Hồ sơ Công dân (CCCD) & Đối chiếu nhận dạng";
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9f);

        cboGioiTinh.Items.AddRange(new object[] { "Tất cả", "Nam", "Nữ" });
        cboGioiTinh.SelectedIndex = 0;
        cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Hoạt động", "Đang mất tích", "Đã mất" });
        cboTrangThai.SelectedIndex = 0;

        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(10, 8, 10, 6),
            BackColor = Color.White,
            WrapContents = false
        };
        top.Controls.Add(new Label { Text = "Từ khóa:", AutoSize = true, Margin = new Padding(0, 6, 6, 0) });
        top.Controls.Add(txtSearch);
        top.Controls.Add(new Label { Text = "Giới tính:", AutoSize = true, Margin = new Padding(10, 6, 6, 0) });
        top.Controls.Add(cboGioiTinh);
        top.Controls.Add(new Label { Text = "Trạng thái:", AutoSize = true, Margin = new Padding(10, 6, 6, 0) });
        top.Controls.Add(cboTrangThai);
        top.Controls.Add(btnTim);
        top.Controls.Add(new Label { Text = "Thi thể:", AutoSize = true, Margin = new Padding(14, 6, 6, 0) });
        top.Controls.Add(cboThiThe);
        top.Controls.Add(btnDoiChieu);

        StyleBtn(btnTim, Color.FromArgb(21, 101, 192));
        StyleBtn(btnDoiChieu, Color.FromArgb(15, 118, 110));

        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.RowHeadersVisible = false;

        var right = new Panel { Dock = DockStyle.Right, Width = 360, Padding = new Padding(12), BackColor = Color.White };
        picAnh.Dock = DockStyle.Top;
        picAnh.Height = 250;
        var detailBox = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
        detailBox.Controls.Add(lblChiTiet);
        right.Controls.Add(detailBox);
        right.Controls.Add(picAnh);

        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        left.Controls.Add(dgv);
        left.Controls.Add(lblMatchInfo);

        Controls.Add(left);
        Controls.Add(right);
        Controls.Add(top);

        btnTim.Click += async (_, _) => await LoadCitizensAsync();
        txtSearch.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await LoadCitizensAsync(); } };
        cboGioiTinh.SelectedIndexChanged += async (_, _) => await LoadCitizensAsync();
        cboTrangThai.SelectedIndexChanged += async (_, _) => await LoadCitizensAsync();
        btnDoiChieu.Click += async (_, _) => await MatchWithSelectedBodyAsync();
        dgv.SelectionChanged += (_, _) => ShowSelectedDetails();

        Load += async (_, _) =>
        {
            await LoadBodiesAsync();
            await LoadCitizensAsync();
        };
    }

    private static void StyleBtn(Button b, Color bg)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.BackColor = bg;
        b.ForeColor = Color.White;
        b.Cursor = Cursors.Hand;
        b.Margin = new Padding(6, 0, 0, 0);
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
            lblMatchInfo.Text = $"Kết quả đối chiếu {body.Display} với Kho Công dân (Top {matches.Count}):";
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

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        picAnh.Image?.Dispose();
        picAnh.Image = null;
        base.OnFormClosed(e);
    }
}

