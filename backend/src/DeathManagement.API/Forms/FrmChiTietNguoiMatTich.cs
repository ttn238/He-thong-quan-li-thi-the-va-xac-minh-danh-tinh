using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Repositories;
using DeathManagement.API.Security;
using DeathManagement.API.Services;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình Xem chi tiết hồ sơ người mất tích chia 4 Tab (Task 8.4):
/// (1) Thông tin cá nhân, (2) Người thân, (3) Album ảnh, (4) Lịch sử đối sánh.
/// </summary>
public sealed class FrmChiTietNguoiMatTich : Form
{
    private readonly long _maHoSoMatTich;
    private MissingPersonDetailDto? _current;

    // Header
    private readonly Label lblTieuDe = new() { AutoSize = true, Font = UITheme.FontHeading(12f), ForeColor = UITheme.Navy };
    private readonly Label lblPhuDe = new() { AutoSize = true, Font = UITheme.FontRegular(9f), ForeColor = UITheme.Muted };
    private readonly Label lblBadgeTrangThai = new()
    {
        AutoSize = false,
        Size = new Size(165, 30),
        TextAlign = ContentAlignment.MiddleCenter,
        Font = UITheme.FontBold(9f)
    };
    private readonly Button btnLamMoi = new()
    {
        Text = "🔄 Làm mới",
        AutoSize = true,
        MinimumSize = new Size(105, 30),
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Soft,
        ForeColor = UITheme.Navy,
        Font = UITheme.FontBold(8.5f),
        Cursor = Cursors.Hand
    };
    private readonly Button btnLichSuXacMinh = new()
    {
        Text = "📜 Lịch sử xác minh",
        AutoSize = true,
        MinimumSize = new Size(145, 30),
        FlatStyle = FlatStyle.Flat,
        BackColor = ColorTranslator.FromHtml("#0f766e"),
        ForeColor = Color.White,
        Font = UITheme.FontBold(8.5f),
        Cursor = Cursors.Hand
    };
    private readonly Button btnSuaDacDiem = new()
    {
        Text = "🧬 Sửa đặc điểm",
        AutoSize = true,
        MinimumSize = new Size(135, 30),
        FlatStyle = FlatStyle.Flat,
        BackColor = ColorTranslator.FromHtml("#b45309"),
        ForeColor = Color.White,
        Font = UITheme.FontBold(8.5f),
        Cursor = Cursors.Hand
    };
    private readonly Label lblThongBao = new() { AutoSize = true, Font = UITheme.FontRegular(9f), ForeColor = UITheme.Muted };

    // Tabs
    private readonly TabControl tabMain = new() { Dock = DockStyle.Fill, Font = UITheme.FontBold(9.5f), Padding = new Point(14, 6) };
    private readonly TabPage tabThongTin = new("Thông tin cá nhân") { BackColor = UITheme.Bg, Padding = new Padding(12) };
    private readonly TabPage tabNguoiThan = new("Người thân") { BackColor = UITheme.Bg, Padding = new Padding(12) };
    private readonly TabPage tabHinhAnh = new("Album ảnh") { BackColor = UITheme.Bg, Padding = new Padding(12) };
    private readonly TabPage tabDoiSanh = new("Lịch sử đối sánh") { BackColor = UITheme.Bg, Padding = new Padding(12) };

    // Tab 1: Thông tin cá nhân
    private readonly Label lblMaHoSo = MakeValLabel();
    private readonly Label lblHoTen = MakeValLabel();
    private readonly Label lblNgaySinh = MakeValLabel();
    private readonly Label lblGioiTinh = MakeValLabel();
    private readonly Label lblThoiGianMatTich = MakeValLabel();
    private readonly Label lblNoiMatTich = MakeValLabel();
    private readonly Label lblChieuCao = MakeValLabel();
    private readonly Label lblTrangThaiText = MakeValLabel();
    private readonly TextBox txtDacDiemNhanDang = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle,
        Font = UITheme.FontRegular(9.5f),
        ForeColor = UITheme.DarkText
    };

    // Tab 2: Người thân
    private readonly Label lblDemNguoiThan = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy };
    private readonly DataGridView dgvNguoiThan = CreateStyledGrid();

    // Tab 3: Album ảnh
    private readonly Label lblDemHinhAnh = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy };
    private readonly DataGridView dgvHinhAnh = CreateStyledGrid();
    private readonly PictureBox picAnhPreview = new()
    {
        Dock = DockStyle.Fill,
        SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = ColorTranslator.FromHtml("#0f172a")
    };
    private readonly Label lblAnhPreviewInfo = new()
    {
        Dock = DockStyle.Bottom,
        Height = 46,
        Font = UITheme.FontRegular(8.5f),
        ForeColor = UITheme.Muted,
        Text = "Chọn một hình ảnh ở bảng bên trái để xem trước.",
        Padding = new Padding(6, 4, 6, 4)
    };

    // Tab 4: Lịch sử đối sánh
    private readonly Label lblDemDoiSanh = new() { AutoSize = true, Font = UITheme.FontBold(9f), ForeColor = UITheme.Navy };
    private readonly DataGridView dgvDoiSanh = CreateStyledGrid();

    public FrmChiTietNguoiMatTich(long maHoSoMatTich)
    {
        _maHoSoMatTich = maHoSoMatTich;
        Text = $"Chi tiết hồ sơ người mất tích #{maHoSoMatTich}";
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1200, 760);
        MinimumSize = new Size(1040, 640);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UITheme.Bg;
        Font = UITheme.FontRegular(9.5f);

        BuildUI();
        Shown += async (_, _) => await TaiDuLieuAsync();
    }

    private static Label MakeKeyLabel(string text) => new()
    {
        Text = text,
        AutoSize = false,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight,
        Font = UITheme.FontBold(9f),
        ForeColor = UITheme.Muted,
        Padding = new Padding(0, 0, 10, 0)
    };

    private static Label MakeValLabel() => new()
    {
        Text = "—",
        AutoSize = false,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = UITheme.FontRegular(9.5f),
        ForeColor = UITheme.DarkText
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
        g.ColumnHeadersDefaultCellStyle.Font = UITheme.FontBold(9f);
        g.ColumnHeadersHeight = 34;
        g.RowTemplate.Height = 30;
        return g;
    }

    private static DataGridViewTextBoxColumn MakeCol(string prop, string header, float weight = 100, string? format = null)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = prop,
            DataPropertyName = prop,
            HeaderText = header,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (!string.IsNullOrEmpty(format))
            col.DefaultCellStyle.Format = format;
        return col;
    }

    private void BuildUI()
    {
        // Header
        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.White, Padding = new Padding(18, 10, 18, 10) };
        var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        lblTieuDe.Location = new Point(0, 2);
        lblTieuDe.AutoEllipsis = true;
        lblPhuDe.Location = new Point(0, 32);
        lblPhuDe.AutoEllipsis = true;
        pnlLeft.Controls.Add(lblTieuDe);
        pnlLeft.Controls.Add(lblPhuDe);

        var pnlRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            AutoSize = true,
            Padding = new Padding(12, 8, 0, 0)
        };
        btnLamMoi.Click += async (_, _) => await TaiDuLieuAsync();
        btnLichSuXacMinh.FlatAppearance.BorderSize = 0;
        btnLichSuXacMinh.Visible = AccessControl.Can(AuthorizationPolicies.ResourceVerification, AuthorizationPolicies.ActionView)
            || AccessControl.Can(AuthorizationPolicies.ResourceVerification, AuthorizationPolicies.ActionApprove);
        btnLichSuXacMinh.Click += (_, _) =>
        {
            using var frm = new FrmLichSuXacMinh(maHoSoMatTich: _maHoSoMatTich);
            frm.ShowDialog(this);
        };
        btnSuaDacDiem.FlatAppearance.BorderSize = 0;
        btnSuaDacDiem.Visible = AccessControl.Can(AuthorizationPolicies.ResourceMissingPerson, AuthorizationPolicies.ActionUpdate);
        btnSuaDacDiem.Click += async (_, _) => await OpenEditCharacteristicsDialogAsync();
        pnlRight.Controls.Add(btnLamMoi);
        pnlRight.Controls.Add(btnSuaDacDiem);
        pnlRight.Controls.Add(btnLichSuXacMinh);
        pnlRight.Controls.Add(lblBadgeTrangThai);

        pnlTop.Controls.Add(pnlLeft);
        pnlTop.Controls.Add(pnlRight);

        // Tab 1: Thông tin cá nhân
        var grpInfo = new GroupBox
        {
            Text = "Thông tin hành chính và nhân trắc học",
            Dock = DockStyle.Top,
            Height = 290,
            BackColor = Color.White,
            Font = UITheme.FontBold(9.5f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(14)
        };
        var tbl = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 4,
            Padding = new Padding(6)
        };
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
        tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        for (int i = 0; i < 4; i++) tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

        tbl.Controls.Add(MakeKeyLabel("Mã hồ sơ:"), 0, 0);
        tbl.Controls.Add(lblMaHoSo, 1, 0);
        tbl.Controls.Add(MakeKeyLabel("Trạng thái:"), 2, 0);
        tbl.Controls.Add(lblTrangThaiText, 3, 0);

        tbl.Controls.Add(MakeKeyLabel("Họ và tên:"), 0, 1);
        tbl.Controls.Add(lblHoTen, 1, 1);
        tbl.Controls.Add(MakeKeyLabel("Giới tính:"), 2, 1);
        tbl.Controls.Add(lblGioiTinh, 3, 1);

        tbl.Controls.Add(MakeKeyLabel("Ngày sinh / Tuổi:"), 0, 2);
        tbl.Controls.Add(lblNgaySinh, 1, 2);
        tbl.Controls.Add(MakeKeyLabel("Thời gian mất tích:"), 2, 2);
        tbl.Controls.Add(lblThoiGianMatTich, 3, 2);

        tbl.Controls.Add(MakeKeyLabel("Nơi mất tích:"), 0, 3);
        tbl.Controls.Add(lblNoiMatTich, 1, 3);
        tbl.Controls.Add(MakeKeyLabel("Chiều cao ước tính:"), 2, 3);
        tbl.Controls.Add(lblChieuCao, 3, 3);

        grpInfo.Controls.Add(tbl);

        var grpDacDiem = new GroupBox
        {
            Text = "Đặc điểm nhận dạng và nhân trắc học",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9.5f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(14)
        };
        grpDacDiem.Controls.Add(txtDacDiemNhanDang);

        tabThongTin.Controls.Add(grpDacDiem);
        tabThongTin.Controls.Add(grpInfo);

        // Tab 2: Người thân
        dgvNguoiThan.Columns.AddRange(
            MakeCol(nameof(MissingPersonRelativeDto.HoTen), "Họ tên người thân", 120),
            MakeCol(nameof(MissingPersonRelativeDto.QuanHe), "Quan hệ", 70),
            MakeCol(nameof(MissingPersonRelativeDto.SoDienThoai), "Số điện thoại", 80),
            MakeCol(nameof(MissingPersonRelativeDto.DiaChi), "Địa chỉ liên hệ", 160));
        tabNguoiThan.Controls.Add(WrapGridSection("Danh sách người thân liên hệ", lblDemNguoiThan, dgvNguoiThan));

        // Tab 3: Album ảnh (bảng bên trái + khung xem trước ảnh bên phải)
        dgvHinhAnh.Columns.AddRange(
            MakeCol(nameof(MissingPersonImageDto.MaHinhAnh), "Mã ảnh", 48),
            MakeCol(nameof(MissingPersonImageDto.TenGoc), "Tên tệp", 115),
            MakeCol(nameof(MissingPersonImageDto.LoaiHinhAnh), "Loại ảnh", 90),
            MakeCol(nameof(MissingPersonImageDto.KichThuocHienThi), "Dung lượng", 62),
            MakeCol(nameof(MissingPersonImageDto.MoTa), "Mô tả", 120),
            MakeCol(nameof(MissingPersonImageDto.NguoiTaiLen), "Người tải lên", 90),
            MakeCol(nameof(MissingPersonImageDto.ThoiGianTaiLen), "Thời gian tải", 90, "dd/MM/yyyy HH:mm"));
        dgvHinhAnh.SelectionChanged += (_, _) => HienThiAnhXemTruoc();

        var splitAnh = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            BackColor = UITheme.Bg
        };
        Shown += (_, _) =>
        {
            if (splitAnh.Width > 100)
                splitAnh.SplitterDistance = Math.Clamp(620, splitAnh.Panel1MinSize, splitAnh.Width - splitAnh.Panel2MinSize);
        };
        splitAnh.Panel1.Controls.Add(WrapGridSection("Album hình ảnh hồ sơ", lblDemHinhAnh, dgvHinhAnh));

        var grpPreview = new GroupBox
        {
            Text = "Xem trước hình ảnh",
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9.5f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(8)
        };
        grpPreview.Controls.Add(picAnhPreview);
        grpPreview.Controls.Add(lblAnhPreviewInfo);
        splitAnh.Panel2.Controls.Add(grpPreview);
        tabHinhAnh.Controls.Add(splitAnh);

        // Tab 4: Lịch sử đối sánh
        dgvDoiSanh.Columns.AddRange(
            MakeCol(nameof(MissingPersonMatchDto.MaDoiSanh), "Mã đối sánh", 60),
            MakeCol(nameof(MissingPersonMatchDto.MaHoSoThiThe), "Mã hồ sơ thi thể", 75),
            MakeCol(nameof(MissingPersonMatchDto.DiemHienThi), "Điểm phù hợp", 70),
            MakeCol(nameof(MissingPersonMatchDto.NhanMucDoPhuHop), "Mức độ", 80),
            MakeCol(nameof(MissingPersonMatchDto.NhanTrangThai), "Trạng thái", 85),
            MakeCol(nameof(MissingPersonMatchDto.TieuChi), "Tiêu chí đối sánh", 140),
            MakeCol(nameof(MissingPersonMatchDto.NguoiYeuCau), "Người yêu cầu", 95),
            MakeCol(nameof(MissingPersonMatchDto.ThoiGianYeuCau), "Thời gian", 95, "dd/MM/yyyy HH:mm"));
        tabDoiSanh.Controls.Add(WrapGridSection("Danh sách các ca đối sánh nghi vấn với thi thể", lblDemDoiSanh, dgvDoiSanh));

        tabMain.TabPages.AddRange([tabThongTin, tabNguoiThan, tabHinhAnh, tabDoiSanh]);

        // Footer
        var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.White, Padding = new Padding(16, 8, 16, 4) };
        pnlFooter.Controls.Add(lblThongBao);

        Controls.Add(tabMain);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTop);
    }

    private static GroupBox WrapGridSection(string title, Label countLabel, DataGridView grid)
    {
        var grp = new GroupBox
        {
            Text = title,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Font = UITheme.FontBold(9.5f),
            ForeColor = UITheme.Navy,
            Padding = new Padding(10)
        };
        var pnlBar = new Panel { Dock = DockStyle.Top, Height = 26 };
        countLabel.Location = new Point(2, 4);
        pnlBar.Controls.Add(countLabel);

        grp.Controls.Add(grid);
        grp.Controls.Add(pnlBar);
        return grp;
    }

    public async Task TaiDuLieuAsync()
    {
        btnLamMoi.Enabled = false;
        lblThongBao.Text = "Đang tải chi tiết hồ sơ người mất tích...";
        try
        {
            await using var db = Program.NewDb();
            var service = new MissingPersonService(new MissingPersonRepository(db));
            var dto = await service.GetByIdAsync(_maHoSoMatTich);
            if (IsDisposed) return;

            if (dto == null)
            {
                lblThongBao.Text = $"Không tìm thấy hồ sơ người mất tích #{_maHoSoMatTich}.";
                MessageBox.Show(lblThongBao.Text, "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BindData(dto);
            lblThongBao.Text = $"Đã tải xong hồ sơ #{dto.MaHoSoMatTich} lúc {DateTime.Now:HH:mm:ss}.";
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            lblThongBao.Text = ex.Message;
            MessageBox.Show(ex.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed) btnLamMoi.Enabled = true;
        }
    }

    private void BindData(MissingPersonDetailDto dto)
    {
        _current = dto;
        lblTieuDe.Text = $"HỒ SƠ NGƯỜI MẤT TÍCH #{dto.MaHoSoMatTich} — {dto.HoTen}";
        lblPhuDe.Text = dto.ThoiGianMatTich.HasValue
            ? $"Thời điểm mất tích: {dto.ThoiGianMatTich.Value:dd/MM/yyyy HH:mm}  |  Nơi mất tích: {dto.NoiMatTich ?? "Chưa cập nhật"}"
            : $"Nơi mất tích: {dto.NoiMatTich ?? "Chưa cập nhật"}";

        lblBadgeTrangThai.Text = dto.NhanTrangThai;
        lblBadgeTrangThai.BackColor = ColorTranslator.FromHtml(dto.MauTrangThai);
        lblBadgeTrangThai.ForeColor = ColorTranslator.FromHtml(dto.MauChuTrangThai);

        // Tab 1
        lblMaHoSo.Text = $"#{dto.MaHoSoMatTich}";
        lblHoTen.Text = dto.HoTen;
        lblGioiTinh.Text = dto.NhanGioiTinh;
        lblNgaySinh.Text = dto.NgaySinh.HasValue
            ? $"{dto.NgaySinh.Value:dd/MM/yyyy} ({dto.TuoiUocTinh} tuổi)"
            : "Chưa rõ";
        lblThoiGianMatTich.Text = dto.ThoiGianMatTich.HasValue
            ? dto.ThoiGianMatTich.Value.ToString("dd/MM/yyyy HH:mm")
            : "Chưa rõ";
        lblNoiMatTich.Text = string.IsNullOrWhiteSpace(dto.NoiMatTich) ? "Chưa cập nhật" : dto.NoiMatTich;
        lblChieuCao.Text = dto.ChieuCao.HasValue ? $"{dto.ChieuCao.Value:0.##} cm" : "Chưa rõ";
        lblTrangThaiText.Text = dto.NhanTrangThai;
        btnSuaDacDiem.Enabled = !string.Equals(dto.TrangThai, Entities.MissingPerson.StatusDaDong, StringComparison.OrdinalIgnoreCase);
        txtDacDiemNhanDang.Text = string.IsNullOrWhiteSpace(dto.DacDiemNhanDang)
            ? "Chưa cập nhật đặc điểm nhận dạng."
            : dto.DacDiemNhanDang;

        // Tab 2
        dgvNguoiThan.DataSource = dto.NguoiThan;
        lblDemNguoiThan.Text = dto.NguoiThan.Count == 0
            ? "Chưa có thông tin người thân liên hệ."
            : $"Tổng số người thân liên hệ: {dto.NguoiThan.Count}";
        tabNguoiThan.Text = $"Người thân ({dto.NguoiThan.Count})";

        // Tab 3
        dgvHinhAnh.DataSource = dto.HinhAnh;
        lblDemHinhAnh.Text = !dto.CoQuyenXemHinhAnh
            ? "Tài khoản không có quyền xem hình ảnh hồ sơ."
            : dto.HinhAnh.Count == 0
                ? "Chưa có hình ảnh nào được tải lên."
                : $"Tổng số hình ảnh: {dto.HinhAnh.Count}";
        tabHinhAnh.Text = $"Album ảnh ({dto.HinhAnh.Count})";

        // Tab 4
        dgvDoiSanh.DataSource = dto.KetQuaDoiSanh;
        lblDemDoiSanh.Text = !dto.CoQuyenXemDoiSanh
            ? "Tài khoản không có quyền xem kết quả đối sánh."
            : dto.KetQuaDoiSanh.Count == 0
                ? "Chưa phát sinh ca đối sánh nghi vấn nào."
                : $"Tổng số ca đối sánh nghi vấn: {dto.KetQuaDoiSanh.Count}";
        tabDoiSanh.Text = $"Lịch sử đối sánh ({dto.KetQuaDoiSanh.Count})";
        HienThiAnhXemTruoc();
    }

    private void HienThiAnhXemTruoc()
    {
        var old = picAnhPreview.Image;
        picAnhPreview.Image = null;
        old?.Dispose();

        if (dgvHinhAnh.CurrentRow?.DataBoundItem is not MissingPersonImageDto img)
        {
            lblAnhPreviewInfo.Text = "Chọn một hình ảnh ở bảng bên trái để xem trước.";
            return;
        }

        if (string.Equals(img.DuongDan, "PRIVATE_PROTECTED_IMAGE", StringComparison.OrdinalIgnoreCase))
        {
            lblAnhPreviewInfo.Text = $"{img.TenGoc} — Ảnh nhạy cảm đã được bảo vệ quyền truy cập.";
            return;
        }

        var root = Program.Config["Storage:RootPath"] ?? @"D:\DeathManagementStorage";
        var rel = img.DuongDan.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.IsPathRooted(img.DuongDan) && File.Exists(img.DuongDan)
            ? img.DuongDan
            : Path.Combine(root, rel);

        if (File.Exists(fullPath))
        {
            try
            {
                using var fs = File.OpenRead(fullPath);
                using var ms = new MemoryStream();
                fs.CopyTo(ms);
                ms.Position = 0;
                picAnhPreview.Image = System.Drawing.Image.FromStream(ms);
                lblAnhPreviewInfo.Text = $"{img.TenGoc} ({img.KichThuocHienThi}) — {img.LoaiHinhAnh}";
                return;
            }
            catch
            {
                // Fallback phía dưới nếu ảnh không đọc được
            }
        }

        lblAnhPreviewInfo.Text = $"{img.TenGoc} ({img.KichThuocHienThi}) — Không tìm thấy tệp ảnh trên ổ đĩa local.";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        picAnhPreview.Image?.Dispose();
        picAnhPreview.Image = null;
        base.OnFormClosed(e);
    }

    private async Task OpenEditCharacteristicsDialogAsync()
    {
        if (_current == null) return;

        using var dlg = new Form
        {
            Text = $"Cập nhật đặc điểm nhận dạng — Hồ sơ #{_current.MaHoSoMatTich}",
            AutoScaleMode = AutoScaleMode.Dpi,
            Size = new Size(1040, 560),
            MinimumSize = new Size(940, 500),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = UITheme.Bg,
            Padding = new Padding(12)
        };

        var ctrl = new MissingPersonCharacteristicsControl { Dock = DockStyle.Fill };
        ctrl.LoadCharacteristics(_current.ChieuCao, _current.DacDiemNhanDang, _current.DacDiemChiTiet);

        var pnlBottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 52,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 8, 0, 0)
        };
        var btnLuu = new Button
        {
            Text = "💾 Lưu đặc điểm",
            AutoSize = true,
            MinimumSize = new Size(165, 36),
            Padding = new Padding(10, 0, 10, 0),
            BackColor = UITheme.Navy,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UITheme.FontBold(9f),
            Cursor = Cursors.Hand
        };
        btnLuu.FlatAppearance.BorderSize = 0;
        var btnHuy = new Button
        {
            Text = "Hủy",
            Width = 90,
            Height = 34,
            BackColor = UITheme.Soft,
            ForeColor = UITheme.Navy,
            FlatStyle = FlatStyle.Flat
        };
        btnHuy.FlatAppearance.BorderSize = 0;
        btnHuy.Click += (_, _) => dlg.Close();

        btnLuu.Click += async (_, _) =>
        {
            btnLuu.Enabled = false;
            try
            {
                var dto = ctrl.GetCharacteristics();
                var service = new MissingPersonService();
                await service.UpdateCharacteristicsAsync(_current.MaHoSoMatTich, new UpdateMissingPersonCharacteristicsRequest
                {
                    ChieuCao = dto.ChieuCao,
                    DacDiemNhanDang = MissingPersonCharacteristicsHelper.FormatText(dto),
                    DacDiemChiTiet = dto
                });
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể cập nhật đặc điểm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!dlg.IsDisposed) btnLuu.Enabled = true;
            }
        };

        pnlBottom.Controls.Add(btnLuu);
        pnlBottom.Controls.Add(btnHuy);
        dlg.Controls.Add(ctrl);
        dlg.Controls.Add(pnlBottom);

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            await TaiDuLieuAsync();
        }
    }
}
