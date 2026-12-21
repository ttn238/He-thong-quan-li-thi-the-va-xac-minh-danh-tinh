using System.Drawing.Drawing2D;
using DeathManagement.API.DTOs.Image;
using DeathManagement.API.Security;
using DeathManagement.API.Services;

namespace DeathManagement.API.Forms;

public partial class FrmQuanLyHinhAnh : Form
{
    private List<ImageDto> _currentImages = new();
    private bool _isGridView = false;
    private readonly bool _coQuyenXemNhayCam;

    public FrmQuanLyHinhAnh()
    {
        // Quyền cán bộ / Admin / Nhà xác: mặc định cho phép trừ khi là vai trò NGUOI_DAN
        AccessControl.Require(AuthorizationPolicies.ResourceFile, AuthorizationPolicies.ActionView);
        // Chỉ để ẩn/hiện bộ lọc; ImageService tự kiểm tra lại quyền xem ảnh nhạy cảm từ token
        _coQuyenXemNhayCam = AccessControl.CanPolicy(AuthorizationPolicies.RequireSensitiveDataViewer);

        InitializeComponent();
        FormUi.Configure(this);
        InitControls();
        BuildUI();
        Load += (_, _) => LoadData();
    }

    private void InitControls()
    {
        btnTaiAnhMoi.FlatAppearance.BorderSize = 0;
        btnCheDoXem.FlatAppearance.BorderColor = UITheme.Line;

        cboLoaiHinhAnh.Items.AddRange(new object[]
        {
            "Tất cả loại ảnh",
            "ThiThe_KhamNghiem",
            "ThiThe_KhuonMat",
            "ThiThe_ToanThan",
            "MatTich_ChanDung",
            "MatTich_DacDiem",
            "HienTruong_Xe",
            "HienTruong_VatDung",
            "MinhChung_ADN"
        });
        cboLoaiHinhAnh.SelectedIndex = 0;

        cboLocDoiTuong.Items.AddRange(new object[]
        {
            "Tất cả hồ sơ",
            "Chỉ hồ sơ tử thi",
            "Chỉ hồ sơ người mất tích"
        });
        cboLocDoiTuong.SelectedIndex = 0;

        txtTimKiem.TextChanged += (s, e) => FilterAndRender();
        cboLoaiHinhAnh.SelectedIndexChanged += (s, e) => LoadData();
        cboLocDoiTuong.SelectedIndexChanged += (s, e) => LoadData();
        chkChiNhayCam.CheckedChanged += (s, e) => LoadData();

        btnCheDoXem.Click += (s, e) =>
        {
            _isGridView = !_isGridView;
            btnCheDoXem.Text = _isGridView ? "🖼️ XEM DẠNG THẺ (GALLERY)" : "📋 XEM BẢNG DỮ LIỆU";
            flowGallery.Visible = !_isGridView;
            dgvList.Visible = _isGridView;
            if (_isGridView) RenderGrid();
        };

        btnTaiAnhMoi.Click += (s, e) =>
        {
            if (!PermissionUi.Check(this, AuthorizationPolicies.ResourceFile, AuthorizationPolicies.ActionCreate)) return;   // <-- THÊM
            using var f = new FrmTaiLenHinhAnh();
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                LoadData();
            }
        };

        SetupDataGrid();
    }

    private void BuildUI()
    {
        pnlFilter.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, pnlFilter.Height - 1, pnlFilter.Width, pnlFilter.Height - 1);
        };

        chkChiNhayCam.Visible = _coQuyenXemNhayCam; // Chỉ hiện lọc nhạy cảm cho người có quyền

        pnlBottom.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawLine(pen, 0, 0, pnlBottom.Width, 0);
        };
    }

    private void SetupDataGrid()
    {
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHinhAnh", HeaderText = "ID", FillWeight = 30 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenGoc", HeaderText = "Tên tệp gốc", FillWeight = 110 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "LoaiHinhAnh", HeaderText = "Phân loại", FillWeight = 80 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "DungLuong", HeaderText = "Dung lượng", FillWeight = 50 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "KichThuoc", HeaderText = "Độ phân giải", FillWeight = 55 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "NhayCam", HeaderText = "Độ nhạy cảm", FillWeight = 60 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "NguoiTai", HeaderText = "Người tải lên", FillWeight = 75 });
        dgvList.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Thời điểm tải", FillWeight = 70 });

        dgvList.CellFormatting += (s, e) =>
        {
            if (dgvList.Columns[e.ColumnIndex].Name == "NhayCam" && e.Value != null)
            {
                var val = e.Value.ToString();
                if (val!.Contains("Nhạy cảm"))
                {
                    e.CellStyle!.ForeColor = UITheme.Red;
                    e.CellStyle.Font = UITheme.FontBold(8.5f);
                }
                else
                {
                    e.CellStyle!.ForeColor = UITheme.Green;
                }
            }
        };

        dgvList.CellDoubleClick += (s, e) =>
        {
            if (e.RowIndex >= 0 && dgvList.Rows[e.RowIndex].Tag is ImageDto dto)
            {
                XemChiTiet(dto);
            }
        };
    }

    private async void LoadData()
    {
        try
        {
            var filter = new ImageFilterRequest
            {
                Keyword = txtTimKiem.Text.Trim(),
                LoaiHinhAnh = cboLoaiHinhAnh.SelectedIndex > 0 ? cboLoaiHinhAnh.SelectedItem?.ToString() : null,
                ChiHienNhayCam = chkChiNhayCam.Checked ? true : null
            };

            var doiTuong = cboLocDoiTuong.SelectedIndex;
            if (doiTuong == 1) filter.ChiHoSoThiThe = true; // Chỉ hồ sơ tử thi
            else if (doiTuong == 2) filter.ChiHoSoMatTich = true; // Chỉ hồ sơ người mất tích

            using var db = Program.NewDb();
            var service = new ImageService(db);
            _currentImages = await service.LayDanhSachHinhAnhAsync(filter, _coQuyenXemNhayCam);

            FilterAndRender();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi tải danh sách hình ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterAndRender()
    {
        var kw = txtTimKiem.Text.Trim().ToLower();
        var filtered = _currentImages;
        if (!string.IsNullOrEmpty(kw))
        {
            filtered = filtered.Where(x => x.TenGoc.ToLower().Contains(kw) ||
                                           (x.MoTa != null && x.MoTa.ToLower().Contains(kw)) ||
                                           x.NguoiTaiLen.ToLower().Contains(kw)).ToList();
        }

        long totalBytes = filtered.Sum(x => x.KichThuoc);
        int sensitiveCount = filtered.Count(x => x.LaNhayCam);

        lblTongSo.Text = $"Tổng số: {filtered.Count} hình ảnh | Đang hiển thị: {filtered.Count} tệp";
        lblDungLuong.Text = $"Dung lượng: {totalBytes / (1024.0 * 1024.0):F2} MB (Trong đó {sensitiveCount} ảnh nhạy cảm)";

        if (_isGridView)
            RenderGrid(filtered);
        else
            RenderGallery(filtered);
    }

    private void RenderGallery(List<ImageDto>? images = null)
    {
        var list = images ?? _currentImages;
        flowGallery.SuspendLayout();
        flowGallery.Controls.Clear();

        if (list.Count == 0)
        {
            var pnlEmpty = new Panel { Size = new Size(600, 120), Margin = new Padding(200, 100, 0, 0), BackColor = Color.Transparent };
            var lblEmpty = new Label
            {
                Text = "Không tìm thấy hình ảnh nào phù hợp với bộ lọc hiện tại.",
                Font = UITheme.FontBold(11),
                ForeColor = UITheme.Muted,
                AutoSize = true,
                Location = new Point(20, 40)
            };
            pnlEmpty.Controls.Add(lblEmpty);
            flowGallery.Controls.Add(pnlEmpty);
            flowGallery.ResumeLayout();
            return;
        }

        foreach (var img in list)
        {
            flowGallery.Controls.Add(CreateImageCard(img));
        }

        flowGallery.ResumeLayout();
    }

    private Panel CreateImageCard(ImageDto img)
    {
        var card = new Panel
        {
            Size = new Size(220, 275),
            Margin = new Padding(10, 10, 12, 12),
            BackColor = Color.White
        };
        card.Paint += (s, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            if (img.LaNhayCam)
            {
                using var redBrush = new SolidBrush(UITheme.Red);
                e.Graphics.FillRectangle(redBrush, 0, 0, card.Width, 3);
            }
        };

        // Thumbnail PictureBox
        var pic = new PictureBox
        {
            Location = new Point(10, 10),
            Size = new Size(200, 140),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = ColorTranslator.FromHtml("#222222"),
            Cursor = Cursors.Hand
        };

        // Load ảnh thumbnail nhẹ nhàng
        LoadThumbnail(pic, img);
        pic.Click += (s, e) => XemChiTiet(img);

        // Badge nhạy cảm
        if (img.LaNhayCam)
        {
            var badge = new Label
            {
                Text = "⚠️ NHẠY CẢM",
                BackColor = UITheme.Red,
                ForeColor = Color.White,
                Font = UITheme.FontBold(7),
                Padding = new Padding(4, 2, 4, 2),
                AutoSize = true,
                Location = new Point(12, 12)
            };
            card.Controls.Add(badge);
            badge.BringToFront();
        }

        // Tên file gốc
        var lblName = new Label
        {
            Text = img.TenGoc,
            Font = UITheme.FontBold(8.5f),
            ForeColor = UITheme.Navy,
            Size = new Size(200, 36),
            Location = new Point(10, 155),
            AutoEllipsis = true,
            Cursor = Cursors.Hand
        };
        lblName.Click += (s, e) => XemChiTiet(img);

        // Metadata ngắn gọn
        var lblType = new Label
        {
            Text = $"🏷️ {img.LoaiHinhAnh}",
            Font = UITheme.FontRegular(7.5f),
            ForeColor = UITheme.Blue,
            Size = new Size(200, 16),
            Location = new Point(10, 192),
            AutoEllipsis = true
        };

        var lblSize = new Label
        {
            Text = $"📦 {img.KichThuoc / 1024.0:F1} KB | {img.ThoiGianTaiLen:dd/MM/yyyy}",
            Font = UITheme.FontRegular(7.5f),
            ForeColor = UITheme.Muted,
            Size = new Size(200, 16),
            Location = new Point(10, 210)
        };

        // Nút xem chi tiết & xóa
        var btnView = new Button
        {
            Text = "XEM ẢNH",
            Location = new Point(10, 234),
            Size = new Size(130, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Soft,
            ForeColor = UITheme.Navy,
            Font = UITheme.FontBold(7.5f),
            Cursor = Cursors.Hand
        };
        btnView.FlatAppearance.BorderColor = UITheme.Line;
        btnView.Click += (s, e) => XemChiTiet(img);

        var btnDel = new Button
        {
            Text = "🗑️",
            Location = new Point(148, 234),
            Size = new Size(62, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = UITheme.Red,
            Font = UITheme.FontBold(8),
            Cursor = Cursors.Hand
        };
        btnDel.FlatAppearance.BorderColor = UITheme.Line;
        btnDel.Click += async (s, e) => await XoaAnhAsync(img);

        card.Controls.AddRange(new Control[] { pic, lblName, lblType, lblSize, btnView, btnDel });
        return card;
    }

    private async void LoadThumbnail(PictureBox pic, ImageDto img)
    {
        try
        {
            var bytes = await RemoteImageClient.ReadImageBytesAsync(img.MaHinhAnh, _coQuyenXemNhayCam);
            if (pic.IsDisposed) return;

            if (bytes != null && bytes.Length > 0)
            {
                using var stream = new MemoryStream(bytes);
                using var temp = System.Drawing.Image.FromStream(stream);
                pic.Image = new Bitmap(temp);
            }
            else
            {
                pic.Image = TaoThumbPlaceholder(img.LoaiHinhAnh, img.LaNhayCam);
            }
        }
        catch
        {
            if (!pic.IsDisposed)
                pic.Image = TaoThumbPlaceholder(img.LoaiHinhAnh, true);
        }
    }

    private static Bitmap TaoThumbPlaceholder(string text, bool isSensitive)
    {
        var bmp = new Bitmap(200, 140);
        using var g = Graphics.FromImage(bmp);
        g.Clear(isSensitive ? ColorTranslator.FromHtml("#2d1815") : ColorTranslator.FromHtml("#1f2937"));
        using var brush = new SolidBrush(isSensitive ? ColorTranslator.FromHtml("#e74c3c") : Color.LightGray);
        using var f = UITheme.FontBold(8);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(isSensitive ? "⚠️ ẢNH BẢO VỆ\n" + text : text, f, brush, new RectangleF(0, 0, 200, 140), sf);
        return bmp;
    }

    private void RenderGrid(List<ImageDto>? images = null)
    {
        var list = images ?? _currentImages;
        dgvList.Rows.Clear();
        foreach (var img in list)
        {
            var r = dgvList.Rows.Add(
                img.MaHinhAnh,
                img.TenGoc,
                img.LoaiHinhAnh,
                $"{img.KichThuoc / 1024.0:F1} KB",
                img.ChieuRong.HasValue ? $"{img.ChieuRong}×{img.ChieuCao}" : "-",
                img.LaNhayCam ? "⚠️ Nhạy cảm" : "Công khai",
                img.NguoiTaiLen,
                img.ThoiGianTaiLen.ToString("dd/MM/yyyy HH:mm")
            );
            dgvList.Rows[r].Tag = img;
        }
    }

    private void XemChiTiet(ImageDto img)
    {
        using var f = new FrmXemChiTietAnh(img);
        f.ShowDialog(this);
    }

    private async Task XoaAnhAsync(ImageDto img)
    {
        var xacNhan = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa hình ảnh:\n\"{img.TenGoc}\" (Mã #{img.MaHinhAnh}) khỏi hệ thống?",
            "Xác nhận xóa tệp",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (xacNhan != DialogResult.Yes) return;

        try
        {
            using var db = Program.NewDb();
            var service = new ImageService(db);
            var ok = await service.XoaHinhAnhAsync(img.MaHinhAnh, AccessControl.UserId ?? 0);
            if (ok)
            {
                MessageBox.Show("Đã xóa hình ảnh thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Không thể xóa hình ảnh.", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi xóa ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
