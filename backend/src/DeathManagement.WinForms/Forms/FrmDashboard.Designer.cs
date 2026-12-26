#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmDashboard
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlSidebar = null!;
    private System.Windows.Forms.Panel pnlBrand = null!;
    private System.Windows.Forms.Panel pnlLogo = null!;
    private System.Windows.Forms.Label lblBrand = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlNavList = null!;
    private System.Windows.Forms.Panel pnlSidebarFooter = null!;
    private System.Windows.Forms.Label lblSidebarFooter = null!;
    private System.Windows.Forms.TableLayoutPanel pnlTopBar = null!;
    private System.Windows.Forms.Label lblPageTitle = null!;
    private System.Windows.Forms.FlowLayoutPanel flowUser = null!;
    private System.Windows.Forms.Button btnDangXuat = null!;
    private System.Windows.Forms.Button btnDoiMatKhau = null!;
    private System.Windows.Forms.Panel pnlUserBadge = null!;
    private System.Windows.Forms.Label lblUserName = null!;
    private System.Windows.Forms.Label lblUserRole = null!;
    private System.Windows.Forms.Label lblDateTime = null!;
    private System.Windows.Forms.Panel pnlContent = null!;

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
        pnlSidebar = new System.Windows.Forms.Panel();
        pnlBrand = new System.Windows.Forms.Panel();
        pnlLogo = new System.Windows.Forms.Panel();
        lblBrand = new System.Windows.Forms.Label();
        pnlNavList = new System.Windows.Forms.FlowLayoutPanel();
        pnlSidebarFooter = new System.Windows.Forms.Panel();
        lblSidebarFooter = new System.Windows.Forms.Label();
        pnlTopBar = new System.Windows.Forms.TableLayoutPanel();
        lblPageTitle = new System.Windows.Forms.Label();
        flowUser = new System.Windows.Forms.FlowLayoutPanel();
        btnDangXuat = new System.Windows.Forms.Button();
        btnDoiMatKhau = new System.Windows.Forms.Button();
        pnlUserBadge = new System.Windows.Forms.Panel();
        lblUserName = new System.Windows.Forms.Label();
        lblUserRole = new System.Windows.Forms.Label();
        lblDateTime = new System.Windows.Forms.Label();
        pnlContent = new System.Windows.Forms.Panel();
        pnlSidebar.SuspendLayout();
        pnlBrand.SuspendLayout();
        pnlSidebarFooter.SuspendLayout();
        pnlTopBar.SuspendLayout();
        flowUser.SuspendLayout();
        pnlUserBadge.SuspendLayout();
        SuspendLayout();

        // pnlSidebar
        pnlSidebar.BackColor = System.Drawing.Color.FromArgb(13, 39, 77);
        pnlSidebar.Controls.Add(pnlNavList);
        pnlSidebar.Controls.Add(pnlSidebarFooter);
        pnlSidebar.Controls.Add(pnlBrand);
        pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        pnlSidebar.Location = new System.Drawing.Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new System.Drawing.Size(264, 780);
        pnlSidebar.TabIndex = 0;

        pnlBrand.BackColor = System.Drawing.Color.FromArgb(13, 15, 19);
        pnlBrand.Controls.Add(pnlLogo);
        pnlBrand.Controls.Add(lblBrand);
        pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
        pnlBrand.Location = new System.Drawing.Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new System.Drawing.Size(264, 70);

        pnlLogo.BackColor = System.Drawing.Color.Transparent;
        pnlLogo.Location = new System.Drawing.Point(14, 15);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Size = new System.Drawing.Size(38, 38);

        lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblBrand.ForeColor = System.Drawing.Color.FromArgb(252, 211, 77);
        lblBrand.Location = new System.Drawing.Point(60, 15);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new System.Drawing.Size(176, 42);
        lblBrand.Text = "QLTT // CỤC CSHS\nHỒ SƠ & XÁC MINH";
        lblBrand.UseMnemonic = false;

        pnlNavList.AutoScroll = true;
        pnlNavList.BackColor = System.Drawing.Color.FromArgb(13, 39, 77);
        pnlNavList.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlNavList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        pnlNavList.Location = new System.Drawing.Point(0, 70);
        pnlNavList.Name = "pnlNavList";
        pnlNavList.Padding = new System.Windows.Forms.Padding(10, 14, 10, 14);
        pnlNavList.Size = new System.Drawing.Size(264, 674);
        pnlNavList.WrapContents = false;

        pnlSidebarFooter.BackColor = System.Drawing.Color.FromArgb(9, 28, 56);
        pnlSidebarFooter.Controls.Add(lblSidebarFooter);
        pnlSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlSidebarFooter.Location = new System.Drawing.Point(0, 744);
        pnlSidebarFooter.Name = "pnlSidebarFooter";
        pnlSidebarFooter.Size = new System.Drawing.Size(264, 36);

        lblSidebarFooter.Dock = System.Windows.Forms.DockStyle.Fill;
        lblSidebarFooter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblSidebarFooter.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblSidebarFooter.Text = "BỘ CÔNG AN • VER 2.0";
        lblSidebarFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        // pnlTopBar
        pnlTopBar.AutoSize = true;
        pnlTopBar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlTopBar.BackColor = System.Drawing.Color.White;
        pnlTopBar.ColumnCount = 2;
        pnlTopBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        pnlTopBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
        pnlTopBar.RowCount = 1;
        pnlTopBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlTopBar.Controls.Add(lblPageTitle, 0, 0);
        pnlTopBar.Controls.Add(flowUser, 1, 0);
        pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTopBar.Location = new System.Drawing.Point(264, 0);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Padding = new System.Windows.Forms.Padding(20, 8, 18, 8);
        pnlTopBar.Size = new System.Drawing.Size(1136, 64);
        pnlTopBar.TabIndex = 1;

        lblPageTitle.AutoEllipsis = true;
        lblPageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblPageTitle.Name = "lblPageTitle";
        lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblPageTitle.UseMnemonic = false;

        flowUser.AutoSize = true;
        flowUser.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        flowUser.BackColor = System.Drawing.Color.White;
        flowUser.Controls.Add(btnDangXuat);
        flowUser.Controls.Add(btnDoiMatKhau);
        flowUser.Controls.Add(pnlUserBadge);
        flowUser.Controls.Add(lblDateTime);
        flowUser.Dock = System.Windows.Forms.DockStyle.Fill;
        flowUser.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        flowUser.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        flowUser.WrapContents = true;

        btnDangXuat.AutoSize = true;
        btnDangXuat.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDangXuat.FlatAppearance.BorderSize = 0;
        btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnDangXuat.ForeColor = System.Drawing.Color.White;
        btnDangXuat.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
        btnDangXuat.MinimumSize = new System.Drawing.Size(102, 34);
        btnDangXuat.Name = "btnDangXuat";
        btnDangXuat.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        btnDangXuat.Text = "Đăng xuất";
        btnDangXuat.UseVisualStyleBackColor = false;

        btnDoiMatKhau.AutoSize = true;
        btnDoiMatKhau.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnDoiMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDoiMatKhau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnDoiMatKhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDoiMatKhau.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnDoiMatKhau.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnDoiMatKhau.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
        btnDoiMatKhau.MinimumSize = new System.Drawing.Size(118, 34);
        btnDoiMatKhau.Name = "btnDoiMatKhau";
        btnDoiMatKhau.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
        btnDoiMatKhau.Text = "Đổi mật khẩu";
        btnDoiMatKhau.UseVisualStyleBackColor = false;

        pnlUserBadge.AutoSize = true;
        pnlUserBadge.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlUserBadge.Controls.Add(lblUserName);
        pnlUserBadge.Controls.Add(lblUserRole);
        pnlUserBadge.Margin = new System.Windows.Forms.Padding(14, 0, 8, 6);
        pnlUserBadge.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);

        lblUserName.AutoSize = true;
        lblUserName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblUserName.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblUserName.Location = new System.Drawing.Point(0, 0);
        lblUserName.UseMnemonic = false;

        lblUserRole.AutoSize = true;
        lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8F);
        lblUserRole.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblUserRole.Location = new System.Drawing.Point(0, 18);
        lblUserRole.UseMnemonic = false;

        lblDateTime.AutoSize = true;
        lblDateTime.Font = new System.Drawing.Font("Consolas", 8.5F);
        lblDateTime.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblDateTime.Margin = new System.Windows.Forms.Padding(0, 9, 8, 0);
        lblDateTime.Name = "lblDateTime";

        // pnlContent
        pnlContent.AutoScroll = true;
        pnlContent.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlContent.Location = new System.Drawing.Point(264, 64);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new System.Windows.Forms.Padding(18);
        pnlContent.Size = new System.Drawing.Size(1136, 716);
        pnlContent.TabIndex = 2;

        // FrmDashboard
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1400, 780);
        Controls.Add(pnlContent);
        Controls.Add(pnlTopBar);
        Controls.Add(pnlSidebar);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1160, 680);
        Name = "FrmDashboard";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Hệ thống Quản lý Thi thể & Xác minh Danh tính";
        pnlSidebar.ResumeLayout(false);
        pnlBrand.ResumeLayout(false);
        pnlSidebarFooter.ResumeLayout(false);
        pnlTopBar.ResumeLayout(false);
        pnlTopBar.PerformLayout();
        flowUser.ResumeLayout(false);
        flowUser.PerformLayout();
        pnlUserBadge.ResumeLayout(false);
        pnlUserBadge.PerformLayout();
        ResumeLayout(false);
    }
}
