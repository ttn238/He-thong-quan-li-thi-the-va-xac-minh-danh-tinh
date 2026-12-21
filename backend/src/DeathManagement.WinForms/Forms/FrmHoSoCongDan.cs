using DeathManagement.API.DTOs.Citizen;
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
        dgv.SelectionChanged += (_, _) => ShowSelectedDetails();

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

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        picAnh.Image?.Dispose();
        picAnh.Image = null;
        base.OnFormClosed(e);
    }
}

