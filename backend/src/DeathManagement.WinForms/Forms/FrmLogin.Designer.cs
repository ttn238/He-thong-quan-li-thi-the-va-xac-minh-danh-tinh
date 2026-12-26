#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmLogin
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlLeft = null!;
    private Panel pnlLogo = null!;
    private Label lblLeftTitle = null!;
    private Label lblLeftSub = null!;
    private Panel pnlRight = null!;
    private FlowLayoutPanel card = null!;
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private ComboBox cboDonVi = null!;
    private CheckBox chkNho = null!;
    private Label lblLoi = null!;
    private Button btnLogin = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlLeft = new Panel();
        pnlLogo = new Panel();
        lblLeftTitle = new Label();
        lblLeftSub = new Label();
        pnlRight = new Panel();
        card = new FlowLayoutPanel();
        txtUser = new TextBox();
        txtPass = new TextBox();
        cboDonVi = new ComboBox();
        chkNho = new CheckBox();
        lblLoi = new Label();
        btnLogin = new Button();

        pnlLeft.SuspendLayout();
        pnlRight.SuspendLayout();
        SuspendLayout();

        pnlLeft.BackColor = Color.FromArgb(15, 43, 77);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Width = 440;
        pnlLeft.Controls.Add(pnlLogo);
        pnlLeft.Controls.Add(lblLeftTitle);
        pnlLeft.Controls.Add(lblLeftSub);

        pnlLogo.BackColor = Color.Transparent;
        pnlLogo.Location = new Point(178, 145);
        pnlLogo.Size = new Size(84, 84);

        lblLeftTitle.BackColor = Color.Transparent;
        lblLeftTitle.Bounds = new Rectangle(24, 245, 392, 68);
        lblLeftTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblLeftTitle.ForeColor = Color.White;
        lblLeftTitle.Text = "HỆ THỐNG QUẢN LÝ\nTHI THỂ VÀ XÁC MINH DANH TÍNH";
        lblLeftTitle.TextAlign = ContentAlignment.MiddleCenter;

        lblLeftSub.BackColor = Color.Transparent;
        lblLeftSub.Bounds = new Rectangle(24, 322, 392, 26);
        lblLeftSub.Font = new Font("Segoe UI", 10F);
        lblLeftSub.ForeColor = Color.FromArgb(203, 213, 225);
        lblLeftSub.Text = "Bộ Công an - Cục Cảnh sát hình sự";
        lblLeftSub.TextAlign = ContentAlignment.MiddleCenter;

        pnlRight.AutoScroll = true;
        pnlRight.BackColor = Color.White;
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Controls.Add(card);

        card.AutoSize = true;
        card.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        card.BackColor = Color.White;
        card.FlowDirection = FlowDirection.TopDown;
        card.Location = new Point(70, 40);
        card.Width = 444;
        card.WrapContents = false;

        txtUser.BorderStyle = BorderStyle.None;
        txtUser.Font = new Font("Segoe UI", 10F);
        txtUser.MaxLength = 100;
        txtUser.PlaceholderText = "Mã cán bộ (CAQ1-001) hoặc CCCD / SĐT";

        txtPass.BorderStyle = BorderStyle.None;
        txtPass.Font = new Font("Segoe UI", 10F);
        txtPass.PlaceholderText = "Nhập mật khẩu";
        txtPass.UseSystemPasswordChar = true;

        cboDonVi.DropDownStyle = ComboBoxStyle.DropDownList;
        cboDonVi.FlatStyle = FlatStyle.Flat;
        cboDonVi.Font = new Font("Segoe UI", 9.5F);

        chkNho.AutoSize = true;
        chkNho.Font = new Font("Segoe UI", 8.75F);
        chkNho.ForeColor = Color.FromArgb(15, 43, 77);
        chkNho.Text = "Ghi nhớ tài khoản";

        lblLoi.BackColor = Color.FromArgb(253, 236, 234);
        lblLoi.Font = new Font("Segoe UI", 8.5F);
        lblLoi.ForeColor = Color.FromArgb(192, 57, 43);
        lblLoi.Padding = new Padding(10, 0, 10, 0);
        lblLoi.Size = new Size(404, 38);
        lblLoi.TextAlign = ContentAlignment.MiddleLeft;
        lblLoi.Visible = false;

        btnLogin.BackColor = Color.FromArgb(21, 101, 192);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Size = new Size(404, 42);
        btnLogin.Text = "🔐  ĐĂNG NHẬP";

        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1040, 640);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(880, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hệ thống Quản lý Thi thể & Xác minh Danh tính — Đăng nhập";
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);

        pnlLeft.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        pnlRight.PerformLayout();
        ResumeLayout(false);
    }
}
