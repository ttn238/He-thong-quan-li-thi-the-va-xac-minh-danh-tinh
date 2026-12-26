#nullable enable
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

        pnlHeader.BackColor = Color.FromArgb(13, 39, 77);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 70;
        pnlHeader.Padding = new Padding(18, 10, 18, 8);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(18, 10);
        lblHeaderTitle.Text = "TRUY VẾT LỊCH SỬ VỤ VIỆC (CASE TIMELINE)";

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new Font("Segoe UI", 8.8F);
        lblHeaderSub.ForeColor = Color.FromArgb(245, 158, 11);
        lblHeaderSub.Location = new Point(20, 38);
        lblHeaderSub.Text = "Tổng hợp dòng thời gian khép kín: Tin báo -> Hồ sơ thi thể -> Lưu trữ -> Đối sánh -> Xác minh -> Phê duyệt -> Bàn giao -> Nhật ký.";

        toolbar.BackColor = Color.White;
        toolbar.Dock = DockStyle.Top;
        toolbar.Height = 60;
        toolbar.Padding = new Padding(14, 12, 14, 8);
        toolbar.WrapContents = true;
        toolbar.AutoSize = true;
        toolbar.Controls.Add(lblBodyId);
        toolbar.Controls.Add(nudBodyId);
        toolbar.Controls.Add(lblIncidentId);
        toolbar.Controls.Add(nudIncidentId);
        toolbar.Controls.Add(lblStage);
        toolbar.Controls.Add(cboStageFilter);
        toolbar.Controls.Add(btnLoad);
        toolbar.Controls.Add(lblSummary);

        lblBodyId.AutoSize = true;
        lblBodyId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblBodyId.Margin = new Padding(2, 6, 4, 0);
        lblBodyId.Text = "Mã HS Thi thể:";

        nudBodyId.Maximum = 99999999;
        nudBodyId.Width = 120;

        lblIncidentId.AutoSize = true;
        lblIncidentId.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblIncidentId.Margin = new Padding(10, 6, 4, 0);
        lblIncidentId.Text = "hoặc Mã Tin báo:";

        nudIncidentId.Maximum = 99999999;
        nudIncidentId.Width = 120;

        lblStage.AutoSize = true;
        lblStage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblStage.Margin = new Padding(10, 6, 4, 0);
        lblStage.Text = "Lọc giai đoạn:";

        cboStageFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStageFilter.Width = 150;

        btnLoad.AutoSize = true;
        btnLoad.BackColor = Color.FromArgb(13, 39, 77);
        btnLoad.FlatAppearance.BorderSize = 0;
        btnLoad.FlatStyle = FlatStyle.Flat;
        btnLoad.ForeColor = Color.White;
        btnLoad.Padding = new Padding(12, 6, 12, 6);
        btnLoad.Text = "🔍 XEM LỊCH SỬ";

        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(13, 39, 77);
        lblSummary.Padding = new Padding(8, 7, 0, 0);

        gridWrap.BackColor = Color.FromArgb(243, 246, 250);
        gridWrap.Dock = DockStyle.Fill;
        gridWrap.Padding = new Padding(12);
        gridWrap.Controls.Add(grid);

        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1164, 681);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(920, 560);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lịch sử xử lý vụ việc (Case Timeline - Task 11.2)";
        Controls.Add(gridWrap);
        Controls.Add(toolbar);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudBodyId).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudIncidentId).EndInit();
        gridWrap.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}
