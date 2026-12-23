#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyViTriLuuTru
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Panel pnlKpiOverview = null!;
    private MortuaryKpiStrip _kpiStrip = null!;
    private System.Windows.Forms.Panel pnlFilter = null!;
    private System.Windows.Forms.FlowLayoutPanel flpFilterLeft = null!;
    private System.Windows.Forms.Label lblLocKhu = null!;
    private System.Windows.Forms.ComboBox cboLocKhu = null!;
    private System.Windows.Forms.Label lblLocTu = null!;
    private System.Windows.Forms.ComboBox cboLocTu = null!;
    private System.Windows.Forms.Label lblTim = null!;
    private System.Windows.Forms.TextBox txtTimKiem = null!;
    private System.Windows.Forms.Button btnTim = null!;
    private System.Windows.Forms.FlowLayoutPanel flpFilterRight = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Button btnThem = null!;
    private System.Windows.Forms.Panel pnlZoneAlerts = null!;
    private System.Windows.Forms.Label lblAlertBanner = null!;
    private System.Windows.Forms.FlowLayoutPanel flpZoneCards = null!;
    private System.Windows.Forms.Panel pnlGridContainer = null!;
    private System.Windows.Forms.Panel pnlGridBorder = null!;
    private System.Windows.Forms.DataGridView dgvLocations = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.Label lblTongSo = null!;
    private System.Windows.Forms.FlowLayoutPanel flpActions = null!;
    private System.Windows.Forms.Button btnSua = null!;
    private System.Windows.Forms.Button btnXoa = null!;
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
        pnlKpiOverview = new System.Windows.Forms.Panel();
        _kpiStrip = new MortuaryKpiStrip();
        pnlFilter = new System.Windows.Forms.Panel();
        flpFilterLeft = new System.Windows.Forms.FlowLayoutPanel();
        lblLocKhu = new System.Windows.Forms.Label();
        cboLocKhu = new System.Windows.Forms.ComboBox();
        lblLocTu = new System.Windows.Forms.Label();
        cboLocTu = new System.Windows.Forms.ComboBox();
        lblTim = new System.Windows.Forms.Label();
        txtTimKiem = new System.Windows.Forms.TextBox();
        btnTim = new System.Windows.Forms.Button();
        flpFilterRight = new System.Windows.Forms.FlowLayoutPanel();
        btnLamMoi = new System.Windows.Forms.Button();
        btnThem = new System.Windows.Forms.Button();
        pnlZoneAlerts = new System.Windows.Forms.Panel();
        lblAlertBanner = new System.Windows.Forms.Label();
        flpZoneCards = new System.Windows.Forms.FlowLayoutPanel();
        pnlGridContainer = new System.Windows.Forms.Panel();
        pnlGridBorder = new System.Windows.Forms.Panel();
        dgvLocations = new System.Windows.Forms.DataGridView();
        pnlBottom = new System.Windows.Forms.Panel();
        lblTongSo = new System.Windows.Forms.Label();
        flpActions = new System.Windows.Forms.FlowLayoutPanel();
        btnSua = new System.Windows.Forms.Button();
        btnXoa = new System.Windows.Forms.Button();
        btnDong = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        pnlKpiOverview.SuspendLayout();
        pnlFilter.SuspendLayout();
        flpFilterLeft.SuspendLayout();
        flpFilterRight.SuspendLayout();
        pnlZoneAlerts.SuspendLayout();
        pnlGridContainer.SuspendLayout();
        pnlGridBorder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvLocations)).BeginInit();
        pnlBottom.SuspendLayout();
        flpActions.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Height = 65;

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(20, 12);
        lblTitle.Text = "QUẢN LÝ VỊ TRÍ LƯU TRỮ THI THỂ (STORAGE LOCATIONS)";

        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblSub.Location = new System.Drawing.Point(20, 36);
        lblSub.Text = "Quản trị danh mục phân cấp vật lý: Khu vực -> Tủ lưu trữ -> Ngăn chứa, Sức chứa";

        // pnlKpiOverview
        pnlKpiOverview.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlKpiOverview.Controls.Add(_kpiStrip);
        pnlKpiOverview.Dock = System.Windows.Forms.DockStyle.Top;
        pnlKpiOverview.Height = 108;
        pnlKpiOverview.Padding = new System.Windows.Forms.Padding(20, 10, 20, 6);

        _kpiStrip.Dock = System.Windows.Forms.DockStyle.Fill;

        // pnlFilter
        pnlFilter.BackColor = System.Drawing.Color.White;
        pnlFilter.Controls.Add(flpFilterRight);
        pnlFilter.Controls.Add(flpFilterLeft);
        pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        pnlFilter.AutoSize = true;
        pnlFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;

        flpFilterLeft.AutoSize = true;
        flpFilterLeft.Controls.Add(lblLocKhu);
        flpFilterLeft.Controls.Add(cboLocKhu);
        flpFilterLeft.Controls.Add(lblLocTu);
        flpFilterLeft.Controls.Add(cboLocTu);
        flpFilterLeft.Controls.Add(lblTim);
        flpFilterLeft.Controls.Add(txtTimKiem);
        flpFilterLeft.Controls.Add(btnTim);
        flpFilterLeft.Dock = System.Windows.Forms.DockStyle.Top;
        flpFilterLeft.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flpFilterLeft.Padding = new System.Windows.Forms.Padding(20, 13, 0, 0);
        flpFilterLeft.WrapContents = false;

        lblLocKhu.AutoSize = true;
        lblLocKhu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblLocKhu.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblLocKhu.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
        lblLocKhu.Text = "Khu vực:";

        cboLocKhu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLocKhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLocKhu.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
        cboLocKhu.Width = 150;

        lblLocTu.AutoSize = true;
        lblLocTu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblLocTu.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblLocTu.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
        lblLocTu.Text = "Tủ:";

        cboLocTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLocTu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLocTu.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
        cboLocTu.Width = 140;

        lblTim.AutoSize = true;
        lblTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTim.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTim.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
        lblTim.Text = "Tìm kiếm:";

        txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTimKiem.PlaceholderText = "Nhập Khu, Tủ, Ngăn...";
        txtTimKiem.Width = 230;

        btnTim.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTim.FlatAppearance.BorderSize = 0;
        btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTim.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTim.ForeColor = System.Drawing.Color.White;
        btnTim.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
        btnTim.Size = new System.Drawing.Size(55, 27);
        btnTim.Text = "TÌM";
        btnTim.UseVisualStyleBackColor = false;

        flpFilterRight.AutoSize = true;
        flpFilterRight.Controls.Add(btnLamMoi);
        flpFilterRight.Controls.Add(btnThem);
        flpFilterRight.Dock = System.Windows.Forms.DockStyle.Top;
        flpFilterRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        flpFilterRight.Padding = new System.Windows.Forms.Padding(0, 8, 20, 8);
        flpFilterRight.WrapContents = false;

        btnLamMoi.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        btnLamMoi.Size = new System.Drawing.Size(92, 34);
        btnLamMoi.Text = "LÀM MỚI";
        btnLamMoi.UseVisualStyleBackColor = false;

        btnThem.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnThem.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnThem.ForeColor = System.Drawing.Color.White;
        btnThem.Size = new System.Drawing.Size(130, 34);
        btnThem.Text = "THÊM VỊ TRÍ";
        btnThem.UseVisualStyleBackColor = false;

        // pnlZoneAlerts
        pnlZoneAlerts.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        pnlZoneAlerts.Controls.Add(flpZoneCards);
        pnlZoneAlerts.Controls.Add(lblAlertBanner);
        pnlZoneAlerts.Dock = System.Windows.Forms.DockStyle.Top;
        pnlZoneAlerts.Height = 75;

        lblAlertBanner.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
        lblAlertBanner.Dock = System.Windows.Forms.DockStyle.Top;
        lblAlertBanner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblAlertBanner.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
        lblAlertBanner.Height = 28;
        lblAlertBanner.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        lblAlertBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblAlertBanner.Visible = false;

        flpZoneCards.AutoScroll = true;
        flpZoneCards.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        flpZoneCards.Dock = System.Windows.Forms.DockStyle.Fill;
        flpZoneCards.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flpZoneCards.Padding = new System.Windows.Forms.Padding(20, 6, 20, 6);
        flpZoneCards.WrapContents = false;

        // pnlGridContainer
        pnlGridContainer.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlGridContainer.Controls.Add(pnlGridBorder);
        pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridContainer.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);

        pnlGridBorder.BackColor = System.Drawing.Color.White;
        pnlGridBorder.Controls.Add(dgvLocations);
        pnlGridBorder.Dock = System.Windows.Forms.DockStyle.Fill;

        dgvLocations.AllowUserToAddRows = false;
        dgvLocations.AllowUserToDeleteRows = false;
        dgvLocations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvLocations.BackgroundColor = System.Drawing.Color.White;
        dgvLocations.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvLocations.ColumnHeadersHeight = 38;
        dgvLocations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvLocations.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvLocations.EnableHeadersVisualStyles = false;
        dgvLocations.MultiSelect = false;
        dgvLocations.ReadOnly = true;
        dgvLocations.RowHeadersVisible = false;
        dgvLocations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlBottom
        pnlBottom.BackColor = System.Drawing.Color.White;
        pnlBottom.Controls.Add(lblTongSo);
        pnlBottom.Controls.Add(flpActions);
        pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlBottom.Height = 55;

        lblTongSo.AutoSize = true;
        lblTongSo.Dock = System.Windows.Forms.DockStyle.Left;
        lblTongSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTongSo.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTongSo.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        lblTongSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        flpActions.AutoSize = true;
        flpActions.Controls.Add(btnSua);
        flpActions.Controls.Add(btnXoa);
        flpActions.Controls.Add(btnDong);
        flpActions.Dock = System.Windows.Forms.DockStyle.Right;
        flpActions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flpActions.Padding = new System.Windows.Forms.Padding(0, 10, 20, 0);
        flpActions.WrapContents = false;

        btnSua.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSua.FlatAppearance.BorderSize = 0;
        btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSua.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnSua.ForeColor = System.Drawing.Color.White;
        btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        btnSua.Size = new System.Drawing.Size(120, 34);
        btnSua.Text = "CHỈNH SỬA";
        btnSua.UseVisualStyleBackColor = false;

        btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXoa.FlatAppearance.BorderSize = 0;
        btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXoa.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnXoa.ForeColor = System.Drawing.Color.White;
        btnXoa.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
        btnXoa.Size = new System.Drawing.Size(120, 34);
        btnXoa.Text = "XÓA VỊ TRÍ";
        btnXoa.UseVisualStyleBackColor = false;

        btnDong.BackColor = System.Drawing.Color.WhiteSmoke;
        btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDong.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnDong.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnDong.Size = new System.Drawing.Size(90, 34);
        btnDong.Text = "ĐÓNG";
        btnDong.UseVisualStyleBackColor = false;

        // FrmQuanLyViTriLuuTru
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1100, 680);
        Controls.Add(pnlGridContainer);
        Controls.Add(pnlBottom);
        Controls.Add(pnlZoneAlerts);
        Controls.Add(pnlFilter);
        Controls.Add(pnlKpiOverview);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(900, 580);
        Name = "FrmQuanLyViTriLuuTru";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Quản lý Vị trí Lưu trữ Thi thể (Khu - Tủ - Ngăn)";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlKpiOverview.ResumeLayout(false);
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        flpFilterLeft.ResumeLayout(false);
        flpFilterLeft.PerformLayout();
        flpFilterRight.ResumeLayout(false);
        pnlZoneAlerts.ResumeLayout(false);
        pnlGridContainer.ResumeLayout(false);
        pnlGridBorder.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvLocations)).EndInit();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        flpActions.ResumeLayout(false);
        ResumeLayout(false);
    }
}
