#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmNhatKyHeThong
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlTop = null!;
    private Label lblKeyword = null!;
    private TextBox _txtKeyword = null!;
    private Button btnSearch = null!;
    private Button btnReload = null!;
    private TabControl tabs = null!;
    private TabPage t1 = null!;
    private TabPage t2 = null!;
    private DataGridView _dgvActions = null!;
    private DataGridView _dgvLogins = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblKeyword = new Label();
        _txtKeyword = new TextBox();
        btnSearch = new Button();
        btnReload = new Button();
        tabs = new TabControl();
        t1 = new TabPage();
        t2 = new TabPage();
        _dgvActions = new DataGridView();
        _dgvLogins = new DataGridView();

        pnlTop.SuspendLayout();
        tabs.SuspendLayout();
        t1.SuspendLayout();
        t2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_dgvActions).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_dgvLogins).BeginInit();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 52;
        pnlTop.Padding = new Padding(14, 10, 14, 8);
        pnlTop.Controls.Add(lblKeyword);
        pnlTop.Controls.Add(_txtKeyword);
        pnlTop.Controls.Add(btnSearch);
        pnlTop.Controls.Add(btnReload);

        lblKeyword.AutoSize = true;
        lblKeyword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblKeyword.ForeColor = Color.FromArgb(13, 39, 77);
        lblKeyword.Location = new Point(14, 15);
        lblKeyword.Text = "Từ khóa:";

        _txtKeyword.Location = new Point(82, 12);
        _txtKeyword.PlaceholderText = "Tìm theo tài khoản, hành động, đối tượng...";
        _txtKeyword.Size = new Size(260, 25);

        btnSearch.BackColor = Color.FromArgb(13, 39, 77);
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(352, 10);
        btnSearch.Size = new Size(105, 30);
        btnSearch.Text = "🔍 Tìm kiếm";

        btnReload.BackColor = Color.FromArgb(233, 239, 247);
        btnReload.FlatStyle = FlatStyle.Flat;
        btnReload.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnReload.ForeColor = Color.FromArgb(13, 39, 77);
        btnReload.Location = new Point(465, 10);
        btnReload.Size = new Size(90, 30);
        btnReload.Text = "↻ Tải lại";

        // tabs
        tabs.Dock = DockStyle.Fill;
        tabs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        tabs.Padding = new Point(12, 6);
        tabs.Controls.Add(t1);
        tabs.Controls.Add(t2);

        t1.BackColor = Color.FromArgb(243, 246, 250);
        t1.Padding = new Padding(10);
        t1.Text = "📜 Nhật ký thao tác (NhatKyHeThong)";
        t1.Controls.Add(_dgvActions);

        t2.BackColor = Color.FromArgb(243, 246, 250);
        t2.Padding = new Padding(10);
        t2.Text = "🔐 Lịch sử đăng nhập";
        t2.Controls.Add(_dgvLogins);

        _dgvActions.AllowUserToAddRows = false;
        _dgvActions.AllowUserToDeleteRows = false;
        _dgvActions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvActions.BackgroundColor = Color.White;
        _dgvActions.BorderStyle = BorderStyle.FixedSingle;
        _dgvActions.Dock = DockStyle.Fill;
        _dgvActions.ReadOnly = true;
        _dgvActions.RowHeadersVisible = false;
        _dgvActions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        _dgvLogins.AllowUserToAddRows = false;
        _dgvLogins.AllowUserToDeleteRows = false;
        _dgvLogins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvLogins.BackgroundColor = Color.White;
        _dgvLogins.BorderStyle = BorderStyle.FixedSingle;
        _dgvLogins.Dock = DockStyle.Fill;
        _dgvLogins.ReadOnly = true;
        _dgvLogins.RowHeadersVisible = false;
        _dgvLogins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        // FrmNhatKyHeThong
        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1044, 601);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(840, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nhật ký Hệ thống & Lịch sử Đăng nhập (Admin)";
        Controls.Add(tabs);
        Controls.Add(pnlTop);

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        tabs.ResumeLayout(false);
        t1.ResumeLayout(false);
        t2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_dgvActions).EndInit();
        ((System.ComponentModel.ISupportInitialize)_dgvLogins).EndInit();
        ResumeLayout(false);
    }
}
