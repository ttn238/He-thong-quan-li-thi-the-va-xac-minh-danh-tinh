#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyKhoLuuTru
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlActions = null!;
    private System.Windows.Forms.Button btnQuickAssign = null!;
    private System.Windows.Forms.Button btnQuickMove = null!;
    private System.Windows.Forms.Button btnCrudLocations = null!;
    private System.Windows.Forms.Button btnRefresh = null!;
    private System.Windows.Forms.Panel pnlKpi = null!;
    private MortuaryKpiStrip _kpiStrip = null!;
    private System.Windows.Forms.Panel pnlBody = null!;
    private System.Windows.Forms.TabControl tabMain = null!;
    private System.Windows.Forms.TabPage tabGrid = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlGridTop = null!;
    private System.Windows.Forms.Label lblMapKhu = null!;
    private System.Windows.Forms.ComboBox cboMapKhu = null!;
    private System.Windows.Forms.Label lblMapTu = null!;
    private System.Windows.Forms.ComboBox cboMapTu = null!;
    private System.Windows.Forms.Label lblLegend = null!;
    private System.Windows.Forms.Panel pnlCellDetail = null!;
    private System.Windows.Forms.Panel pnlCellHeader = null!;
    private System.Windows.Forms.Label lblCellTitle = null!;
    private System.Windows.Forms.Label lblCellStatus = null!;
    private System.Windows.Forms.Label lblFullWarning = null!;
    private System.Windows.Forms.Panel pnlOccupantWrap = null!;
    private System.Windows.Forms.Label lblOcc = null!;
    private System.Windows.Forms.ListBox lstOccupants = null!;
    private System.Windows.Forms.Button btnCellAssign = null!;
    private System.Windows.Forms.Button btnCellMove = null!;
    private System.Windows.Forms.Button btnCellHistory = null!;
    private System.Windows.Forms.FlowLayoutPanel flpGridCells = null!;
    private System.Windows.Forms.TabPage tabList = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlListFilter = null!;
    private System.Windows.Forms.Label lblListKhu = null!;
    private System.Windows.Forms.ComboBox cboListKhu = null!;
    private System.Windows.Forms.Label lblListTu = null!;
    private System.Windows.Forms.ComboBox cboListTu = null!;
    private System.Windows.Forms.Label lblListTrangThai = null!;
    private System.Windows.Forms.ComboBox cboListTrangThai = null!;
    private System.Windows.Forms.TextBox txtListKeyword = null!;
    private System.Windows.Forms.Button btnListHistory = null!;
    private System.Windows.Forms.DataGridView dgvLocations = null!;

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
        pnlActions = new System.Windows.Forms.FlowLayoutPanel();
        btnQuickAssign = new System.Windows.Forms.Button();
        btnQuickMove = new System.Windows.Forms.Button();
        btnCrudLocations = new System.Windows.Forms.Button();
        btnRefresh = new System.Windows.Forms.Button();
        pnlKpi = new System.Windows.Forms.Panel();
        _kpiStrip = new MortuaryKpiStrip();
        pnlBody = new System.Windows.Forms.Panel();
        tabMain = new System.Windows.Forms.TabControl();
        tabGrid = new System.Windows.Forms.TabPage();
        pnlGridTop = new System.Windows.Forms.FlowLayoutPanel();
        lblMapKhu = new System.Windows.Forms.Label();
        cboMapKhu = new System.Windows.Forms.ComboBox();
        lblMapTu = new System.Windows.Forms.Label();
        cboMapTu = new System.Windows.Forms.ComboBox();
        lblLegend = new System.Windows.Forms.Label();
        pnlCellDetail = new System.Windows.Forms.Panel();
        pnlCellHeader = new System.Windows.Forms.Panel();
        lblCellTitle = new System.Windows.Forms.Label();
        lblCellStatus = new System.Windows.Forms.Label();
        lblFullWarning = new System.Windows.Forms.Label();
        pnlOccupantWrap = new System.Windows.Forms.Panel();
        lblOcc = new System.Windows.Forms.Label();
        lstOccupants = new System.Windows.Forms.ListBox();
        btnCellAssign = new System.Windows.Forms.Button();
        btnCellMove = new System.Windows.Forms.Button();
        btnCellHistory = new System.Windows.Forms.Button();
        flpGridCells = new System.Windows.Forms.FlowLayoutPanel();
        tabList = new System.Windows.Forms.TabPage();
        pnlListFilter = new System.Windows.Forms.FlowLayoutPanel();
        lblListKhu = new System.Windows.Forms.Label();
        cboListKhu = new System.Windows.Forms.ComboBox();
        lblListTu = new System.Windows.Forms.Label();
        cboListTu = new System.Windows.Forms.ComboBox();
        lblListTrangThai = new System.Windows.Forms.Label();
        cboListTrangThai = new System.Windows.Forms.ComboBox();
        txtListKeyword = new System.Windows.Forms.TextBox();
        btnListHistory = new System.Windows.Forms.Button();
        dgvLocations = new System.Windows.Forms.DataGridView();
        pnlHeader.SuspendLayout();
        pnlActions.SuspendLayout();
        pnlKpi.SuspendLayout();
        pnlBody.SuspendLayout();
        tabMain.SuspendLayout();
        tabGrid.SuspendLayout();
        pnlGridTop.SuspendLayout();
        pnlCellDetail.SuspendLayout();
        pnlCellHeader.SuspendLayout();
        pnlOccupantWrap.SuspendLayout();
        tabList.SuspendLayout();
        pnlListFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvLocations)).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Height = 64;
        pnlHeader.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(16, 10);
        lblTitle.Text = "QUẢN LÝ KHO LƯU TRỮ & ĐIỀU PHỐI NGĂN LẠNH";
        lblTitle.UseMnemonic = false;

        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblSub.Location = new System.Drawing.Point(16, 35);
        lblSub.Text = "Sơ đồ lưới ngăn lạnh thời gian thực, xếp/điều chuyển thi thể và theo dõi lịch sử di chuyển";

        // pnlActions
        pnlActions.AutoSize = true;
        pnlActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlActions.BackColor = System.Drawing.Color.White;
        pnlActions.Controls.Add(btnQuickAssign);
        pnlActions.Controls.Add(btnQuickMove);
        pnlActions.Controls.Add(btnCrudLocations);
        pnlActions.Controls.Add(btnRefresh);
        pnlActions.Dock = System.Windows.Forms.DockStyle.Top;
        pnlActions.Padding = new System.Windows.Forms.Padding(14, 8, 14, 2);
        pnlActions.WrapContents = true;

        btnQuickAssign.AutoSize = true;
        btnQuickAssign.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnQuickAssign.Cursor = System.Windows.Forms.Cursors.Hand;
        btnQuickAssign.FlatAppearance.BorderSize = 0;
        btnQuickAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnQuickAssign.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnQuickAssign.ForeColor = System.Drawing.Color.White;
        btnQuickAssign.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnQuickAssign.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
        btnQuickAssign.Text = "📥 Xếp thi thể vào ngăn";
        btnQuickAssign.UseVisualStyleBackColor = false;

        btnQuickMove.AutoSize = true;
        btnQuickMove.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnQuickMove.Cursor = System.Windows.Forms.Cursors.Hand;
        btnQuickMove.FlatAppearance.BorderSize = 0;
        btnQuickMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnQuickMove.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnQuickMove.ForeColor = System.Drawing.Color.White;
        btnQuickMove.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnQuickMove.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
        btnQuickMove.Text = "🔄 Điều chuyển vị trí";
        btnQuickMove.UseVisualStyleBackColor = false;

        btnCrudLocations.AutoSize = true;
        btnCrudLocations.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnCrudLocations.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCrudLocations.FlatAppearance.BorderSize = 0;
        btnCrudLocations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCrudLocations.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnCrudLocations.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnCrudLocations.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnCrudLocations.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
        btnCrudLocations.Text = "⚙️ Danh mục Khu - Tủ - Ngăn";
        btnCrudLocations.UseVisualStyleBackColor = false;

        btnRefresh.AutoSize = true;
        btnRefresh.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnRefresh.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnRefresh.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
        btnRefresh.Text = "↻ Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;

        // pnlKpi
        pnlKpi.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlKpi.Controls.Add(_kpiStrip);
        pnlKpi.Dock = System.Windows.Forms.DockStyle.Top;
        pnlKpi.Height = 108;
        pnlKpi.Padding = new System.Windows.Forms.Padding(12, 8, 12, 4);

        _kpiStrip.Dock = System.Windows.Forms.DockStyle.Fill;

        // pnlBody
        pnlBody.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlBody.Controls.Add(tabMain);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Padding = new System.Windows.Forms.Padding(12, 4, 12, 12);

        tabMain.Controls.Add(tabGrid);
        tabMain.Controls.Add(tabList);
        tabMain.Dock = System.Windows.Forms.DockStyle.Fill;

        // tabGrid
        tabGrid.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabGrid.Controls.Add(flpGridCells);
        tabGrid.Controls.Add(pnlCellDetail);
        tabGrid.Controls.Add(pnlGridTop);
        tabGrid.Padding = new System.Windows.Forms.Padding(8);
        tabGrid.Text = "Sơ đồ lưới ngăn lạnh (Grid Map)";

        pnlGridTop.BackColor = System.Drawing.Color.White;
        pnlGridTop.Controls.Add(lblMapKhu);
        pnlGridTop.Controls.Add(cboMapKhu);
        pnlGridTop.Controls.Add(lblMapTu);
        pnlGridTop.Controls.Add(cboMapTu);
        pnlGridTop.Controls.Add(lblLegend);
        var lblLegendPartial = new System.Windows.Forms.Label
        {
            AutoSize = true,
            BackColor = System.Drawing.Color.FromArgb(254, 243, 199),
            Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold),
            ForeColor = System.Drawing.Color.FromArgb(180, 83, 9),
            Margin = new System.Windows.Forms.Padding(8, 3, 0, 0),
            Padding = new System.Windows.Forms.Padding(6, 2, 6, 2),
            Text = "● Đang chứa một phần"
        };
        var lblLegendFull = new System.Windows.Forms.Label
        {
            AutoSize = true,
            BackColor = System.Drawing.Color.FromArgb(254, 226, 226),
            Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold),
            ForeColor = System.Drawing.Color.FromArgb(185, 28, 28),
            Margin = new System.Windows.Forms.Padding(8, 3, 0, 0),
            Padding = new System.Windows.Forms.Padding(6, 2, 6, 2),
            Text = "● Đã đầy"
        };
        pnlGridTop.Controls.Add(lblLegendPartial);
        pnlGridTop.Controls.Add(lblLegendFull);
        pnlGridTop.Dock = System.Windows.Forms.DockStyle.Top;
        pnlGridTop.Height = 44;
        pnlGridTop.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
        pnlGridTop.WrapContents = false;

        lblMapKhu.AutoSize = true;
        lblMapKhu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblMapKhu.Margin = new System.Windows.Forms.Padding(0, 5, 6, 0);
        lblMapKhu.Text = "Khu:";

        cboMapKhu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboMapKhu.Width = 140;

        lblMapTu.AutoSize = true;
        lblMapTu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblMapTu.Margin = new System.Windows.Forms.Padding(12, 5, 6, 0);
        lblMapTu.Text = "Tủ:";

        cboMapTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboMapTu.Width = 140;

        lblLegend.AutoSize = true;
        lblLegend.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
        lblLegend.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblLegend.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
        lblLegend.Margin = new System.Windows.Forms.Padding(16, 3, 0, 0);
        lblLegend.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        lblLegend.Text = "● Trống";

        pnlCellDetail.BackColor = System.Drawing.Color.White;
        pnlCellDetail.Controls.Add(pnlOccupantWrap);
        pnlCellDetail.Controls.Add(lblFullWarning);
        pnlCellDetail.Controls.Add(pnlCellHeader);
        var cellActions = new System.Windows.Forms.TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            Dock = System.Windows.Forms.DockStyle.Bottom
        };
        cellActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        cellActions.Controls.Add(btnCellHistory, 0, 0);
        cellActions.Controls.Add(btnCellMove, 0, 1);
        cellActions.Controls.Add(btnCellAssign, 0, 2);
        pnlCellDetail.Controls.Add(cellActions);
        pnlCellDetail.Dock = System.Windows.Forms.DockStyle.Right;
        pnlCellDetail.Padding = new System.Windows.Forms.Padding(14);
        pnlCellDetail.Width = 340;

        pnlCellHeader.Controls.Add(lblCellTitle);
        pnlCellHeader.Controls.Add(lblCellStatus);
        pnlCellHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlCellHeader.Height = 52;

        lblCellTitle.AutoSize = true;
        lblCellTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        lblCellTitle.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblCellTitle.Location = new System.Drawing.Point(0, 2);

        lblCellStatus.AutoSize = true;
        lblCellStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCellStatus.Location = new System.Drawing.Point(0, 26);

        lblFullWarning.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
        lblFullWarning.Dock = System.Windows.Forms.DockStyle.Top;
        lblFullWarning.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblFullWarning.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
        lblFullWarning.Height = 46;
        lblFullWarning.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
        lblFullWarning.Visible = false;

        pnlOccupantWrap.Controls.Add(lstOccupants);
        pnlOccupantWrap.Controls.Add(lblOcc);
        pnlOccupantWrap.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlOccupantWrap.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);

        lblOcc.Dock = System.Windows.Forms.DockStyle.Top;
        lblOcc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblOcc.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblOcc.Height = 22;
        lblOcc.Text = "Thi thể đang lưu giữ trong ngăn:";

        lstOccupants.Dock = System.Windows.Forms.DockStyle.Fill;
        lstOccupants.Font = new System.Drawing.Font("Segoe UI", 9F);

        btnCellAssign.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnCellAssign.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCellAssign.Dock = System.Windows.Forms.DockStyle.Fill;
        btnCellAssign.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
        btnCellAssign.FlatAppearance.BorderSize = 0;
        btnCellAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCellAssign.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnCellAssign.ForeColor = System.Drawing.Color.White;
        btnCellAssign.Height = 34;
        btnCellAssign.Text = "📥 Xếp thi thể vào ngăn này";
        btnCellAssign.UseVisualStyleBackColor = false;

        btnCellMove.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnCellMove.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCellMove.Dock = System.Windows.Forms.DockStyle.Fill;
        btnCellMove.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
        btnCellMove.FlatAppearance.BorderSize = 0;
        btnCellMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCellMove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnCellMove.ForeColor = System.Drawing.Color.White;
        btnCellMove.Height = 34;
        btnCellMove.Text = "🔄 Điều chuyển hồ sơ đang chọn";
        btnCellMove.UseVisualStyleBackColor = false;

        btnCellHistory.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnCellHistory.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCellHistory.Dock = System.Windows.Forms.DockStyle.Fill;
        btnCellHistory.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
        btnCellHistory.FlatAppearance.BorderSize = 0;
        btnCellHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCellHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnCellHistory.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnCellHistory.Height = 34;
        btnCellHistory.Text = "📜 Lịch sử di chuyển ngăn";
        btnCellHistory.UseVisualStyleBackColor = false;

        flpGridCells.AutoScroll = true;
        flpGridCells.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        flpGridCells.Dock = System.Windows.Forms.DockStyle.Fill;
        flpGridCells.Padding = new System.Windows.Forms.Padding(10);

        // tabList
        tabList.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabList.Controls.Add(dgvLocations);
        tabList.Controls.Add(pnlListFilter);
        tabList.Padding = new System.Windows.Forms.Padding(8);
        tabList.Text = "Danh sách vị trí & Lọc chi tiết";

        pnlListFilter.BackColor = System.Drawing.Color.White;
        pnlListFilter.Controls.Add(lblListKhu);
        pnlListFilter.Controls.Add(cboListKhu);
        pnlListFilter.Controls.Add(lblListTu);
        pnlListFilter.Controls.Add(cboListTu);
        pnlListFilter.Controls.Add(lblListTrangThai);
        pnlListFilter.Controls.Add(cboListTrangThai);
        pnlListFilter.Controls.Add(txtListKeyword);
        pnlListFilter.Controls.Add(btnListHistory);
        pnlListFilter.Dock = System.Windows.Forms.DockStyle.Top;
        pnlListFilter.Height = 46;
        pnlListFilter.Padding = new System.Windows.Forms.Padding(10, 9, 10, 6);
        pnlListFilter.WrapContents = true;
        pnlListFilter.AutoSize = true;

        lblListKhu.AutoSize = true;
        lblListKhu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblListKhu.Margin = new System.Windows.Forms.Padding(0, 5, 4, 0);
        lblListKhu.Text = "Khu:";

        cboListKhu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboListKhu.Width = 140;

        lblListTu.AutoSize = true;
        lblListTu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblListTu.Margin = new System.Windows.Forms.Padding(10, 5, 4, 0);
        lblListTu.Text = "Tủ:";

        cboListTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboListTu.Width = 140;

        lblListTrangThai.AutoSize = true;
        lblListTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblListTrangThai.Margin = new System.Windows.Forms.Padding(10, 5, 4, 0);
        lblListTrangThai.Text = "Trạng thái:";

        cboListTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboListTrangThai.Width = 150;

        txtListKeyword.PlaceholderText = "Tìm Khu, Tủ, Ngăn...";
        txtListKeyword.Width = 180;

        btnListHistory.AutoSize = true;
        btnListHistory.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnListHistory.Cursor = System.Windows.Forms.Cursors.Hand;
        btnListHistory.FlatAppearance.BorderSize = 0;
        btnListHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnListHistory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnListHistory.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnListHistory.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
        btnListHistory.Text = "📜 Xem lịch sử hồ sơ";
        btnListHistory.UseVisualStyleBackColor = false;

        dgvLocations.AllowUserToAddRows = false;
        dgvLocations.AllowUserToDeleteRows = false;
        dgvLocations.AutoGenerateColumns = false;
        dgvLocations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvLocations.BackgroundColor = System.Drawing.Color.White;
        dgvLocations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        dgvLocations.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvLocations.MultiSelect = false;
        dgvLocations.ReadOnly = true;
        dgvLocations.RowHeadersVisible = false;
        dgvLocations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // FrmQuanLyKhoLuuTru
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1180, 740);
        Controls.Add(pnlBody);
        Controls.Add(pnlKpi);
        Controls.Add(pnlActions);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(960, 620);
        Name = "FrmQuanLyKhoLuuTru";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Quản lý Kho lưu trữ & Điều phối Ngăn lạnh";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlActions.ResumeLayout(false);
        pnlActions.PerformLayout();
        pnlKpi.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        tabMain.ResumeLayout(false);
        tabGrid.ResumeLayout(false);
        pnlGridTop.ResumeLayout(false);
        pnlGridTop.PerformLayout();
        pnlCellDetail.ResumeLayout(false);
        pnlCellHeader.ResumeLayout(false);
        pnlCellHeader.PerformLayout();
        pnlOccupantWrap.ResumeLayout(false);
        tabList.ResumeLayout(false);
        pnlListFilter.ResumeLayout(false);
        pnlListFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvLocations)).EndInit();
        ResumeLayout(false);
    }
}
