#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyNguoiDung
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Panel pnlSpacer = null!;
    private System.Windows.Forms.Panel pnlFilter = null!;
    private System.Windows.Forms.FlowLayoutPanel flpFilterLeft = null!;
    private System.Windows.Forms.Label lblTim = null!;
    private System.Windows.Forms.TextBox txtTimKiem = null!;
    private System.Windows.Forms.Label lblVT = null!;
    private System.Windows.Forms.ComboBox cboLocVaiTro = null!;
    private System.Windows.Forms.Label lblTT = null!;
    private System.Windows.Forms.ComboBox cboLocTrangThai = null!;
    private System.Windows.Forms.FlowLayoutPanel flpFilterRight = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Button btnThem = null!;
    private System.Windows.Forms.Panel pnlGridContainer = null!;
    private System.Windows.Forms.Panel pnlGridBorder = null!;
    private System.Windows.Forms.DataGridView dgvUsers = null!;
    private System.Windows.Forms.TableLayoutPanel pnlBottom = null!;
    private System.Windows.Forms.Label lblTongSo = null!;
    private System.Windows.Forms.FlowLayoutPanel flpBottomRight = null!;
    private System.Windows.Forms.Button btnSua = null!;
    private System.Windows.Forms.Button btnKhoa = null!;
    private System.Windows.Forms.Label lblQuickRole = null!;
    private System.Windows.Forms.ComboBox cboGanVaiTro = null!;
    private System.Windows.Forms.Button btnXacNhanGanRole = null!;
    private System.Windows.Forms.Button btnPhanQuyen = null!;
    private System.Windows.Forms.Button btnNhatKy = null!;
    private System.Windows.Forms.Button btnDong = null!;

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
        pnlHeader = new System.Windows.Forms.Panel();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        pnlSpacer = new System.Windows.Forms.Panel();
        pnlFilter = new System.Windows.Forms.Panel();
        flpFilterLeft = new System.Windows.Forms.FlowLayoutPanel();
        lblTim = new System.Windows.Forms.Label();
        txtTimKiem = new System.Windows.Forms.TextBox();
        lblVT = new System.Windows.Forms.Label();
        cboLocVaiTro = new System.Windows.Forms.ComboBox();
        lblTT = new System.Windows.Forms.Label();
        cboLocTrangThai = new System.Windows.Forms.ComboBox();
        flpFilterRight = new System.Windows.Forms.FlowLayoutPanel();
        btnLamMoi = new System.Windows.Forms.Button();
        btnThem = new System.Windows.Forms.Button();
        pnlGridContainer = new System.Windows.Forms.Panel();
        pnlGridBorder = new System.Windows.Forms.Panel();
        dgvUsers = new System.Windows.Forms.DataGridView();
        pnlBottom = new System.Windows.Forms.TableLayoutPanel();
        lblTongSo = new System.Windows.Forms.Label();
        flpBottomRight = new System.Windows.Forms.FlowLayoutPanel();
        btnSua = new System.Windows.Forms.Button();
        btnKhoa = new System.Windows.Forms.Button();
        lblQuickRole = new System.Windows.Forms.Label();
        cboGanVaiTro = new System.Windows.Forms.ComboBox();
        btnXacNhanGanRole = new System.Windows.Forms.Button();
        btnPhanQuyen = new System.Windows.Forms.Button();
        btnNhatKy = new System.Windows.Forms.Button();
        btnDong = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        pnlFilter.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        flpFilterRight.SuspendLayout();
        pnlGridContainer.SuspendLayout();
        pnlGridBorder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvUsers)).BeginInit();
        pnlBottom.SuspendLayout();
        flpBottomRight.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1120, 68);
        pnlHeader.TabIndex = 0;

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(24, 14);
        lblTitle.Text = "QUẢN TRỊ TÀI KHOẢN NGƯỜI DÙNG & PHÂN QUYỀN (ACCOUNT & PERMISSION)";

        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblSub.Location = new System.Drawing.Point(24, 38);
        lblSub.Text = "Quản lý danh sách người dùng, cấp quyền vai trò và kiểm soát trạng thái truy cập hệ thống";

        // pnlSpacer
        pnlSpacer.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlSpacer.Dock = System.Windows.Forms.DockStyle.Top;
        pnlSpacer.Location = new System.Drawing.Point(0, 68);
        pnlSpacer.Name = "pnlSpacer";
        pnlSpacer.Size = new System.Drawing.Size(1120, 12);
        pnlSpacer.TabIndex = 1;

        // pnlFilter
        pnlFilter.BackColor = System.Drawing.Color.White;
        pnlFilter.Controls.Add(flpFilterLeft);
        pnlFilter.Controls.Add(flpFilterRight);
        pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        pnlFilter.Location = new System.Drawing.Point(0, 80);
        pnlFilter.Name = "pnlFilter";
        pnlFilter.Size = new System.Drawing.Size(1120, 62);
        pnlFilter.TabIndex = 2;

        flpFilterLeft.AutoSize = true;
        flpFilterLeft.BackColor = System.Drawing.Color.Transparent;
        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimKiem);
        flpFilterLeft.Controls.Add(lblVT);
        flpFilterLeft.Controls.Add(cboLocVaiTro);
        flpFilterLeft.Controls.Add(lblTT);
        flpFilterLeft.Controls.Add(cboLocTrangThai);
        flpFilterLeft.Dock = System.Windows.Forms.DockStyle.Left;
        flpFilterLeft.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flpFilterLeft.Padding = new System.Windows.Forms.Padding(20, 15, 0, 0);
        flpFilterLeft.WrapContents = false;

        lblTim.AutoSize = true;
        lblTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTim.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
        lblTim.Text = "Tìm kiếm:";

        txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
        txtTimKiem.Margin = new System.Windows.Forms.Padding(0, 1, 14, 0);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Tìm theo tên đăng nhập, họ tên, email, CCCD...";
        txtTimKiem.Size = new System.Drawing.Size(240, 25);

        lblVT.AutoSize = true;
        lblVT.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblVT.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
        lblVT.Text = "Vai trò:";

        cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLocVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLocVaiTro.Margin = new System.Windows.Forms.Padding(0, 1, 14, 0);
        cboLocVaiTro.Name = "cboLocVaiTro";
        cboLocVaiTro.Size = new System.Drawing.Size(170, 24);

        lblTT.AutoSize = true;
        lblTT.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTT.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
        lblTT.Text = "Trạng thái:";

        cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLocTrangThai.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new System.Drawing.Size(125, 24);

        flpFilterRight.AutoSize = true;
        flpFilterRight.BackColor = System.Drawing.Color.Transparent;
        flpFilterRight.Controls.Add(btnLamMoi);
        flpFilterRight.Controls.Add(btnThem);
        flpFilterRight.Dock = System.Windows.Forms.DockStyle.Right;
        flpFilterRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        flpFilterRight.Padding = new System.Windows.Forms.Padding(0, 13, 20, 0);
        flpFilterRight.WrapContents = false;

        btnLamMoi.BackColor = System.Drawing.Color.White;
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new System.Drawing.Size(95, 34);
        btnLamMoi.Text = "LÀM MỚI";
        btnLamMoi.UseVisualStyleBackColor = false;

        btnThem.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnThem.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnThem.ForeColor = System.Drawing.Color.White;
        btnThem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        btnThem.Name = "btnThem";
        btnThem.Size = new System.Drawing.Size(115, 34);
        btnThem.Text = "+ THÊM MỚI";
        btnThem.UseVisualStyleBackColor = false;

        // pnlGridContainer
        pnlGridContainer.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlGridContainer.Controls.Add(pnlGridBorder);
        pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridContainer.Location = new System.Drawing.Point(0, 142);
        pnlGridContainer.Name = "pnlGridContainer";
        pnlGridContainer.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
        pnlGridContainer.Size = new System.Drawing.Size(1120, 478);
        pnlGridContainer.TabIndex = 3;

        pnlGridBorder.BackColor = System.Drawing.Color.White;
        pnlGridBorder.Controls.Add(dgvUsers);
        pnlGridBorder.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridBorder.Name = "pnlGridBorder";

        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.AllowUserToDeleteRows = false;
        dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvUsers.BackgroundColor = System.Drawing.Color.White;
        dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvUsers.MultiSelect = false;
        dgvUsers.Name = "dgvUsers";
        dgvUsers.ReadOnly = true;
        dgvUsers.RowHeadersVisible = false;
        dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlBottom
        pnlBottom.AutoSize = true;
        pnlBottom.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlBottom.BackColor = System.Drawing.Color.White;
        pnlBottom.ColumnCount = 1;
        pnlBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        pnlBottom.RowCount = 2;
        pnlBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlBottom.Controls.Add(flpBottomRight, 0, 0);
        pnlBottom.Controls.Add(lblTongSo, 0, 1);
        pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlBottom.Location = new System.Drawing.Point(0, 620);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new System.Drawing.Size(1120, 60);
        pnlBottom.TabIndex = 4;

        lblTongSo.AutoSize = true;
        lblTongSo.Dock = System.Windows.Forms.DockStyle.Fill;
        lblTongSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTongSo.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTongSo.Name = "lblTongSo";
        lblTongSo.Padding = new System.Windows.Forms.Padding(20, 4, 0, 4);

        flpBottomRight.AutoSize = true;
        flpBottomRight.BackColor = System.Drawing.Color.Transparent;
        flpBottomRight.Controls.Add(btnSua);
        flpBottomRight.Controls.Add(btnKhoa);
        flpBottomRight.Controls.Add(lblQuickRole);
        flpBottomRight.Controls.Add(cboGanVaiTro);
        flpBottomRight.Controls.Add(btnXacNhanGanRole);
        flpBottomRight.Controls.Add(btnPhanQuyen);
        flpBottomRight.Controls.Add(btnNhatKy);
        flpBottomRight.Controls.Add(btnDong);
        flpBottomRight.Dock = System.Windows.Forms.DockStyle.Fill;
        flpBottomRight.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flpBottomRight.Margin = System.Windows.Forms.Padding.Empty;
        flpBottomRight.Padding = new System.Windows.Forms.Padding(20, 10, 20, 4);
        flpBottomRight.WrapContents = true;

        btnSua.BackColor = System.Drawing.Color.White;
        btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSua.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnSua.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnSua.Name = "btnSua";
        btnSua.Size = new System.Drawing.Size(110, 32);
        btnSua.Text = "CHỈNH SỬA";
        btnSua.UseVisualStyleBackColor = false;

        btnKhoa.BackColor = System.Drawing.Color.White;
        btnKhoa.Cursor = System.Windows.Forms.Cursors.Hand;
        btnKhoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnKhoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnKhoa.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnKhoa.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnKhoa.Margin = new System.Windows.Forms.Padding(0, 0, 14, 6);
        btnKhoa.Name = "btnKhoa";
        btnKhoa.Size = new System.Drawing.Size(130, 32);
        btnKhoa.Text = "KHÓA / MỞ KHÓA";
        btnKhoa.UseVisualStyleBackColor = false;

        lblQuickRole.AutoSize = true;
        lblQuickRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblQuickRole.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblQuickRole.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
        lblQuickRole.Text = "Đổi vai trò thành:";

        cboGanVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboGanVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboGanVaiTro.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
        cboGanVaiTro.Name = "cboGanVaiTro";
        cboGanVaiTro.Size = new System.Drawing.Size(200, 24);

        btnXacNhanGanRole.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnXacNhanGanRole.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXacNhanGanRole.FlatAppearance.BorderSize = 0;
        btnXacNhanGanRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXacNhanGanRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnXacNhanGanRole.ForeColor = System.Drawing.Color.White;
        btnXacNhanGanRole.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnXacNhanGanRole.Name = "btnXacNhanGanRole";
        btnXacNhanGanRole.Size = new System.Drawing.Size(120, 32);
        btnXacNhanGanRole.Text = "GÁN VAI TRÒ";
        btnXacNhanGanRole.UseVisualStyleBackColor = false;

        btnPhanQuyen.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnPhanQuyen.Cursor = System.Windows.Forms.Cursors.Hand;
        btnPhanQuyen.FlatAppearance.BorderSize = 0;
        btnPhanQuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnPhanQuyen.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnPhanQuyen.ForeColor = System.Drawing.Color.White;
        btnPhanQuyen.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnPhanQuyen.Name = "btnPhanQuyen";
        btnPhanQuyen.Size = new System.Drawing.Size(125, 32);
        btnPhanQuyen.Text = "🛡️ Ma trận Role";
        btnPhanQuyen.UseVisualStyleBackColor = false;

        btnNhatKy.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnNhatKy.Cursor = System.Windows.Forms.Cursors.Hand;
        btnNhatKy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnNhatKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnNhatKy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnNhatKy.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnNhatKy.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnNhatKy.Name = "btnNhatKy";
        btnNhatKy.Size = new System.Drawing.Size(125, 32);
        btnNhatKy.Text = "📜 Nhật ký & ĐN";
        btnNhatKy.UseVisualStyleBackColor = false;

        btnDong.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDong.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnDong.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnDong.Name = "btnDong";
        btnDong.Size = new System.Drawing.Size(80, 32);
        btnDong.Text = "ĐÓNG";
        btnDong.UseVisualStyleBackColor = false;

        // FrmQuanLyNguoiDung
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1120, 680);
        Controls.Add(pnlGridContainer);
        Controls.Add(pnlBottom);
        Controls.Add(pnlFilter);
        Controls.Add(pnlSpacer);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "FrmQuanLyNguoiDung";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Quản lý Người dùng & Phân quyền Tài khoản";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpFilterRight.ResumeLayout(false);
        pnlGridContainer.ResumeLayout(false);
        pnlGridBorder.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvUsers)).EndInit();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        flpBottomRight.ResumeLayout(false);
        flpBottomRight.PerformLayout();
        ResumeLayout(false);
    }
}
