#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmChiTietNguoiMatTich
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlTop = null!;
    private System.Windows.Forms.Panel pnlLeft = null!;
    private System.Windows.Forms.Label lblTieuDe = null!;
    private System.Windows.Forms.Label lblPhuDe = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlRight = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Button btnSuaDacDiem = null!;
    private System.Windows.Forms.Button btnLichSuXacMinh = null!;
    private System.Windows.Forms.Label lblBadgeTrangThai = null!;
    private System.Windows.Forms.TabControl tabMain = null!;
    private System.Windows.Forms.TabPage tabThongTin = null!;
    private System.Windows.Forms.GroupBox grpInfo = null!;
    private System.Windows.Forms.TableLayoutPanel tbl = null!;
    private System.Windows.Forms.Label lblMaHoSo = null!;
    private System.Windows.Forms.Label lblTrangThaiText = null!;
    private System.Windows.Forms.Label lblHoTen = null!;
    private System.Windows.Forms.Label lblGioiTinh = null!;
    private System.Windows.Forms.Label lblNgaySinh = null!;
    private System.Windows.Forms.Label lblThoiGianMatTich = null!;
    private System.Windows.Forms.Label lblNoiMatTich = null!;
    private System.Windows.Forms.Label lblChieuCao = null!;
    private System.Windows.Forms.GroupBox grpDacDiem = null!;
    private System.Windows.Forms.TextBox txtDacDiemNhanDang = null!;
    private System.Windows.Forms.TabPage tabNguoiThan = null!;
    private System.Windows.Forms.Label lblDemNguoiThan = null!;
    private System.Windows.Forms.DataGridView dgvNguoiThan = null!;
    private System.Windows.Forms.TabPage tabHinhAnh = null!;
    private System.Windows.Forms.SplitContainer splitAnh = null!;
    private System.Windows.Forms.Label lblDemHinhAnh = null!;
    private System.Windows.Forms.DataGridView dgvHinhAnh = null!;
    private System.Windows.Forms.GroupBox grpPreview = null!;
    private System.Windows.Forms.PictureBox picAnhPreview = null!;
    private System.Windows.Forms.Label lblAnhPreviewInfo = null!;
    private System.Windows.Forms.TabPage tabDoiSanh = null!;
    private System.Windows.Forms.Label lblDemDoiSanh = null!;
    private System.Windows.Forms.DataGridView dgvDoiSanh = null!;
    private System.Windows.Forms.Panel pnlFooter = null!;
    private System.Windows.Forms.Label lblThongBao = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new System.Windows.Forms.Panel();
        pnlLeft = new System.Windows.Forms.Panel();
        lblTieuDe = new System.Windows.Forms.Label();
        lblPhuDe = new System.Windows.Forms.Label();
        pnlRight = new System.Windows.Forms.FlowLayoutPanel();
        btnLamMoi = new System.Windows.Forms.Button();
        btnSuaDacDiem = new System.Windows.Forms.Button();
        btnLichSuXacMinh = new System.Windows.Forms.Button();
        lblBadgeTrangThai = new System.Windows.Forms.Label();
        tabMain = new System.Windows.Forms.TabControl();
        tabThongTin = new System.Windows.Forms.TabPage();
        grpInfo = new System.Windows.Forms.GroupBox();
        tbl = new System.Windows.Forms.TableLayoutPanel();
        lblMaHoSo = new System.Windows.Forms.Label();
        lblTrangThaiText = new System.Windows.Forms.Label();
        lblHoTen = new System.Windows.Forms.Label();
        lblGioiTinh = new System.Windows.Forms.Label();
        lblNgaySinh = new System.Windows.Forms.Label();
        lblThoiGianMatTich = new System.Windows.Forms.Label();
        lblNoiMatTich = new System.Windows.Forms.Label();
        lblChieuCao = new System.Windows.Forms.Label();
        grpDacDiem = new System.Windows.Forms.GroupBox();
        txtDacDiemNhanDang = new System.Windows.Forms.TextBox();
        tabNguoiThan = new System.Windows.Forms.TabPage();
        lblDemNguoiThan = new System.Windows.Forms.Label();
        dgvNguoiThan = new System.Windows.Forms.DataGridView();
        tabHinhAnh = new System.Windows.Forms.TabPage();
        splitAnh = new System.Windows.Forms.SplitContainer();
        lblDemHinhAnh = new System.Windows.Forms.Label();
        dgvHinhAnh = new System.Windows.Forms.DataGridView();
        grpPreview = new System.Windows.Forms.GroupBox();
        picAnhPreview = new System.Windows.Forms.PictureBox();
        lblAnhPreviewInfo = new System.Windows.Forms.Label();
        tabDoiSanh = new System.Windows.Forms.TabPage();
        lblDemDoiSanh = new System.Windows.Forms.Label();
        dgvDoiSanh = new System.Windows.Forms.DataGridView();
        pnlFooter = new System.Windows.Forms.Panel();
        lblThongBao = new System.Windows.Forms.Label();
        pnlTop.SuspendLayout();
        pnlLeft.SuspendLayout();
        pnlRight.SuspendLayout();
        tabMain.SuspendLayout();
        tabThongTin.SuspendLayout();
        grpInfo.SuspendLayout();
        tbl.SuspendLayout();
        grpDacDiem.SuspendLayout();
        tabNguoiThan.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvNguoiThan)).BeginInit();
        tabHinhAnh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(splitAnh)).BeginInit();
        splitAnh.Panel2.SuspendLayout();
        splitAnh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvHinhAnh)).BeginInit();
        grpPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(picAnhPreview)).BeginInit();
        tabDoiSanh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvDoiSanh)).BeginInit();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = System.Drawing.Color.White;
        pnlTop.Controls.Add(pnlLeft);
        pnlTop.Controls.Add(pnlRight);
        pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTop.Location = new System.Drawing.Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
        pnlTop.Size = new System.Drawing.Size(1184, 76);
        pnlTop.TabIndex = 0;

        pnlLeft.BackColor = System.Drawing.Color.White;
        pnlLeft.Controls.Add(lblTieuDe);
        pnlLeft.Controls.Add(lblPhuDe);
        pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;

        lblTieuDe.AutoEllipsis = true;
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTieuDe.Location = new System.Drawing.Point(0, 2);

        lblPhuDe.AutoEllipsis = true;
        lblPhuDe.AutoSize = true;
        lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblPhuDe.Location = new System.Drawing.Point(0, 32);

        pnlRight.AutoSize = true;
        pnlRight.Controls.Add(btnLamMoi);
        pnlRight.Controls.Add(btnSuaDacDiem);
        pnlRight.Controls.Add(btnLichSuXacMinh);
        pnlRight.Controls.Add(lblBadgeTrangThai);
        pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
        pnlRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        pnlRight.Padding = new System.Windows.Forms.Padding(12, 8, 0, 0);
        pnlRight.WrapContents = false;

        btnLamMoi.AutoSize = true;
        btnLamMoi.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.MinimumSize = new System.Drawing.Size(105, 30);
        btnLamMoi.Text = "🔄 Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;

        btnSuaDacDiem.AutoSize = true;
        btnSuaDacDiem.BackColor = System.Drawing.Color.FromArgb(180, 83, 9);
        btnSuaDacDiem.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSuaDacDiem.FlatAppearance.BorderSize = 0;
        btnSuaDacDiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSuaDacDiem.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnSuaDacDiem.ForeColor = System.Drawing.Color.White;
        btnSuaDacDiem.MinimumSize = new System.Drawing.Size(135, 30);
        btnSuaDacDiem.Text = "🧬 Sửa đặc điểm";
        btnSuaDacDiem.UseVisualStyleBackColor = false;

        btnLichSuXacMinh.AutoSize = true;
        btnLichSuXacMinh.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        btnLichSuXacMinh.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLichSuXacMinh.FlatAppearance.BorderSize = 0;
        btnLichSuXacMinh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLichSuXacMinh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLichSuXacMinh.ForeColor = System.Drawing.Color.White;
        btnLichSuXacMinh.MinimumSize = new System.Drawing.Size(145, 30);
        btnLichSuXacMinh.Text = "📜 Lịch sử xác minh";
        btnLichSuXacMinh.UseVisualStyleBackColor = false;

        lblBadgeTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblBadgeTrangThai.Size = new System.Drawing.Size(165, 30);
        lblBadgeTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // tabMain
        tabMain.Controls.Add(tabThongTin);
        tabMain.Controls.Add(tabNguoiThan);
        tabMain.Controls.Add(tabHinhAnh);
        tabMain.Controls.Add(tabDoiSanh);
        tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        tabMain.Location = new System.Drawing.Point(0, 76);
        tabMain.Name = "tabMain";
        tabMain.Padding = new System.Drawing.Point(14, 6);
        tabMain.Size = new System.Drawing.Size(1184, 611);
        tabMain.TabIndex = 1;

        // tabThongTin
        tabThongTin.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabThongTin.Controls.Add(grpDacDiem);
        tabThongTin.Controls.Add(grpInfo);
        tabThongTin.Padding = new System.Windows.Forms.Padding(12);
        tabThongTin.Text = "Thông tin cá nhân";

        grpInfo.BackColor = System.Drawing.Color.White;
        grpInfo.Controls.Add(tbl);
        grpInfo.Dock = System.Windows.Forms.DockStyle.Top;
        grpInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        grpInfo.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        grpInfo.Height = 290;
        grpInfo.Padding = new System.Windows.Forms.Padding(14);
        grpInfo.Text = "Thông tin hành chính và nhân trắc học";

        tbl.ColumnCount = 4;
        tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
        tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
        tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
        tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
        tbl.Dock = System.Windows.Forms.DockStyle.Fill;
        tbl.Padding = new System.Windows.Forms.Padding(6);
        tbl.RowCount = 4;
        tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));

        lblMaHoSo.Dock = System.Windows.Forms.DockStyle.Fill;
        lblMaHoSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblMaHoSo.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblMaHoSo.Text = "—";
        lblMaHoSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblTrangThaiText.Dock = System.Windows.Forms.DockStyle.Fill;
        lblTrangThaiText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblTrangThaiText.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblTrangThaiText.Text = "—";
        lblTrangThaiText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
        lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblHoTen.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblHoTen.Text = "—";
        lblHoTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
        lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblGioiTinh.Text = "—";
        lblGioiTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
        lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblNgaySinh.Text = "—";
        lblNgaySinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblThoiGianMatTich.Dock = System.Windows.Forms.DockStyle.Fill;
        lblThoiGianMatTich.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblThoiGianMatTich.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblThoiGianMatTich.Text = "—";
        lblThoiGianMatTich.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblNoiMatTich.Dock = System.Windows.Forms.DockStyle.Fill;
        lblNoiMatTich.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblNoiMatTich.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblNoiMatTich.Text = "—";
        lblNoiMatTich.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        lblChieuCao.Dock = System.Windows.Forms.DockStyle.Fill;
        lblChieuCao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblChieuCao.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblChieuCao.Text = "—";
        lblChieuCao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        grpDacDiem.BackColor = System.Drawing.Color.White;
        grpDacDiem.Controls.Add(txtDacDiemNhanDang);
        grpDacDiem.Dock = System.Windows.Forms.DockStyle.Fill;
        grpDacDiem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        grpDacDiem.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        grpDacDiem.Padding = new System.Windows.Forms.Padding(14);
        grpDacDiem.Text = "Đặc điểm nhận dạng và nhân trắc học";

        txtDacDiemNhanDang.BackColor = System.Drawing.Color.White;
        txtDacDiemNhanDang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtDacDiemNhanDang.Dock = System.Windows.Forms.DockStyle.Fill;
        txtDacDiemNhanDang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtDacDiemNhanDang.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        txtDacDiemNhanDang.Multiline = true;
        txtDacDiemNhanDang.ReadOnly = true;
        txtDacDiemNhanDang.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // tabNguoiThan
        tabNguoiThan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabNguoiThan.Padding = new System.Windows.Forms.Padding(12);
        tabNguoiThan.Text = "Người thân";

        lblDemNguoiThan.AutoSize = true;
        lblDemNguoiThan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblDemNguoiThan.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);

        dgvNguoiThan.AllowUserToAddRows = false;
        dgvNguoiThan.AllowUserToDeleteRows = false;
        dgvNguoiThan.AutoGenerateColumns = false;
        dgvNguoiThan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvNguoiThan.BackgroundColor = System.Drawing.Color.White;
        dgvNguoiThan.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvNguoiThan.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvNguoiThan.EnableHeadersVisualStyles = false;
        dgvNguoiThan.MultiSelect = false;
        dgvNguoiThan.ReadOnly = true;
        dgvNguoiThan.RowHeadersVisible = false;
        dgvNguoiThan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // tabHinhAnh
        tabHinhAnh.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabHinhAnh.Controls.Add(splitAnh);
        tabHinhAnh.Padding = new System.Windows.Forms.Padding(12);
        tabHinhAnh.Text = "Album ảnh";

        splitAnh.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        splitAnh.Dock = System.Windows.Forms.DockStyle.Fill;
        splitAnh.Orientation = System.Windows.Forms.Orientation.Vertical;
        splitAnh.Panel2.Controls.Add(grpPreview);

        lblDemHinhAnh.AutoSize = true;
        lblDemHinhAnh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblDemHinhAnh.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);

        dgvHinhAnh.AllowUserToAddRows = false;
        dgvHinhAnh.AllowUserToDeleteRows = false;
        dgvHinhAnh.AutoGenerateColumns = false;
        dgvHinhAnh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvHinhAnh.BackgroundColor = System.Drawing.Color.White;
        dgvHinhAnh.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvHinhAnh.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvHinhAnh.EnableHeadersVisualStyles = false;
        dgvHinhAnh.MultiSelect = false;
        dgvHinhAnh.ReadOnly = true;
        dgvHinhAnh.RowHeadersVisible = false;
        dgvHinhAnh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        grpPreview.BackColor = System.Drawing.Color.White;
        grpPreview.Controls.Add(picAnhPreview);
        grpPreview.Controls.Add(lblAnhPreviewInfo);
        grpPreview.Dock = System.Windows.Forms.DockStyle.Fill;
        grpPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        grpPreview.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        grpPreview.Padding = new System.Windows.Forms.Padding(8);
        grpPreview.Text = "Xem trước hình ảnh";

        picAnhPreview.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        picAnhPreview.Dock = System.Windows.Forms.DockStyle.Fill;
        picAnhPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

        lblAnhPreviewInfo.Dock = System.Windows.Forms.DockStyle.Bottom;
        lblAnhPreviewInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblAnhPreviewInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblAnhPreviewInfo.Height = 46;
        lblAnhPreviewInfo.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        lblAnhPreviewInfo.Text = "Chọn một hình ảnh ở bảng bên trái để xem trước.";

        // tabDoiSanh
        tabDoiSanh.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabDoiSanh.Padding = new System.Windows.Forms.Padding(12);
        tabDoiSanh.Text = "Lịch sử đối sánh";

        lblDemDoiSanh.AutoSize = true;
        lblDemDoiSanh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblDemDoiSanh.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);

        dgvDoiSanh.AllowUserToAddRows = false;
        dgvDoiSanh.AllowUserToDeleteRows = false;
        dgvDoiSanh.AutoGenerateColumns = false;
        dgvDoiSanh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvDoiSanh.BackgroundColor = System.Drawing.Color.White;
        dgvDoiSanh.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvDoiSanh.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvDoiSanh.EnableHeadersVisualStyles = false;
        dgvDoiSanh.MultiSelect = false;
        dgvDoiSanh.ReadOnly = true;
        dgvDoiSanh.RowHeadersVisible = false;
        dgvDoiSanh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlFooter
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(lblThongBao);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 687);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(16, 8, 16, 4);
        pnlFooter.Size = new System.Drawing.Size(1184, 34);
        pnlFooter.TabIndex = 2;

        lblThongBao.AutoSize = true;
        lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblThongBao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);

        // FrmChiTietNguoiMatTich
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1184, 721);
        Controls.Add(tabMain);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTop);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1040, 640);
        Name = "FrmChiTietNguoiMatTich";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Chi tiết hồ sơ người mất tích";
        pnlTop.ResumeLayout(false);
        pnlLeft.ResumeLayout(false);
        pnlLeft.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        tabMain.ResumeLayout(false);
        tabThongTin.ResumeLayout(false);
        grpInfo.ResumeLayout(false);
        tbl.ResumeLayout(false);
        grpDacDiem.ResumeLayout(false);
        grpDacDiem.PerformLayout();
        tabNguoiThan.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvNguoiThan)).EndInit();
        tabHinhAnh.ResumeLayout(false);
        splitAnh.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(splitAnh)).EndInit();
        splitAnh.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvHinhAnh)).EndInit();
        grpPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(picAnhPreview)).EndInit();
        tabDoiSanh.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvDoiSanh)).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ResumeLayout(false);
    }
}
