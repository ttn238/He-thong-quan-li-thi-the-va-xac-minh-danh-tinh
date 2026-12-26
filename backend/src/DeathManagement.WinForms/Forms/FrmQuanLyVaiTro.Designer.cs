#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyVaiTro
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlTop = null!;
    private Label lblRoleTitle = null!;
    private ComboBox _cboRoles = null!;
    private Label _lblInfo = null!;
    private Panel pnlGrid = null!;
    private DataGridView _grid = null!;
    private Panel pnlBottom = null!;
    private Button btnSave = null!;
    private Button btnClose = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblRoleTitle = new Label();
        _cboRoles = new ComboBox();
        _lblInfo = new Label();
        pnlGrid = new Panel();
        _grid = new DataGridView();
        pnlBottom = new Panel();
        btnSave = new Button();
        btnClose = new Button();

        pnlTop.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        pnlTop.BackColor = Color.White;
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 56;
        pnlTop.Controls.Add(lblRoleTitle);
        pnlTop.Controls.Add(_cboRoles);
        pnlTop.Controls.Add(_lblInfo);

        lblRoleTitle.AutoSize = true;
        lblRoleTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRoleTitle.ForeColor = Color.FromArgb(13, 39, 77);
        lblRoleTitle.Location = new Point(16, 17);
        lblRoleTitle.Text = "Chọn vai trò:";

        _cboRoles.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboRoles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _cboRoles.Location = new Point(112, 13);
        _cboRoles.Size = new Size(260, 26);

        _lblInfo.AutoSize = true;
        _lblInfo.Font = new Font("Segoe UI", 9F);
        _lblInfo.ForeColor = Color.FromArgb(100, 116, 139);
        _lblInfo.Location = new Point(386, 18);

        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Padding = new Padding(14);
        pnlGrid.Controls.Add(_grid);

        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.FixedSingle;
        _grid.Dock = DockStyle.Fill;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        pnlBottom.BackColor = Color.White;
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Size = new Size(904, 54);
        pnlBottom.Controls.Add(btnSave);
        pnlBottom.Controls.Add(btnClose);

        btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSave.BackColor = Color.FromArgb(5, 150, 105);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(620, 10);
        btnSave.Size = new Size(170, 34);
        btnSave.Text = "💾 Lưu ma trận quyền";

        btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClose.BackColor = Color.FromArgb(233, 239, 247);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClose.ForeColor = Color.FromArgb(13, 39, 77);
        btnClose.Location = new Point(800, 10);
        btnClose.Size = new Size(90, 34);
        btnClose.Text = "Đóng";

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(904, 581);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(760, 500);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ma trận Phân quyền theo Vai trò (RBAC)";
        Controls.Add(pnlGrid);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
        pnlBottom.ResumeLayout(false);
        ResumeLayout(false);
    }
}
