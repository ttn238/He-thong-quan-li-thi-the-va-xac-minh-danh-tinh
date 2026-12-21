#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmChiTietThiThe
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlTop = null!;
    private System.Windows.Forms.Label lblMaHoSo = null!;
    private System.Windows.Forms.Label lblViTri = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlTopRight = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Label lblBadgeTrangThai = null!;
    private System.Windows.Forms.Panel pnlTabs = null!;
    private System.Windows.Forms.TabControl tabMain = null!;
    private System.Windows.Forms.TabPage tabThongTinChung = null!;
    private System.Windows.Forms.TabPage tabDacDiemDoVat = null!;
    private System.Windows.Forms.TabPage tabHinhAnh = null!;
    private System.Windows.Forms.TabPage tabLuuTru = null!;
    private System.Windows.Forms.TabPage tabDoiSanh = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.Label lblThongBao = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlFlowBottom = null!;
    private System.Windows.Forms.Button btnDong = null!;
    private System.Windows.Forms.Button btnBanGiaoNhanh = null!;
    private System.Windows.Forms.Button btnGiuVuAn = null!;
    private System.Windows.Forms.Button btnXacMinhNhanh = null!;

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
        pnlTop = new Panel();
        lblMaHoSo = new Label();
        lblViTri = new Label();
        pnlTopRight = new FlowLayoutPanel();
        btnLamMoi = new Button();
        lblBadgeTrangThai = new Label();
        pnlTabs = new Panel();
        tabMain = new TabControl();
        tabThongTinChung = new TabPage();
        tabDacDiemDoVat = new TabPage();
        tabHinhAnh = new TabPage();
        tabLuuTru = new TabPage();
        tabDoiSanh = new TabPage();
        pnlBottom = new Panel();
        lblThongBao = new Label();
        pnlFlowBottom = new FlowLayoutPanel();
        btnDong = new Button();
        btnBanGiaoNhanh = new Button();
        btnGiuVuAn = new Button();
        btnXacMinhNhanh = new Button();
        pnlTop.SuspendLayout();
        pnlTopRight.SuspendLayout();
        pnlTabs.SuspendLayout();
        tabMain.SuspendLayout();
        pnlBottom.SuspendLayout();
        pnlFlowBottom.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.BackColor = Color.White;
        pnlTop.Controls.Add(lblMaHoSo);
        pnlTop.Controls.Add(lblViTri);
        pnlTop.Controls.Add(pnlTopRight);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(18, 10, 18, 10);
        pnlTop.Size = new Size(1120, 82);
        pnlTop.TabIndex = 2;
        // 
        // lblMaHoSo
        // 
        lblMaHoSo.AutoSize = true;
        lblMaHoSo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblMaHoSo.ForeColor = Color.FromArgb(15, 39, 68);
        lblMaHoSo.Location = new Point(18, 10);
        lblMaHoSo.Name = "lblMaHoSo";
        lblMaHoSo.Size = new Size(0, 28);
        lblMaHoSo.TabIndex = 0;
        // 
        // lblViTri
        // 
        lblViTri.AutoSize = true;
        lblViTri.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblViTri.ForeColor = Color.FromArgb(37, 99, 235);
        lblViTri.Location = new Point(18, 38);
        lblViTri.Name = "lblViTri";
        lblViTri.Size = new Size(0, 21);
        lblViTri.TabIndex = 1;
        // 
        // pnlTopRight
        // 
        pnlTopRight.AutoSize = true;
        pnlTopRight.Controls.Add(btnLamMoi);
        pnlTopRight.Controls.Add(lblBadgeTrangThai);
        pnlTopRight.Dock = DockStyle.Right;
        pnlTopRight.FlowDirection = FlowDirection.RightToLeft;
        pnlTopRight.Location = new Point(777, 10);
        pnlTopRight.Name = "pnlTopRight";
        pnlTopRight.Padding = new Padding(0, 8, 0, 0);
        pnlTopRight.Size = new Size(325, 48);
        pnlTopRight.TabIndex = 2;
        pnlTopRight.WrapContents = false;
        // 
        // btnLamMoi
        // 
        btnLamMoi.AutoSize = true;
        btnLamMoi.BackColor = Color.FromArgb(226, 232, 240);
        btnLamMoi.Cursor = Cursors.Hand;
        btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnLamMoi.ForeColor = Color.FromArgb(15, 39, 68);
        btnLamMoi.Location = new Point(201, 8);
        btnLamMoi.Margin = new Padding(10, 0, 0, 0);
        btnLamMoi.MinimumSize = new Size(110, 32);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Padding = new Padding(8, 2, 8, 2);
        btnLamMoi.Size = new Size(124, 36);
        btnLamMoi.TabIndex = 0;
        btnLamMoi.Text = "🔄 Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;
        // 
        // lblBadgeTrangThai
        // 
        lblBadgeTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBadgeTrangThai.Location = new Point(3, 8);
        lblBadgeTrangThai.Name = "lblBadgeTrangThai";
        lblBadgeTrangThai.Size = new Size(185, 32);
        lblBadgeTrangThai.TabIndex = 1;
        lblBadgeTrangThai.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlTabs
        // 
        pnlTabs.BackColor = Color.FromArgb(241, 245, 249);
        pnlTabs.Controls.Add(tabMain);
        pnlTabs.Dock = DockStyle.Fill;
        pnlTabs.Location = new Point(0, 68);
        pnlTabs.Name = "pnlTabs";
        pnlTabs.Padding = new Padding(12, 10, 12, 6);
        pnlTabs.Size = new Size(1120, 664);
        pnlTabs.TabIndex = 0;
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabThongTinChung);
        tabMain.Controls.Add(tabDacDiemDoVat);
        tabMain.Controls.Add(tabHinhAnh);
        tabMain.Controls.Add(tabLuuTru);
        tabMain.Controls.Add(tabDoiSanh);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        tabMain.Location = new Point(12, 10);
        tabMain.Name = "tabMain";
        tabMain.Padding = new Point(14, 6);
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1096, 648);
        tabMain.TabIndex = 0;
        // 
        // tabThongTinChung
        // 
        tabThongTinChung.BackColor = Color.FromArgb(241, 245, 249);
        tabThongTinChung.Location = new Point(4, 36);
        tabThongTinChung.Name = "tabThongTinChung";
        tabThongTinChung.Padding = new Padding(10);
        tabThongTinChung.Size = new Size(1088, 608);
        tabThongTinChung.TabIndex = 0;
        tabThongTinChung.Text = "Thông tin chung";
        // 
        // tabDacDiemDoVat
        // 
        tabDacDiemDoVat.BackColor = Color.FromArgb(241, 245, 249);
        tabDacDiemDoVat.Location = new Point(4, 36);
        tabDacDiemDoVat.Name = "tabDacDiemDoVat";
        tabDacDiemDoVat.Padding = new Padding(10);
        tabDacDiemDoVat.Size = new Size(1088, 608);
        tabDacDiemDoVat.TabIndex = 1;
        tabDacDiemDoVat.Text = "Đặc điểm & Đồ vật";
        // 
        // tabHinhAnh
        // 
        tabHinhAnh.BackColor = Color.FromArgb(241, 245, 249);
        tabHinhAnh.Location = new Point(4, 36);
        tabHinhAnh.Name = "tabHinhAnh";
        tabHinhAnh.Padding = new Padding(10);
        tabHinhAnh.Size = new Size(1088, 608);
        tabHinhAnh.TabIndex = 2;
        tabHinhAnh.Text = "Hình ảnh";
        // 
        // tabLuuTru
        // 
        tabLuuTru.BackColor = Color.FromArgb(241, 245, 249);
        tabLuuTru.Location = new Point(4, 36);
        tabLuuTru.Name = "tabLuuTru";
        tabLuuTru.Padding = new Padding(10);
        tabLuuTru.Size = new Size(1088, 608);
        tabLuuTru.TabIndex = 3;
        tabLuuTru.Text = "Lưu trữ & Lịch sử";
        // 
        // tabDoiSanh
        // 
        tabDoiSanh.BackColor = Color.FromArgb(241, 245, 249);
        tabDoiSanh.Location = new Point(4, 36);
        tabDoiSanh.Name = "tabDoiSanh";
        tabDoiSanh.Padding = new Padding(10);
        tabDoiSanh.Size = new Size(1088, 608);
        tabDoiSanh.TabIndex = 4;
        tabDoiSanh.Text = "Kết quả Đối sánh";
        // 
        // pnlBottom
        // 
        pnlBottom.BackColor = Color.White;
        pnlBottom.Controls.Add(lblThongBao);
        pnlBottom.Controls.Add(pnlFlowBottom);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Location = new Point(0, 732);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Padding = new Padding(16, 8, 16, 8);
        pnlBottom.Size = new Size(1120, 62);
        pnlBottom.TabIndex = 1;
        // 
        // lblThongBao
        // 
        lblThongBao.AutoSize = true;
        lblThongBao.Dock = DockStyle.Left;
        lblThongBao.Font = new Font("Segoe UI", 9F);
        lblThongBao.ForeColor = Color.FromArgb(100, 116, 139);
        lblThongBao.Location = new Point(16, 8);
        lblThongBao.Name = "lblThongBao";
        lblThongBao.Padding = new Padding(0, 6, 0, 0);
        lblThongBao.Size = new Size(0, 26);
        lblThongBao.TabIndex = 0;
        // 
        // pnlFlowBottom
        // 
        pnlFlowBottom.AutoSize = true;
        pnlFlowBottom.Controls.Add(btnDong);
        pnlFlowBottom.Controls.Add(btnBanGiaoNhanh);
        pnlFlowBottom.Controls.Add(btnGiuVuAn);
        pnlFlowBottom.Controls.Add(btnXacMinhNhanh);
        pnlFlowBottom.Dock = DockStyle.Right;
        pnlFlowBottom.FlowDirection = FlowDirection.RightToLeft;
        pnlFlowBottom.Location = new Point(395, 8);
        pnlFlowBottom.Name = "pnlFlowBottom";
        pnlFlowBottom.Size = new Size(709, 32);
        pnlFlowBottom.TabIndex = 1;
        pnlFlowBottom.WrapContents = false;
        // 
        // btnDong
        // 
        btnDong.BackColor = Color.FromArgb(226, 232, 240);
        btnDong.Cursor = Cursors.Hand;
        btnDong.FlatStyle = FlatStyle.Flat;
        btnDong.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDong.ForeColor = Color.FromArgb(15, 39, 68);
        btnDong.Location = new Point(609, 0);
        btnDong.Margin = new Padding(8, 0, 0, 0);
        btnDong.Name = "btnDong";
        btnDong.Size = new Size(100, 32);
        btnDong.TabIndex = 0;
        btnDong.Text = "ĐÓNG";
        btnDong.UseVisualStyleBackColor = false;
        // 
        // btnBanGiaoNhanh
        // 
        btnBanGiaoNhanh.AutoSize = true;
        btnBanGiaoNhanh.BackColor = Color.FromArgb(22, 163, 74);
        btnBanGiaoNhanh.Cursor = Cursors.Hand;
        btnBanGiaoNhanh.FlatAppearance.BorderSize = 0;
        btnBanGiaoNhanh.FlatStyle = FlatStyle.Flat;
        btnBanGiaoNhanh.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnBanGiaoNhanh.ForeColor = Color.White;
        btnBanGiaoNhanh.Location = new Point(415, 0);
        btnBanGiaoNhanh.Margin = new Padding(8, 0, 0, 0);
        btnBanGiaoNhanh.MinimumSize = new Size(150, 32);
        btnBanGiaoNhanh.Name = "btnBanGiaoNhanh";
        btnBanGiaoNhanh.Padding = new Padding(10, 0, 10, 0);
        btnBanGiaoNhanh.Size = new Size(186, 32);
        btnBanGiaoNhanh.TabIndex = 1;
        btnBanGiaoNhanh.Text = "\U0001f91d Bàn giao gia đình";
        btnBanGiaoNhanh.UseVisualStyleBackColor = false;
        // 
        // btnGiuVuAn
        // 
        btnGiuVuAn.AutoSize = true;
        btnGiuVuAn.BackColor = Color.FromArgb(212, 175, 55);
        btnGiuVuAn.Cursor = Cursors.Hand;
        btnGiuVuAn.FlatAppearance.BorderSize = 0;
        btnGiuVuAn.FlatStyle = FlatStyle.Flat;
        btnGiuVuAn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnGiuVuAn.ForeColor = Color.White;
        btnGiuVuAn.Location = new Point(217, 0);
        btnGiuVuAn.Margin = new Padding(8, 0, 0, 0);
        btnGiuVuAn.MinimumSize = new Size(155, 32);
        btnGiuVuAn.Name = "btnGiuVuAn";
        btnGiuVuAn.Padding = new Padding(10, 0, 10, 0);
        btnGiuVuAn.Size = new Size(190, 32);
        btnGiuVuAn.TabIndex = 2;
        btnGiuVuAn.Text = "⚖️ Giữ điều tra vụ án";
        btnGiuVuAn.UseVisualStyleBackColor = false;
        // 
        // btnXacMinhNhanh
        // 
        btnXacMinhNhanh.AutoSize = true;
        btnXacMinhNhanh.BackColor = Color.FromArgb(37, 99, 235);
        btnXacMinhNhanh.Cursor = Cursors.Hand;
        btnXacMinhNhanh.FlatAppearance.BorderSize = 0;
        btnXacMinhNhanh.FlatStyle = FlatStyle.Flat;
        btnXacMinhNhanh.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnXacMinhNhanh.ForeColor = Color.White;
        btnXacMinhNhanh.Location = new Point(8, 0);
        btnXacMinhNhanh.Margin = new Padding(8, 0, 0, 0);
        btnXacMinhNhanh.MinimumSize = new Size(155, 32);
        btnXacMinhNhanh.Name = "btnXacMinhNhanh";
        btnXacMinhNhanh.Padding = new Padding(10, 0, 10, 0);
        btnXacMinhNhanh.Size = new Size(201, 32);
        btnXacMinhNhanh.TabIndex = 3;
        btnXacMinhNhanh.Text = "🔍 Xác minh danh tính";
        btnXacMinhNhanh.UseVisualStyleBackColor = false;
        // 
        // FrmChiTietThiThe
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1120, 780);
        Controls.Add(pnlTabs);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(940, 660);
        Name = "FrmChiTietThiThe";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chi tiết hồ sơ thi thể";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlTopRight.ResumeLayout(false);
        pnlTopRight.PerformLayout();
        pnlTabs.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        pnlFlowBottom.ResumeLayout(false);
        pnlFlowBottom.PerformLayout();
        ResumeLayout(false);
    }
}
