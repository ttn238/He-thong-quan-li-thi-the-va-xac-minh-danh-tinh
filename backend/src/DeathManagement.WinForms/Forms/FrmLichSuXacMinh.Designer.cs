#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmLichSuXacMinh
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.Panel pnlTopBar = null!;
    private System.Windows.Forms.FlowLayoutPanel rowFilter = null!;
    private System.Windows.Forms.Label lblMaThiThe = null!;
    private System.Windows.Forms.TextBox txtMaThiThe = null!;
    private System.Windows.Forms.Label lblMaMatTich = null!;
    private System.Windows.Forms.TextBox txtMaMatTich = null!;
    private System.Windows.Forms.Button btnTimKiem = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.FlowLayoutPanel rowStats = null!;
    private System.Windows.Forms.Label lblTongPhien = null!;
    private System.Windows.Forms.Label lblDaDuyet = null!;
    private System.Windows.Forms.Label lblChoDuyet = null!;
    private System.Windows.Forms.Label lblTuChoi = null!;
    private System.Windows.Forms.TabControl tabMain = null!;
    private System.Windows.Forms.TabPage tabPhien = null!;
    private System.Windows.Forms.SplitContainer split = null!;
    private System.Windows.Forms.DataGridView dgvPhien = null!;
    private System.Windows.Forms.GroupBox grpDetail = null!;
    private System.Windows.Forms.TextBox txtChiTietPhien = null!;
    private System.Windows.Forms.TabPage tabNhatKy = null!;
    private System.Windows.Forms.DataGridView dgvNhatKy = null!;
    private System.Windows.Forms.Panel pnlFooter = null!;
    private System.Windows.Forms.Label lblTrangThai = null!;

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
        lblHeaderTitle = new System.Windows.Forms.Label();
        lblHeaderSub = new System.Windows.Forms.Label();
        pnlTopBar = new System.Windows.Forms.Panel();
        rowFilter = new System.Windows.Forms.FlowLayoutPanel();
        lblMaThiThe = new System.Windows.Forms.Label();
        txtMaThiThe = new System.Windows.Forms.TextBox();
        lblMaMatTich = new System.Windows.Forms.Label();
        txtMaMatTich = new System.Windows.Forms.TextBox();
        btnTimKiem = new System.Windows.Forms.Button();
        btnLamMoi = new System.Windows.Forms.Button();
        rowStats = new System.Windows.Forms.FlowLayoutPanel();
        lblTongPhien = new System.Windows.Forms.Label();
        lblDaDuyet = new System.Windows.Forms.Label();
        lblChoDuyet = new System.Windows.Forms.Label();
        lblTuChoi = new System.Windows.Forms.Label();
        tabMain = new System.Windows.Forms.TabControl();
        tabPhien = new System.Windows.Forms.TabPage();
        split = new System.Windows.Forms.SplitContainer();
        dgvPhien = new System.Windows.Forms.DataGridView();
        grpDetail = new System.Windows.Forms.GroupBox();
        txtChiTietPhien = new System.Windows.Forms.TextBox();
        tabNhatKy = new System.Windows.Forms.TabPage();
        dgvNhatKy = new System.Windows.Forms.DataGridView();
        pnlFooter = new System.Windows.Forms.Panel();
        lblTrangThai = new System.Windows.Forms.Label();
        pnlHeader.SuspendLayout();
        pnlTopBar.SuspendLayout();
        rowFilter.SuspendLayout();
        rowStats.SuspendLayout();
        tabMain.SuspendLayout();
        tabPhien.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(split)).BeginInit();
        split.Panel1.SuspendLayout();
        split.Panel2.SuspendLayout();
        split.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvPhien)).BeginInit();
        grpDetail.SuspendLayout();
        tabNhatKy.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvNhatKy)).BeginInit();
        pnlFooter.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1200, 64);
        pnlHeader.TabIndex = 0;

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
        lblHeaderTitle.Text = "LỊCH SỬ XÁC MINH & PHÊ DUYỆT DANH TÍNH";
        lblHeaderTitle.UseMnemonic = false;

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(18, 36);
        lblHeaderSub.Text = "Truy vết đầy đủ các lần thẩm tra, kết luận, trình duyệt, phê duyệt/từ chối và nhật ký hệ thống";
        lblHeaderSub.UseMnemonic = false;

        // pnlTopBar
        pnlTopBar.BackColor = System.Drawing.Color.White;
        pnlTopBar.Controls.Add(rowStats);
        pnlTopBar.Controls.Add(rowFilter);
        pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTopBar.Location = new System.Drawing.Point(0, 64);
        pnlTopBar.Name = "pnlTopBar";
        pnlTopBar.Padding = new System.Windows.Forms.Padding(14, 8, 14, 6);
        pnlTopBar.Size = new System.Drawing.Size(1200, 82);
        pnlTopBar.TabIndex = 1;

        // rowFilter
        rowFilter.Controls.Add(lblMaThiThe);
        rowFilter.Controls.Add(txtMaThiThe);
        rowFilter.Controls.Add(lblMaMatTich);
        rowFilter.Controls.Add(txtMaMatTich);
        rowFilter.Controls.Add(btnTimKiem);
        rowFilter.Controls.Add(btnLamMoi);
        rowFilter.Dock = System.Windows.Forms.DockStyle.Top;
        rowFilter.Height = 34;
        rowFilter.Name = "rowFilter";
        rowFilter.WrapContents = false;

        lblMaThiThe.AutoSize = true;
        lblMaThiThe.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
        lblMaThiThe.Text = "Mã HS Thi thể:";

        txtMaThiThe.Name = "txtMaThiThe";
        txtMaThiThe.PlaceholderText = "VD: 1";
        txtMaThiThe.Size = new System.Drawing.Size(110, 23);

        lblMaMatTich.AutoSize = true;
        lblMaMatTich.Margin = new System.Windows.Forms.Padding(12, 6, 4, 0);
        lblMaMatTich.Text = "Mã HS Mất tích:";

        txtMaMatTich.Name = "txtMaMatTich";
        txtMaMatTich.PlaceholderText = "VD: 2";
        txtMaMatTich.Size = new System.Drawing.Size(110, 23);

        btnTimKiem.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTimKiem.FlatAppearance.BorderSize = 0;
        btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTimKiem.ForeColor = System.Drawing.Color.White;
        btnTimKiem.Margin = new System.Windows.Forms.Padding(8, 1, 0, 0);
        btnTimKiem.Size = new System.Drawing.Size(110, 28);
        btnTimKiem.Text = "🔍 Tìm kiếm";
        btnTimKiem.UseVisualStyleBackColor = false;

        btnLamMoi.BackColor = System.Drawing.Color.White;
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.Margin = new System.Windows.Forms.Padding(8, 1, 0, 0);
        btnLamMoi.Size = new System.Drawing.Size(96, 28);
        btnLamMoi.Text = "↻ Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;

        // rowStats
        rowStats.Controls.Add(lblTongPhien);
        rowStats.Controls.Add(lblDaDuyet);
        rowStats.Controls.Add(lblChoDuyet);
        rowStats.Controls.Add(lblTuChoi);
        rowStats.Dock = System.Windows.Forms.DockStyle.Top;
        rowStats.Height = 30;
        rowStats.Name = "rowStats";
        rowStats.WrapContents = false;

        lblTongPhien.AutoSize = true;
        lblTongPhien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTongPhien.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTongPhien.Margin = new System.Windows.Forms.Padding(0, 6, 18, 0);

        lblDaDuyet.AutoSize = true;
        lblDaDuyet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblDaDuyet.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblDaDuyet.Margin = new System.Windows.Forms.Padding(0, 6, 18, 0);

        lblChoDuyet.AutoSize = true;
        lblChoDuyet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblChoDuyet.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblChoDuyet.Margin = new System.Windows.Forms.Padding(0, 6, 18, 0);

        lblTuChoi.AutoSize = true;
        lblTuChoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTuChoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTuChoi.Margin = new System.Windows.Forms.Padding(0, 6, 18, 0);

        // tabMain
        tabMain.Controls.Add(tabPhien);
        tabMain.Controls.Add(tabNhatKy);
        tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
        tabMain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        tabMain.Location = new System.Drawing.Point(0, 146);
        tabMain.Name = "tabMain";
        tabMain.Size = new System.Drawing.Size(1200, 542);
        tabMain.TabIndex = 2;

        // tabPhien
        tabPhien.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabPhien.Controls.Add(split);
        tabPhien.Padding = new System.Windows.Forms.Padding(8);
        tabPhien.Text = "Phiên xác minh & Phê duyệt";

        // split
        split.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        split.Dock = System.Windows.Forms.DockStyle.Fill;
        split.Orientation = System.Windows.Forms.Orientation.Horizontal;
        split.Size = new System.Drawing.Size(1176, 490);
        split.SplitterDistance = 300;
        split.Panel1.Controls.Add(dgvPhien);
        split.Panel2.Controls.Add(grpDetail);

        // dgvPhien
        dgvPhien.AllowUserToAddRows = false;
        dgvPhien.AllowUserToDeleteRows = false;
        dgvPhien.AutoGenerateColumns = false;
        dgvPhien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhien.BackgroundColor = System.Drawing.Color.White;
        dgvPhien.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvPhien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPhien.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvPhien.EnableHeadersVisualStyles = false;
        dgvPhien.MultiSelect = false;
        dgvPhien.ReadOnly = true;
        dgvPhien.RowHeadersVisible = false;
        dgvPhien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // grpDetail
        grpDetail.BackColor = System.Drawing.Color.White;
        grpDetail.Controls.Add(txtChiTietPhien);
        grpDetail.Dock = System.Windows.Forms.DockStyle.Fill;
        grpDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        grpDetail.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        grpDetail.Padding = new System.Windows.Forms.Padding(10);
        grpDetail.Text = "Chi tiết nhận xét thẩm tra, bằng chứng và ý kiến phê duyệt";

        // txtChiTietPhien
        txtChiTietPhien.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        txtChiTietPhien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtChiTietPhien.Dock = System.Windows.Forms.DockStyle.Fill;
        txtChiTietPhien.Font = new System.Drawing.Font("Segoe UI", 9F);
        txtChiTietPhien.Multiline = true;
        txtChiTietPhien.ReadOnly = true;
        txtChiTietPhien.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // tabNhatKy
        tabNhatKy.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabNhatKy.Controls.Add(dgvNhatKy);
        tabNhatKy.Padding = new System.Windows.Forms.Padding(8);
        tabNhatKy.Text = "Nhật ký thao tác xác minh";

        // dgvNhatKy
        dgvNhatKy.AllowUserToAddRows = false;
        dgvNhatKy.AllowUserToDeleteRows = false;
        dgvNhatKy.AutoGenerateColumns = false;
        dgvNhatKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvNhatKy.BackgroundColor = System.Drawing.Color.White;
        dgvNhatKy.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvNhatKy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvNhatKy.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvNhatKy.EnableHeadersVisualStyles = false;
        dgvNhatKy.MultiSelect = false;
        dgvNhatKy.ReadOnly = true;
        dgvNhatKy.RowHeadersVisible = false;
        dgvNhatKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlFooter
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(lblTrangThai);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 688);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(14, 6, 14, 4);
        pnlFooter.Size = new System.Drawing.Size(1200, 32);
        pnlFooter.TabIndex = 3;

        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTrangThai.Text = "Đang chuẩn bị dữ liệu...";

        // FrmLichSuXacMinh
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1200, 720);
        Controls.Add(tabMain);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTopBar);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        MinimumSize = new System.Drawing.Size(980, 580);
        Name = "FrmLichSuXacMinh";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Lịch sử xác minh & Phê duyệt danh tính";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlTopBar.ResumeLayout(false);
        rowFilter.ResumeLayout(false);
        rowFilter.PerformLayout();
        rowStats.ResumeLayout(false);
        rowStats.PerformLayout();
        tabMain.ResumeLayout(false);
        tabPhien.ResumeLayout(false);
        split.Panel1.ResumeLayout(false);
        split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(split)).EndInit();
        split.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvPhien)).EndInit();
        grpDetail.ResumeLayout(false);
        grpDetail.PerformLayout();
        tabNhatKy.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvNhatKy)).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ResumeLayout(false);
    }
}
