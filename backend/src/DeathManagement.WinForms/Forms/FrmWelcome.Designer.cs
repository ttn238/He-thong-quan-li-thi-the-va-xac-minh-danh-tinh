#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmWelcome
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlCanvas = null!;
    private Panel pnlLogo = null!;
    private Label lblTitle = null!;
    private Label lblSub = null!;
    private FlowLayoutPanel flowFeatures = null!;
    private Label lblFooterLeft = null!;
    private Label lblQuote = null!;
    private Button btnLogin = null!;
    private Button btnThoat = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCanvas = new Panel();
        pnlLogo = new Panel();
        lblTitle = new Label();
        lblSub = new Label();
        flowFeatures = new FlowLayoutPanel();
        lblFooterLeft = new Label();
        lblQuote = new Label();
        btnLogin = new Button();
        btnThoat = new Button();

        pnlCanvas.SuspendLayout();
        SuspendLayout();

        pnlCanvas.BackColor = Color.White;
        pnlCanvas.Dock = DockStyle.Fill;
        pnlCanvas.Controls.Add(pnlLogo);
        pnlCanvas.Controls.Add(lblTitle);
        pnlCanvas.Controls.Add(lblSub);
        pnlCanvas.Controls.Add(flowFeatures);
        pnlCanvas.Controls.Add(lblFooterLeft);
        pnlCanvas.Controls.Add(lblQuote);
        pnlCanvas.Controls.Add(btnLogin);
        pnlCanvas.Controls.Add(btnThoat);

        pnlLogo.BackColor = Color.Transparent;
        pnlLogo.Location = new Point(48, 36);
        pnlLogo.Size = new Size(76, 76);

        lblTitle.AutoSize = true;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(48, 128);
        lblTitle.Text = "HỆ THỐNG QUẢN LÝ THI THỂ\nVÀ XÁC MINH DANH TÍNH";

        lblSub.AutoSize = true;
        lblSub.BackColor = Color.Transparent;
        lblSub.Font = new Font("Segoe UI", 10.5F);
        lblSub.ForeColor = Color.FromArgb(219, 234, 254);
        lblSub.Location = new Point(48, 210);
        lblSub.Padding = new Padding(0, 2, 0, 4);
        lblSub.Text = "Hỗ trợ công tác điều tra – Bảo vệ công lý – Vì nhân dân phục vụ";

        flowFeatures.BackColor = Color.Transparent;
        flowFeatures.Location = new Point(48, 260);
        flowFeatures.Size = new Size(580, 170);

        lblFooterLeft.AutoSize = true;
        lblFooterLeft.BackColor = Color.Transparent;
        lblFooterLeft.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFooterLeft.ForeColor = Color.FromArgb(203, 213, 225);
        lblFooterLeft.Location = new Point(48, 600);
        lblFooterLeft.Text = "🛡️  Bộ Công an - Cục Cảnh sát hình sự";

        lblQuote.BackColor = Color.Transparent;
        lblQuote.Font = new Font("Segoe UI", 11.5F, FontStyle.Italic);
        lblQuote.ForeColor = Color.FromArgb(15, 23, 42);
        lblQuote.Location = new Point(700, 210);
        lblQuote.Size = new Size(340, 100);
        lblQuote.Text = "“Ứng dụng công nghệ hiện đại\nđể hỗ trợ công tác xác minh danh tính,\nphục vụ công lý và gia đình nạn nhân.”";
        lblQuote.TextAlign = ContentAlignment.MiddleCenter;

        btnLogin.BackColor = Color.FromArgb(29, 99, 220);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(735, 334);
        btnLogin.Size = new Size(270, 48);
        btnLogin.Text = "🔐  ĐĂNG NHẬP HỆ THỐNG";

        btnThoat.BackColor = Color.Transparent;
        btnThoat.FlatAppearance.BorderSize = 0;
        btnThoat.FlatStyle = FlatStyle.Flat;
        btnThoat.Font = new Font("Segoe UI", 9F);
        btnThoat.ForeColor = Color.FromArgb(100, 116, 139);
        btnThoat.Location = new Point(795, 396);
        btnThoat.Size = new Size(150, 32);
        btnThoat.Text = "Thoát ứng dụng";

        AcceptButton = btnLogin;
        BackColor = Color.White;
        ClientSize = new Size(1080, 650);
        DoubleBuffered = true;
        MinimumSize = new Size(920, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hệ thống Quản lý Thi thể & Xác minh Danh tính";
        Controls.Add(pnlCanvas);

        pnlCanvas.ResumeLayout(false);
        pnlCanvas.PerformLayout();
        ResumeLayout(false);
    }
}
