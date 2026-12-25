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
        header = new System.Windows.Forms.Panel();
        lblHeaderTitle = new System.Windows.Forms.Label();
        lblHeaderSub = new System.Windows.Forms.Label();
        _tabs = new System.Windows.Forms.TabControl();
        tabEligible = new System.Windows.Forms.TabPage();
        toolbarEligible = new System.Windows.Forms.Panel();
        lblHintEligible = new System.Windows.Forms.Label();
        btnReloadEligible = new System.Windows.Forms.Button();
        _dgvEligible = new System.Windows.Forms.DataGridView();
        actionCard = new System.Windows.Forms.Panel();
        _lblSelectedCase = new System.Windows.Forms.Label();
        lblRel = new System.Windows.Forms.Label();
        _cboRelative = new System.Windows.Forms.ComboBox();
        lblLoc = new System.Windows.Forms.Label();
        _txtDiaDiem = new System.Windows.Forms.TextBox();
        _btnCreateHandover = new System.Windows.Forms.Button();
        tabHandovers = new System.Windows.Forms.TabPage();
        filterBar = new System.Windows.Forms.Panel();
        lblSearch = new System.Windows.Forms.Label();
        _txtKeyword = new System.Windows.Forms.TextBox();
        lblStatusFilter = new System.Windows.Forms.Label();
        _cboStatusFilter = new System.Windows.Forms.ComboBox();
        btnFilterHandover = new System.Windows.Forms.Button();
        btnRefreshHandover = new System.Windows.Forms.Button();
        _dgvHandovers = new System.Windows.Forms.DataGridView();
        workflowPanel = new System.Windows.Forms.Panel();
        _lblSelectedHandover = new System.Windows.Forms.Label();
        flowSteps = new System.Windows.Forms.FlowLayoutPanel();
        _btnStepInspect = new System.Windows.Forms.Button();
        _btnStepDeliver = new System.Windows.Forms.Button();
        _btnStepConfirm = new System.Windows.Forms.Button();
        _btnCloseBody = new System.Windows.Forms.Button();
        _btnStepCancel = new System.Windows.Forms.Button();
        header.SuspendLayout();
        _tabs.SuspendLayout();
        tabEligible.SuspendLayout();
        toolbarEligible.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(_dgvEligible)).BeginInit();
        actionCard.SuspendLayout();
        tabHandovers.SuspendLayout();
        filterBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(_dgvHandovers)).BeginInit();
        workflowPanel.SuspendLayout();
        flowSteps.SuspendLayout();
        SuspendLayout();

        // header
        header.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        header.Controls.Add(lblHeaderTitle);
        header.Controls.Add(lblHeaderSub);
        header.Dock = System.Windows.Forms.DockStyle.Top;
        header.Location = new System.Drawing.Point(0, 0);
        header.Padding = new System.Windows.Forms.Padding(18, 12, 18, 10);
        header.Size = new System.Drawing.Size(1120, 76);
        header.TabIndex = 0;

        lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Top;
        lblHeaderTitle.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Height = 26;
        lblHeaderTitle.Text = "QUẢN LÝ BÀN GIAO THI THỂ & ĐÓNG HỒ SƠ";
        lblHeaderTitle.UseMnemonic = false;

        lblHeaderSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Height = 22;
        lblHeaderSub.Text = "Quy trình chuẩn: Cặp đã duyệt -> Lập biên bản -> Kiểm tra -> Giao thi thể -> Xác nhận hoàn tất -> Đóng hồ sơ";
        lblHeaderSub.UseMnemonic = false;

        // _tabs
        _tabs.Controls.Add(tabEligible);
        _tabs.Controls.Add(tabHandovers);
        _tabs.Dock = System.Windows.Forms.DockStyle.Fill;
        _tabs.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        _tabs.Location = new System.Drawing.Point(0, 76);
        _tabs.Padding = new System.Drawing.Point(14, 6);
        _tabs.Size = new System.Drawing.Size(1120, 624);
        _tabs.TabIndex = 1;

        // tabEligible
        tabEligible.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabEligible.Controls.Add(_dgvEligible);
        tabEligible.Controls.Add(actionCard);
        tabEligible.Controls.Add(toolbarEligible);
        tabEligible.Padding = new System.Windows.Forms.Padding(12);
        tabEligible.Text = "1. Cặp đã duyệt xác minh (Lập biên bản)";

        toolbarEligible.BackColor = System.Drawing.Color.White;
        toolbarEligible.Controls.Add(lblHintEligible);
        toolbarEligible.Controls.Add(btnReloadEligible);
        toolbarEligible.Dock = System.Windows.Forms.DockStyle.Top;
        toolbarEligible.Height = 44;
        toolbarEligible.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);

        lblHintEligible.AutoSize = true;
        lblHintEligible.Dock = System.Windows.Forms.DockStyle.Left;
        lblHintEligible.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        lblHintEligible.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblHintEligible.Text = "DANH SÁCH CẶP ĐÃ PHÊ DUYỆT XÁC MINH SẴN SÀNG BÀN GIAO";
        lblHintEligible.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblHintEligible.UseMnemonic = false;

        btnReloadEligible.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnReloadEligible.Cursor = System.Windows.Forms.Cursors.Hand;
        btnReloadEligible.Dock = System.Windows.Forms.DockStyle.Right;
        btnReloadEligible.FlatAppearance.BorderSize = 0;
        btnReloadEligible.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnReloadEligible.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnReloadEligible.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnReloadEligible.Text = "↻ Làm mới";
        btnReloadEligible.UseVisualStyleBackColor = false;
        btnReloadEligible.Width = 110;

        _dgvEligible.AllowUserToAddRows = false;
        _dgvEligible.AllowUserToDeleteRows = false;
        _dgvEligible.AutoGenerateColumns = false;
        _dgvEligible.BackgroundColor = System.Drawing.Color.White;
        _dgvEligible.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        _dgvEligible.Dock = System.Windows.Forms.DockStyle.Fill;
        _dgvEligible.EnableHeadersVisualStyles = false;
        _dgvEligible.MultiSelect = false;
        _dgvEligible.ReadOnly = true;
        _dgvEligible.RowHeadersVisible = false;
        _dgvEligible.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        actionCard.AutoScroll = true;
        actionCard.BackColor = System.Drawing.Color.White;
        actionCard.Controls.Add(_lblSelectedCase);
        actionCard.Controls.Add(lblRel);
        actionCard.Controls.Add(_cboRelative);
        actionCard.Controls.Add(lblLoc);
        actionCard.Controls.Add(_txtDiaDiem);
        actionCard.Controls.Add(_btnCreateHandover);
        actionCard.Dock = System.Windows.Forms.DockStyle.Bottom;
        actionCard.Height = 145;
        actionCard.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);

        _lblSelectedCase.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
        _lblSelectedCase.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        _lblSelectedCase.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        _lblSelectedCase.Location = new System.Drawing.Point(14, 10);
        _lblSelectedCase.Size = new System.Drawing.Size(920, 22);
        _lblSelectedCase.Text = "Chưa chọn cặp xác minh nào.";
        _lblSelectedCase.UseMnemonic = false;

        lblRel.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblRel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblRel.Location = new System.Drawing.Point(14, 42);
        lblRel.Size = new System.Drawing.Size(165, 22);
        lblRel.Text = "Thân nhân nhận thi thể:";
        lblRel.UseMnemonic = false;

        _cboRelative.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        _cboRelative.Font = new System.Drawing.Font("Segoe UI", 9F);
        _cboRelative.Location = new System.Drawing.Point(182, 39);
        _cboRelative.Width = 380;

        lblLoc.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblLoc.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblLoc.Location = new System.Drawing.Point(14, 76);
        lblLoc.Size = new System.Drawing.Size(165, 22);
        lblLoc.Text = "Địa điểm bàn giao:";
        lblLoc.UseMnemonic = false;

        _txtDiaDiem.Font = new System.Drawing.Font("Segoe UI", 9F);
        _txtDiaDiem.Location = new System.Drawing.Point(182, 73);
        _txtDiaDiem.Text = "Nhà xác Trung tâm";
        _txtDiaDiem.Width = 380;

        _btnCreateHandover.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        _btnCreateHandover.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnCreateHandover.FlatAppearance.BorderSize = 0;
        _btnCreateHandover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnCreateHandover.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        _btnCreateHandover.ForeColor = System.Drawing.Color.White;
        _btnCreateHandover.Location = new System.Drawing.Point(580, 56);
        _btnCreateHandover.Size = new System.Drawing.Size(220, 36);
        _btnCreateHandover.Text = "📋 Lập biên bản bàn giao";
        _btnCreateHandover.UseVisualStyleBackColor = false;

        // tabHandovers
        tabHandovers.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        tabHandovers.Controls.Add(_dgvHandovers);
        tabHandovers.Controls.Add(workflowPanel);
        tabHandovers.Controls.Add(filterBar);
        tabHandovers.Padding = new System.Windows.Forms.Padding(12);
        tabHandovers.Text = "2. Danh sách bàn giao & Chuyển bước";

        filterBar.AutoScroll = true;
        filterBar.BackColor = System.Drawing.Color.White;
        filterBar.Controls.Add(lblSearch);
        filterBar.Controls.Add(_txtKeyword);
        filterBar.Controls.Add(lblStatusFilter);
        filterBar.Controls.Add(_cboStatusFilter);
        filterBar.Controls.Add(btnFilterHandover);
        filterBar.Controls.Add(btnRefreshHandover);
        filterBar.Dock = System.Windows.Forms.DockStyle.Top;
        filterBar.Height = 48;
        filterBar.Padding = new System.Windows.Forms.Padding(10, 9, 10, 9);

        lblSearch.AutoSize = true;
        lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblSearch.Location = new System.Drawing.Point(10, 14);
        lblSearch.Text = "Tìm kiếm:";
        lblSearch.UseMnemonic = false;

        _txtKeyword.Font = new System.Drawing.Font("Segoe UI", 9F);
        _txtKeyword.Location = new System.Drawing.Point(78, 11);
        _txtKeyword.PlaceholderText = "Mã bàn giao, tên người mất tích, thân nhân...";
        _txtKeyword.Width = 240;

        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblStatusFilter.Location = new System.Drawing.Point(332, 14);
        lblStatusFilter.Text = "Trạng thái:";
        lblStatusFilter.UseMnemonic = false;

        _cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        _cboStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
        _cboStatusFilter.Location = new System.Drawing.Point(406, 11);
        _cboStatusFilter.Width = 175;

        btnFilterHandover.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnFilterHandover.Cursor = System.Windows.Forms.Cursors.Hand;
        btnFilterHandover.FlatAppearance.BorderSize = 0;
        btnFilterHandover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnFilterHandover.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnFilterHandover.ForeColor = System.Drawing.Color.White;
        btnFilterHandover.Location = new System.Drawing.Point(592, 9);
        btnFilterHandover.Size = new System.Drawing.Size(90, 30);
        btnFilterHandover.Text = "🔍 Lọc";
        btnFilterHandover.UseVisualStyleBackColor = false;

        btnRefreshHandover.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnRefreshHandover.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRefreshHandover.FlatAppearance.BorderSize = 0;
        btnRefreshHandover.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRefreshHandover.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnRefreshHandover.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnRefreshHandover.Location = new System.Drawing.Point(690, 9);
        btnRefreshHandover.Size = new System.Drawing.Size(105, 30);
        btnRefreshHandover.Text = "↻ Làm mới";
        btnRefreshHandover.UseVisualStyleBackColor = false;

        _dgvHandovers.AllowUserToAddRows = false;
        _dgvHandovers.AllowUserToDeleteRows = false;
        _dgvHandovers.AutoGenerateColumns = false;
        _dgvHandovers.BackgroundColor = System.Drawing.Color.White;
        _dgvHandovers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        _dgvHandovers.Dock = System.Windows.Forms.DockStyle.Fill;
        _dgvHandovers.EnableHeadersVisualStyles = false;
        _dgvHandovers.MultiSelect = false;
        _dgvHandovers.ReadOnly = true;
        _dgvHandovers.RowHeadersVisible = false;
        _dgvHandovers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        workflowPanel.BackColor = System.Drawing.Color.White;
        workflowPanel.Controls.Add(flowSteps);
        workflowPanel.Controls.Add(_lblSelectedHandover);
        workflowPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
        workflowPanel.Height = 122;
        workflowPanel.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);

        _lblSelectedHandover.Dock = System.Windows.Forms.DockStyle.Top;
        _lblSelectedHandover.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        _lblSelectedHandover.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        _lblSelectedHandover.Height = 24;
        _lblSelectedHandover.Text = "Chọn một biên bản bàn giao để thực hiện chuyển bước.";
        _lblSelectedHandover.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        _lblSelectedHandover.UseMnemonic = false;

        flowSteps.AutoScroll = true;
        flowSteps.BackColor = System.Drawing.Color.Transparent;
        flowSteps.Controls.Add(_btnStepInspect);
        flowSteps.Controls.Add(_btnStepDeliver);
        flowSteps.Controls.Add(_btnStepConfirm);
        flowSteps.Controls.Add(_btnCloseBody);
        flowSteps.Controls.Add(_btnStepCancel);
        flowSteps.Dock = System.Windows.Forms.DockStyle.Fill;
        flowSteps.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
        flowSteps.WrapContents = true;

        _btnStepInspect.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        _btnStepInspect.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnStepInspect.FlatAppearance.BorderSize = 0;
        _btnStepInspect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnStepInspect.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        _btnStepInspect.ForeColor = System.Drawing.Color.White;
        _btnStepInspect.Size = new System.Drawing.Size(175, 34);
        _btnStepInspect.Text = "1. Kiểm tra hồ sơ";
        _btnStepInspect.UseVisualStyleBackColor = false;

        _btnStepDeliver.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        _btnStepDeliver.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnStepDeliver.FlatAppearance.BorderSize = 0;
        _btnStepDeliver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnStepDeliver.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        _btnStepDeliver.ForeColor = System.Drawing.Color.White;
        _btnStepDeliver.Size = new System.Drawing.Size(175, 34);
        _btnStepDeliver.Text = "2. Giao thi thể";
        _btnStepDeliver.UseVisualStyleBackColor = false;

        _btnStepConfirm.BackColor = System.Drawing.Color.FromArgb(30, 142, 90);
        _btnStepConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnStepConfirm.FlatAppearance.BorderSize = 0;
        _btnStepConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnStepConfirm.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        _btnStepConfirm.ForeColor = System.Drawing.Color.White;
        _btnStepConfirm.Size = new System.Drawing.Size(175, 34);
        _btnStepConfirm.Text = "3. Xác nhận hoàn tất";
        _btnStepConfirm.UseVisualStyleBackColor = false;

        _btnCloseBody.BackColor = System.Drawing.Color.FromArgb(250, 204, 21);
        _btnCloseBody.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnCloseBody.FlatAppearance.BorderSize = 0;
        _btnCloseBody.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnCloseBody.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        _btnCloseBody.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        _btnCloseBody.Size = new System.Drawing.Size(175, 34);
        _btnCloseBody.Text = "4. Đóng hồ sơ thi thể";
        _btnCloseBody.UseVisualStyleBackColor = false;

        _btnStepCancel.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        _btnStepCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        _btnStepCancel.FlatAppearance.BorderSize = 0;
        _btnStepCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        _btnStepCancel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        _btnStepCancel.ForeColor = System.Drawing.Color.White;
        _btnStepCancel.Size = new System.Drawing.Size(130, 34);
        _btnStepCancel.Text = "Hủy bàn giao";
        _btnStepCancel.UseVisualStyleBackColor = false;

        // FrmBanGiaoThiThe
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1120, 700);
        Controls.Add(_tabs);
        Controls.Add(header);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1020, 640);
        Name = "FrmBanGiaoThiThe";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Quản lý Bàn giao Thi thể — Hệ thống QLTT";
        header.ResumeLayout(false);
        _tabs.ResumeLayout(false);
        tabEligible.ResumeLayout(false);
        toolbarEligible.ResumeLayout(false);
        toolbarEligible.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(_dgvEligible)).EndInit();
        actionCard.ResumeLayout(false);
        actionCard.PerformLayout();
        tabHandovers.ResumeLayout(false);
        filterBar.ResumeLayout(false);
        filterBar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(_dgvHandovers)).EndInit();
        workflowPanel.ResumeLayout(false);
        flowSteps.ResumeLayout(false);
        ResumeLayout(false);
    }
}
