#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmBanGiaoThiThe
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel header = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.TabControl _tabs = null!;
    private System.Windows.Forms.TabPage tabEligible = null!;
    private System.Windows.Forms.Panel toolbarEligible = null!;
    private System.Windows.Forms.Label lblHintEligible = null!;
    private System.Windows.Forms.Button btnReloadEligible = null!;
    private System.Windows.Forms.DataGridView _dgvEligible = null!;
    private System.Windows.Forms.Panel actionCard = null!;
    private System.Windows.Forms.Label _lblSelectedCase = null!;
    private System.Windows.Forms.Label lblRel = null!;
    private System.Windows.Forms.ComboBox _cboRelative = null!;
    private System.Windows.Forms.Label lblLoc = null!;
    private System.Windows.Forms.TextBox _txtDiaDiem = null!;
    private System.Windows.Forms.Button _btnCreateHandover = null!;
    private System.Windows.Forms.TabPage tabHandovers = null!;
    private System.Windows.Forms.Panel filterBar = null!;
    private System.Windows.Forms.Label lblSearch = null!;
    private System.Windows.Forms.TextBox _txtKeyword = null!;
    private System.Windows.Forms.Label lblStatusFilter = null!;
    private System.Windows.Forms.ComboBox _cboStatusFilter = null!;
    private System.Windows.Forms.Button btnFilterHandover = null!;
    private System.Windows.Forms.Button btnRefreshHandover = null!;
    private System.Windows.Forms.DataGridView _dgvHandovers = null!;
    private System.Windows.Forms.Panel workflowPanel = null!;
    private System.Windows.Forms.Label _lblSelectedHandover = null!;
    private System.Windows.Forms.FlowLayoutPanel flowSteps = null!;
    private System.Windows.Forms.Button _btnStepInspect = null!;
    private System.Windows.Forms.Button _btnStepDeliver = null!;
    private System.Windows.Forms.Button _btnStepConfirm = null!;
    private System.Windows.Forms.Button _btnCloseBody = null!;
    private System.Windows.Forms.Button _btnStepCancel = null!;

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
        header = new Panel();
        lblHeaderTitle = new Label();
        lblHeaderSub = new Label();
        _tabs = new TabControl();
        tabEligible = new TabPage();
        _dgvEligible = new DataGridView();
        actionCard = new Panel();
        _lblSelectedCase = new Label();
        lblRel = new Label();
        _cboRelative = new ComboBox();
        lblLoc = new Label();
        _txtDiaDiem = new TextBox();
        _btnCreateHandover = new Button();
        toolbarEligible = new Panel();
        lblHintEligible = new Label();
        btnReloadEligible = new Button();
        tabHandovers = new TabPage();
        _dgvHandovers = new DataGridView();
        workflowPanel = new Panel();
        flowSteps = new FlowLayoutPanel();
        _btnStepInspect = new Button();
        _btnStepDeliver = new Button();
        _btnStepConfirm = new Button();
        _btnCloseBody = new Button();
        _btnStepCancel = new Button();
        _lblSelectedHandover = new Label();
        filterBar = new Panel();
        lblSearch = new Label();
        _txtKeyword = new TextBox();
        lblStatusFilter = new Label();
        _cboStatusFilter = new ComboBox();
        btnFilterHandover = new Button();
        btnRefreshHandover = new Button();
        header.SuspendLayout();
        _tabs.SuspendLayout();
        tabEligible.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvEligible).BeginInit();
        actionCard.SuspendLayout();
        toolbarEligible.SuspendLayout();
        tabHandovers.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvHandovers).BeginInit();
        workflowPanel.SuspendLayout();
        flowSteps.SuspendLayout();
        filterBar.SuspendLayout();
        SuspendLayout();
        // 
        // header
        // 
        header.BackColor = Color.FromArgb(15, 39, 68);
        header.Controls.Add(lblHeaderTitle);
        header.Controls.Add(lblHeaderSub);
        header.Dock = DockStyle.Top;
        header.Location = new Point(0, 0);
        header.Name = "header";
        header.Padding = new Padding(18, 12, 18, 10);
        header.Size = new Size(1120, 76);
        header.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.Dock = DockStyle.Top;
        lblHeaderTitle.Font = new Font("Consolas", 12F, FontStyle.Bold);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(18, 12);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(1084, 26);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "QUẢN LÝ BÀN GIAO THI THỂ & ĐÓNG HỒ SƠ";
        lblHeaderTitle.UseMnemonic = false;
        // 
        // lblHeaderSub
        // 
        lblHeaderSub.Dock = DockStyle.Bottom;
        lblHeaderSub.Font = new Font("Segoe UI", 8.75F);
        lblHeaderSub.ForeColor = Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new Point(18, 44);
        lblHeaderSub.Name = "lblHeaderSub";
        lblHeaderSub.Size = new Size(1084, 22);
        lblHeaderSub.TabIndex = 1;
        lblHeaderSub.Text = "Quy trình chuẩn: Cặp đã duyệt -> Lập biên bản -> Kiểm tra -> Giao thi thể -> Xác nhận hoàn tất -> Đóng hồ sơ";
        lblHeaderSub.UseMnemonic = false;
        // 
        // _tabs
        // 
        _tabs.Controls.Add(tabEligible);
        _tabs.Controls.Add(tabHandovers);
        _tabs.Dock = DockStyle.Fill;
        _tabs.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _tabs.Location = new Point(0, 76);
        _tabs.Name = "_tabs";
        _tabs.Padding = new Point(14, 6);
        _tabs.SelectedIndex = 0;
        _tabs.Size = new Size(1120, 624);
        _tabs.TabIndex = 1;
        // 
        // tabEligible
        // 
        tabEligible.BackColor = Color.FromArgb(241, 245, 249);
        tabEligible.Controls.Add(_dgvEligible);
        tabEligible.Controls.Add(actionCard);
        tabEligible.Controls.Add(toolbarEligible);
        tabEligible.Location = new Point(4, 36);
        tabEligible.Name = "tabEligible";
        tabEligible.Padding = new Padding(12);
        tabEligible.Size = new Size(1112, 584);
        tabEligible.TabIndex = 0;
        tabEligible.Text = "1. Cặp đã duyệt xác minh (Lập biên bản)";
        // 
        // _dgvEligible
        // 
        _dgvEligible.AllowUserToAddRows = false;
        _dgvEligible.AllowUserToDeleteRows = false;
        _dgvEligible.BackgroundColor = Color.White;
        _dgvEligible.ColumnHeadersHeight = 29;
        _dgvEligible.Dock = DockStyle.Fill;
        _dgvEligible.EnableHeadersVisualStyles = false;
        _dgvEligible.Location = new Point(12, 56);
        _dgvEligible.MultiSelect = false;
        _dgvEligible.Name = "_dgvEligible";
        _dgvEligible.ReadOnly = true;
        _dgvEligible.RowHeadersVisible = false;
        _dgvEligible.RowHeadersWidth = 51;
        _dgvEligible.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvEligible.Size = new Size(1088, 371);
        _dgvEligible.TabIndex = 0;
        // 
        // actionCard
        // 
        actionCard.AutoScroll = true;
        actionCard.BackColor = Color.White;
        actionCard.Controls.Add(_lblSelectedCase);
        actionCard.Controls.Add(lblRel);
        actionCard.Controls.Add(_cboRelative);
        actionCard.Controls.Add(lblLoc);
        actionCard.Controls.Add(_txtDiaDiem);
        actionCard.Controls.Add(_btnCreateHandover);
        actionCard.Dock = DockStyle.Bottom;
        actionCard.Location = new Point(12, 427);
        actionCard.Name = "actionCard";
        actionCard.Padding = new Padding(14, 12, 14, 12);
        actionCard.Size = new Size(1088, 145);
        actionCard.TabIndex = 1;
        // 
        // _lblSelectedCase
        // 
        _lblSelectedCase.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblSelectedCase.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblSelectedCase.ForeColor = Color.FromArgb(15, 39, 68);
        _lblSelectedCase.Location = new Point(14, 10);
        _lblSelectedCase.Name = "_lblSelectedCase";
        _lblSelectedCase.Size = new Size(1808, 22);
        _lblSelectedCase.TabIndex = 0;
        _lblSelectedCase.Text = "Chưa chọn cặp xác minh nào.";
        _lblSelectedCase.UseMnemonic = false;
        // 
        // lblRel
        // 
        lblRel.Font = new Font("Segoe UI", 9F);
        lblRel.ForeColor = Color.FromArgb(15, 23, 42);
        lblRel.Location = new Point(14, 42);
        lblRel.Name = "lblRel";
        lblRel.Size = new Size(165, 22);
        lblRel.TabIndex = 1;
        lblRel.Text = "Thân nhân nhận thi thể:";
        lblRel.UseMnemonic = false;
        // 
        // _cboRelative
        // 
        _cboRelative.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRelative.Font = new Font("Segoe UI", 9F);
        _cboRelative.Location = new Point(182, 39);
        _cboRelative.Name = "_cboRelative";
        _cboRelative.Size = new Size(380, 28);
        _cboRelative.TabIndex = 2;
        // 
        // lblLoc
        // 
        lblLoc.Font = new Font("Segoe UI", 9F);
        lblLoc.ForeColor = Color.FromArgb(15, 23, 42);
        lblLoc.Location = new Point(14, 76);
        lblLoc.Name = "lblLoc";
        lblLoc.Size = new Size(165, 22);
        lblLoc.TabIndex = 3;
        lblLoc.Text = "Địa điểm bàn giao:";
        lblLoc.UseMnemonic = false;
        // 
        // _txtDiaDiem
        // 
        _txtDiaDiem.Font = new Font("Segoe UI", 9F);
        _txtDiaDiem.Location = new Point(182, 73);
        _txtDiaDiem.Name = "_txtDiaDiem";
        _txtDiaDiem.Size = new Size(380, 27);
        _txtDiaDiem.TabIndex = 4;
        _txtDiaDiem.Text = "Nhà xác Trung tâm";
        // 
        // _btnCreateHandover
        // 
        _btnCreateHandover.BackColor = Color.FromArgb(15, 39, 68);
        _btnCreateHandover.Cursor = Cursors.Hand;
        _btnCreateHandover.FlatAppearance.BorderSize = 0;
        _btnCreateHandover.FlatStyle = FlatStyle.Flat;
        _btnCreateHandover.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _btnCreateHandover.ForeColor = Color.White;
        _btnCreateHandover.Location = new Point(580, 56);
        _btnCreateHandover.Name = "_btnCreateHandover";
        _btnCreateHandover.Size = new Size(220, 36);
        _btnCreateHandover.TabIndex = 5;
        _btnCreateHandover.Text = "📋 Lập biên bản bàn giao";
        _btnCreateHandover.UseVisualStyleBackColor = false;
        // 
        // toolbarEligible
        // 
        toolbarEligible.BackColor = Color.White;
        toolbarEligible.Controls.Add(lblHintEligible);
        toolbarEligible.Controls.Add(btnReloadEligible);
        toolbarEligible.Dock = DockStyle.Top;
        toolbarEligible.Location = new Point(12, 12);
        toolbarEligible.Name = "toolbarEligible";
        toolbarEligible.Padding = new Padding(10, 8, 10, 8);
        toolbarEligible.Size = new Size(1088, 44);
        toolbarEligible.TabIndex = 2;
        // 
        // lblHintEligible
        // 
        lblHintEligible.AutoSize = true;
        lblHintEligible.Dock = DockStyle.Left;
        lblHintEligible.Font = new Font("Consolas", 9F, FontStyle.Bold);
        lblHintEligible.ForeColor = Color.FromArgb(15, 39, 68);
        lblHintEligible.Location = new Point(10, 8);
        lblHintEligible.Name = "lblHintEligible";
        lblHintEligible.Size = new Size(432, 18);
        lblHintEligible.TabIndex = 0;
        lblHintEligible.Text = "DANH SÁCH CẶP ĐÃ PHÊ DUYỆT XÁC MINH SẴN SÀNG BÀN GIAO";
        lblHintEligible.TextAlign = ContentAlignment.MiddleLeft;
        lblHintEligible.UseMnemonic = false;
        // 
        // btnReloadEligible
        // 
        btnReloadEligible.BackColor = Color.FromArgb(226, 232, 240);
        btnReloadEligible.Cursor = Cursors.Hand;
        btnReloadEligible.Dock = DockStyle.Right;
        btnReloadEligible.FlatAppearance.BorderSize = 0;
        btnReloadEligible.FlatStyle = FlatStyle.Flat;
        btnReloadEligible.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnReloadEligible.ForeColor = Color.FromArgb(15, 39, 68);
        btnReloadEligible.Location = new Point(968, 8);
        btnReloadEligible.Name = "btnReloadEligible";
        btnReloadEligible.Size = new Size(110, 28);
        btnReloadEligible.TabIndex = 1;
        btnReloadEligible.Text = "↻ Làm mới";
        btnReloadEligible.UseVisualStyleBackColor = false;
        // 
        // tabHandovers
        // 
        tabHandovers.BackColor = Color.FromArgb(241, 245, 249);
        tabHandovers.Controls.Add(_dgvHandovers);
        tabHandovers.Controls.Add(workflowPanel);
        tabHandovers.Controls.Add(filterBar);
        tabHandovers.Location = new Point(4, 36);
        tabHandovers.Name = "tabHandovers";
        tabHandovers.Padding = new Padding(12);
        tabHandovers.Size = new Size(1112, 584);
        tabHandovers.TabIndex = 1;
        tabHandovers.Text = "2. Danh sách bàn giao & Chuyển bước";
        // 
        // _dgvHandovers
        // 
        _dgvHandovers.AllowUserToAddRows = false;
        _dgvHandovers.AllowUserToDeleteRows = false;
        _dgvHandovers.BackgroundColor = Color.White;
        _dgvHandovers.ColumnHeadersHeight = 29;
        _dgvHandovers.Dock = DockStyle.Fill;
        _dgvHandovers.EnableHeadersVisualStyles = false;
        _dgvHandovers.Location = new Point(12, 60);
        _dgvHandovers.MultiSelect = false;
        _dgvHandovers.Name = "_dgvHandovers";
        _dgvHandovers.ReadOnly = true;
        _dgvHandovers.RowHeadersVisible = false;
        _dgvHandovers.RowHeadersWidth = 51;
        _dgvHandovers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvHandovers.Size = new Size(1088, 390);
        _dgvHandovers.TabIndex = 0;
        // 
        // workflowPanel
        // 
        workflowPanel.BackColor = Color.White;
        workflowPanel.Controls.Add(flowSteps);
        workflowPanel.Controls.Add(_lblSelectedHandover);
        workflowPanel.Dock = DockStyle.Bottom;
        workflowPanel.Location = new Point(12, 450);
        workflowPanel.Name = "workflowPanel";
        workflowPanel.Padding = new Padding(12, 8, 12, 8);
        workflowPanel.Size = new Size(1088, 122);
        workflowPanel.TabIndex = 1;
        // 
        // flowSteps
        // 
        flowSteps.AutoScroll = true;
        flowSteps.BackColor = Color.Transparent;
        flowSteps.Controls.Add(_btnStepInspect);
        flowSteps.Controls.Add(_btnStepDeliver);
        flowSteps.Controls.Add(_btnStepConfirm);
        flowSteps.Controls.Add(_btnCloseBody);
        flowSteps.Controls.Add(_btnStepCancel);
        flowSteps.Dock = DockStyle.Fill;
        flowSteps.Location = new Point(12, 32);
        flowSteps.Name = "flowSteps";
        flowSteps.Padding = new Padding(0, 4, 0, 0);
        flowSteps.Size = new Size(1064, 82);
        flowSteps.TabIndex = 0;
        // 
        // _btnStepInspect
        // 
        _btnStepInspect.BackColor = Color.FromArgb(15, 39, 68);
        _btnStepInspect.Cursor = Cursors.Hand;
        _btnStepInspect.FlatAppearance.BorderSize = 0;
        _btnStepInspect.FlatStyle = FlatStyle.Flat;
        _btnStepInspect.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _btnStepInspect.ForeColor = Color.White;
        _btnStepInspect.Location = new Point(3, 7);
        _btnStepInspect.Name = "_btnStepInspect";
        _btnStepInspect.Size = new Size(175, 34);
        _btnStepInspect.TabIndex = 0;
        _btnStepInspect.Text = "1. Kiểm tra hồ sơ";
        _btnStepInspect.UseVisualStyleBackColor = false;
        // 
        // _btnStepDeliver
        // 
        _btnStepDeliver.BackColor = Color.FromArgb(15, 39, 68);
        _btnStepDeliver.Cursor = Cursors.Hand;
        _btnStepDeliver.FlatAppearance.BorderSize = 0;
        _btnStepDeliver.FlatStyle = FlatStyle.Flat;
        _btnStepDeliver.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _btnStepDeliver.ForeColor = Color.White;
        _btnStepDeliver.Location = new Point(184, 7);
        _btnStepDeliver.Name = "_btnStepDeliver";
        _btnStepDeliver.Size = new Size(175, 34);
        _btnStepDeliver.TabIndex = 1;
        _btnStepDeliver.Text = "2. Giao thi thể";
        _btnStepDeliver.UseVisualStyleBackColor = false;
        // 
        // _btnStepConfirm
        // 
        _btnStepConfirm.BackColor = Color.FromArgb(30, 142, 90);
        _btnStepConfirm.Cursor = Cursors.Hand;
        _btnStepConfirm.FlatAppearance.BorderSize = 0;
        _btnStepConfirm.FlatStyle = FlatStyle.Flat;
        _btnStepConfirm.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _btnStepConfirm.ForeColor = Color.White;
        _btnStepConfirm.Location = new Point(365, 7);
        _btnStepConfirm.Name = "_btnStepConfirm";
        _btnStepConfirm.Size = new Size(175, 34);
        _btnStepConfirm.TabIndex = 2;
        _btnStepConfirm.Text = "3. Xác nhận hoàn tất";
        _btnStepConfirm.UseVisualStyleBackColor = false;
        // 
        // _btnCloseBody
        // 
        _btnCloseBody.BackColor = Color.FromArgb(250, 204, 21);
        _btnCloseBody.Cursor = Cursors.Hand;
        _btnCloseBody.FlatAppearance.BorderSize = 0;
        _btnCloseBody.FlatStyle = FlatStyle.Flat;
        _btnCloseBody.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _btnCloseBody.ForeColor = Color.FromArgb(15, 39, 68);
        _btnCloseBody.Location = new Point(546, 7);
        _btnCloseBody.Name = "_btnCloseBody";
        _btnCloseBody.Size = new Size(175, 34);
        _btnCloseBody.TabIndex = 3;
        _btnCloseBody.Text = "4. Đóng hồ sơ thi thể";
        _btnCloseBody.UseVisualStyleBackColor = false;
        // 
        // _btnStepCancel
        // 
        _btnStepCancel.BackColor = Color.FromArgb(220, 38, 38);
        _btnStepCancel.Cursor = Cursors.Hand;
        _btnStepCancel.FlatAppearance.BorderSize = 0;
        _btnStepCancel.FlatStyle = FlatStyle.Flat;
        _btnStepCancel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        _btnStepCancel.ForeColor = Color.White;
        _btnStepCancel.Location = new Point(727, 7);
        _btnStepCancel.Name = "_btnStepCancel";
        _btnStepCancel.Size = new Size(130, 34);
        _btnStepCancel.TabIndex = 4;
        _btnStepCancel.Text = "Hủy bàn giao";
        _btnStepCancel.UseVisualStyleBackColor = false;
        // 
        // _lblSelectedHandover
        // 
        _lblSelectedHandover.Dock = DockStyle.Top;
        _lblSelectedHandover.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _lblSelectedHandover.ForeColor = Color.FromArgb(15, 39, 68);
        _lblSelectedHandover.Location = new Point(12, 8);
        _lblSelectedHandover.Name = "_lblSelectedHandover";
        _lblSelectedHandover.Size = new Size(1064, 24);
        _lblSelectedHandover.TabIndex = 1;
        _lblSelectedHandover.Text = "Chọn một biên bản bàn giao để thực hiện chuyển bước.";
        _lblSelectedHandover.TextAlign = ContentAlignment.MiddleLeft;
        _lblSelectedHandover.UseMnemonic = false;
        // 
        // filterBar
        // 
        filterBar.AutoScroll = true;
        filterBar.BackColor = Color.White;
        filterBar.Controls.Add(lblSearch);
        filterBar.Controls.Add(_txtKeyword);
        filterBar.Controls.Add(lblStatusFilter);
        filterBar.Controls.Add(_cboStatusFilter);
        filterBar.Controls.Add(btnFilterHandover);
        filterBar.Controls.Add(btnRefreshHandover);
        filterBar.Dock = DockStyle.Top;
        filterBar.Location = new Point(12, 12);
        filterBar.Name = "filterBar";
        filterBar.Padding = new Padding(10, 9, 10, 9);
        filterBar.Size = new Size(1088, 48);
        filterBar.TabIndex = 2;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Font = new Font("Segoe UI", 9F);
        lblSearch.Location = new Point(10, 14);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(73, 20);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Tìm kiếm:";
        lblSearch.UseMnemonic = false;
        // 
        // _txtKeyword
        // 
        _txtKeyword.Font = new Font("Segoe UI", 9F);
        _txtKeyword.Location = new Point(78, 11);
        _txtKeyword.Name = "_txtKeyword";
        _txtKeyword.PlaceholderText = "Mã bàn giao, tên người mất tích, thân nhân...";
        _txtKeyword.Size = new Size(240, 27);
        _txtKeyword.TabIndex = 1;
        // 
        // lblStatusFilter
        // 
        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Font = new Font("Segoe UI", 9F);
        lblStatusFilter.Location = new Point(332, 14);
        lblStatusFilter.Name = "lblStatusFilter";
        lblStatusFilter.Size = new Size(78, 20);
        lblStatusFilter.TabIndex = 2;
        lblStatusFilter.Text = "Trạng thái:";
        lblStatusFilter.UseMnemonic = false;
        // 
        // _cboStatusFilter
        // 
        _cboStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboStatusFilter.Font = new Font("Segoe UI", 9F);
        _cboStatusFilter.Location = new Point(406, 11);
        _cboStatusFilter.Name = "_cboStatusFilter";
        _cboStatusFilter.Size = new Size(175, 28);
        _cboStatusFilter.TabIndex = 3;
        // 
        // btnFilterHandover
        // 
        btnFilterHandover.BackColor = Color.FromArgb(15, 39, 68);
        btnFilterHandover.Cursor = Cursors.Hand;
        btnFilterHandover.FlatAppearance.BorderSize = 0;
        btnFilterHandover.FlatStyle = FlatStyle.Flat;
        btnFilterHandover.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnFilterHandover.ForeColor = Color.White;
        btnFilterHandover.Location = new Point(592, 9);
        btnFilterHandover.Name = "btnFilterHandover";
        btnFilterHandover.Size = new Size(90, 30);
        btnFilterHandover.TabIndex = 4;
        btnFilterHandover.Text = "🔍 Lọc";
        btnFilterHandover.UseVisualStyleBackColor = false;
        // 
        // btnRefreshHandover
        // 
        btnRefreshHandover.BackColor = Color.FromArgb(226, 232, 240);
        btnRefreshHandover.Cursor = Cursors.Hand;
        btnRefreshHandover.FlatAppearance.BorderSize = 0;
        btnRefreshHandover.FlatStyle = FlatStyle.Flat;
        btnRefreshHandover.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnRefreshHandover.ForeColor = Color.FromArgb(15, 39, 68);
        btnRefreshHandover.Location = new Point(690, 9);
        btnRefreshHandover.Name = "btnRefreshHandover";
        btnRefreshHandover.Size = new Size(105, 30);
        btnRefreshHandover.TabIndex = 5;
        btnRefreshHandover.Text = "↻ Làm mới";
        btnRefreshHandover.UseVisualStyleBackColor = false;
        // 
        // FrmBanGiaoThiThe
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1120, 700);
        Controls.Add(_tabs);
        Controls.Add(header);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(1020, 640);
        Name = "FrmBanGiaoThiThe";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý Bàn giao Thi thể — Hệ thống QLTT";
        header.ResumeLayout(false);
        _tabs.ResumeLayout(false);
        tabEligible.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvEligible).EndInit();
        actionCard.ResumeLayout(false);
        actionCard.PerformLayout();
        toolbarEligible.ResumeLayout(false);
        toolbarEligible.PerformLayout();
        tabHandovers.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvHandovers).EndInit();
        workflowPanel.ResumeLayout(false);
        flowSteps.ResumeLayout(false);
        filterBar.ResumeLayout(false);
        filterBar.PerformLayout();
        ResumeLayout(false);
    }
}
