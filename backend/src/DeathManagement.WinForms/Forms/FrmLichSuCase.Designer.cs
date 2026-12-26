namespace DeathManagement.API.Forms;

public partial class FrmLichSuCase
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblHeaderTitle = null!;
    private Label lblHeaderSub = null!;
    private FlowLayoutPanel toolbar = null!;
    private Label lblBodyId = null!;
    private NumericUpDown nudBodyId = null!;
    private Label lblIncidentId = null!;
    private NumericUpDown nudIncidentId = null!;
    private Label lblStage = null!;
    private ComboBox cboStageFilter = null!;
    private Button btnLoad = null!;
    private Label lblSummary = null!;
    private Panel gridWrap = null!;
    private DataGridView grid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblHeaderTitle = new Label();
        lblHeaderSub = new Label();
        toolbar = new FlowLayoutPanel();
        lblBodyId = new Label();
        nudBodyId = new NumericUpDown();
        lblIncidentId = new Label();
        nudIncidentId = new NumericUpDown();
        lblStage = new Label();
        cboStageFilter = new ComboBox();
        btnLoad = new Button();
        lblSummary = new Label();
        gridWrap = new Panel();
        grid = new DataGridView();
        pnlHeader.SuspendLayout();
        toolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudBodyId).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudIncidentId).BeginInit();
        gridWrap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(13, 39, 77);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(18, 10, 18, 8);
        pnlHeader.Size = new Size(1164, 70);
        pnlHeader.TabIndex = 2;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(18, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(458, 30);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "TRUY VẾT LỊCH SỬ VỤ VIỆC (CASE TIMELINE)";
        // 
        // lblHeaderSub
        // 
        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new Font("Segoe UI", 8.8F);
        lblHeaderSub.ForeColor = Color.FromArgb(245, 158, 11);
        lblHeaderSub.Location = new Point(20, 38);
        lblHeaderSub.Name = "lblHeaderSub";
        lblHeaderSub.Size = new Size(887, 20);
        lblHeaderSub.TabIndex = 1;
        lblHeaderSub.Text = "Tổng hợp dòng thời gian khép kín: Tin báo -> Hồ sơ thi thể -> Lưu trữ -> Đối sánh -> Xác minh -> Phê duyệt -> Bàn giao -> Nhật ký.";
        // 
        // toolbar
        // 
        toolbar.AutoSize = true;
        toolbar.BackColor = Color.White;
        toolbar.Controls.Add(lblBodyId);
        toolbar.Controls.Add(nudBodyId);
        toolbar.Controls.Add(lblIncidentId);
        toolbar.Controls.Add(nudIncidentId);
        toolbar.Controls.Add(lblStage);
        toolbar.Controls.Add(cboStageFilter);
        toolbar.Controls.Add(btnLoad);
        toolbar.Controls.Add(lblSummary);
        toolbar.Dock = DockStyle.Top;
        toolbar.Location = new Point(0, 70);
        toolbar.Name = "toolbar";
        toolbar.Padding = new Padding(14, 12, 14, 8);
        toolbar.Size = new Size(1164, 69);
        toolbar.TabIndex = 1;
        // 
        // lblBodyId
        // 
        lblBodyId.AutoSize = true;
        lblBodyId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBodyId.Location = new Point(16, 18);
        lblBodyId.Margin = new Padding(2, 6, 4, 0);
        lblBodyId.Name = "lblBodyId";
        lblBodyId.Size = new Size(111, 20);
        lblBodyId.TabIndex = 0;
        lblBodyId.Text = "Mã HS Thi thể:";
        // 
        // nudBodyId
        // 
        nudBodyId.Location = new Point(134, 15);
        nudBodyId.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
        nudBodyId.Name = "nudBodyId";
        nudBodyId.Size = new Size(120, 29);
        nudBodyId.TabIndex = 1;
        // 
        // lblIncidentId
        // 
        lblIncidentId.AutoSize = true;
        lblIncidentId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIncidentId.Location = new Point(267, 18);
        lblIncidentId.Margin = new Padding(10, 6, 4, 0);
        lblIncidentId.Name = "lblIncidentId";
        lblIncidentId.Size = new Size(128, 20);
        lblIncidentId.TabIndex = 2;
        lblIncidentId.Text = "hoặc Mã Tin báo:";
        // 
        // nudIncidentId
        // 
        nudIncidentId.Location = new Point(402, 15);
        nudIncidentId.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
        nudIncidentId.Name = "nudIncidentId";
        nudIncidentId.Size = new Size(120, 29);
        nudIncidentId.TabIndex = 3;
        // 
        // lblStage
        // 
        lblStage.AutoSize = true;
        lblStage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStage.Location = new Point(535, 18);
        lblStage.Margin = new Padding(10, 6, 4, 0);
        lblStage.Name = "lblStage";
        lblStage.Size = new Size(105, 20);
        lblStage.TabIndex = 4;
        lblStage.Text = "Lọc giai đoạn:";
        // 
        // cboStageFilter
        // 
        cboStageFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStageFilter.Location = new Point(647, 15);
        cboStageFilter.Name = "cboStageFilter";
        cboStageFilter.Size = new Size(150, 29);
        cboStageFilter.TabIndex = 5;
        // 
        // btnLoad
        // 
        btnLoad.AutoSize = true;
        btnLoad.BackColor = Color.FromArgb(13, 39, 77);
        btnLoad.FlatAppearance.BorderSize = 0;
        btnLoad.FlatStyle = FlatStyle.Flat;
        btnLoad.ForeColor = Color.White;
        btnLoad.Location = new Point(803, 15);
        btnLoad.Name = "btnLoad";
        btnLoad.Padding = new Padding(12, 6, 12, 6);
        btnLoad.Size = new Size(162, 43);
        btnLoad.TabIndex = 6;
        btnLoad.Text = "🔍 XEM LỊCH SỬ";
        btnLoad.UseVisualStyleBackColor = false;
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(13, 39, 77);
        lblSummary.Location = new Point(971, 12);
        lblSummary.Name = "lblSummary";
        lblSummary.Padding = new Padding(8, 7, 0, 0);
        lblSummary.Size = new Size(8, 27);
        lblSummary.TabIndex = 7;
        // 
        // gridWrap
        // 
        gridWrap.BackColor = Color.FromArgb(243, 246, 250);
        gridWrap.Controls.Add(grid);
        gridWrap.Dock = DockStyle.Fill;
        gridWrap.Location = new Point(0, 139);
        gridWrap.Name = "gridWrap";
        gridWrap.Padding = new Padding(12);
        gridWrap.Size = new Size(1164, 542);
        gridWrap.TabIndex = 0;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeight = 29;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.Location = new Point(12, 12);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1140, 518);
        grid.TabIndex = 0;
        // 
        // FrmLichSuCase
        // 
        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1164, 681);
        Controls.Add(gridWrap);
        Controls.Add(toolbar);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(920, 560);
        Name = "FrmLichSuCase";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lịch sử xử lý vụ việc (Case Timeline - Task 11.2)";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudBodyId).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudIncidentId).EndInit();
        gridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
