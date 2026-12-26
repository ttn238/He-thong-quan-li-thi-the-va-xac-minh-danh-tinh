#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmDoiMatKhau
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Label lblSub = null!;
    private Panel pnlCard = null!;
    private Label lblThongBao = null!;
    private Label lblCu = null!;
    private Panel pnlCu = null!;
    private TextBox txtMatKhauCu = null!;
    private Label lblMoi = null!;
    private Panel pnlMoi = null!;
    private TextBox txtMatKhauMoi = null!;
    private Label lblXn = null!;
    private Panel pnlXn = null!;
    private TextBox txtXacNhan = null!;
    private Button btnXacNhan = null!;
    private Button btnHuy = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSub = new Label();
        pnlCard = new Panel();
        lblThongBao = new Label();
        lblCu = new Label();
        pnlCu = new Panel();
        txtMatKhauCu = new TextBox();
        lblMoi = new Label();
        pnlMoi = new Panel();
        txtMatKhauMoi = new TextBox();
        lblXn = new Label();
        pnlXn = new Panel();
        txtXacNhan = new TextBox();
        btnXacNhan = new Button();
        btnHuy = new Button();

        pnlHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        pnlCu.SuspendLayout();
        pnlMoi.SuspendLayout();
        pnlXn.SuspendLayout();
        SuspendLayout();

        pnlHeader.BackColor = Color.FromArgb(13, 39, 77);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 65;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 14);
        lblTitle.Text = "THAY ĐỔI MẬT KHẨU TÀI KHOẢN";

        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 8.5F);
        lblSub.ForeColor = Color.FromArgb(245, 158, 11);
        lblSub.Location = new Point(20, 38);
        lblSub.Text = "Tài khoản đang đăng nhập";

        pnlCard.BackColor = Color.White;
        pnlCard.Location = new Point(20, 80);
        pnlCard.Size = new Size(420, 330);
        pnlCard.Controls.Add(lblThongBao);
        pnlCard.Controls.Add(lblCu);
        pnlCard.Controls.Add(pnlCu);
        pnlCard.Controls.Add(lblMoi);
        pnlCard.Controls.Add(pnlMoi);
        pnlCard.Controls.Add(lblXn);
        pnlCard.Controls.Add(pnlXn);
        pnlCard.Controls.Add(btnXacNhan);
        pnlCard.Controls.Add(btnHuy);

        lblThongBao.BackColor = Color.FromArgb(253, 236, 234);
        lblThongBao.Font = new Font("Segoe UI", 8.5F);
        lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
        lblThongBao.Location = new Point(20, 15);
        lblThongBao.Padding = new Padding(10, 0, 10, 0);
        lblThongBao.Size = new Size(380, 36);
        lblThongBao.TextAlign = ContentAlignment.MiddleLeft;
        lblThongBao.Visible = false;

        lblCu.AutoSize = true;
        lblCu.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblCu.ForeColor = Color.FromArgb(13, 39, 77);
        lblCu.Location = new Point(20, 57);
        lblCu.Text = "Mật khẩu hiện tại *";

        pnlCu.BackColor = Color.FromArgb(233, 239, 247);
        pnlCu.Location = new Point(20, 77);
        pnlCu.Size = new Size(380, 32);
        pnlCu.Controls.Add(txtMatKhauCu);
        txtMatKhauCu.BackColor = Color.FromArgb(233, 239, 247);
        txtMatKhauCu.BorderStyle = BorderStyle.None;
        txtMatKhauCu.Font = new Font("Segoe UI", 10F);
        txtMatKhauCu.Location = new Point(8, 6);
        txtMatKhauCu.PlaceholderText = "Mật khẩu đang sử dụng";
        txtMatKhauCu.Size = new Size(364, 20);
        txtMatKhauCu.UseSystemPasswordChar = true;

        lblMoi.AutoSize = true;
        lblMoi.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblMoi.ForeColor = Color.FromArgb(13, 39, 77);
        lblMoi.Location = new Point(20, 117);
        lblMoi.Text = "Mật khẩu mới *";

        pnlMoi.BackColor = Color.FromArgb(233, 239, 247);
        pnlMoi.Location = new Point(20, 137);
        pnlMoi.Size = new Size(380, 32);
        pnlMoi.Controls.Add(txtMatKhauMoi);
        txtMatKhauMoi.BackColor = Color.FromArgb(233, 239, 247);
        txtMatKhauMoi.BorderStyle = BorderStyle.None;
        txtMatKhauMoi.Font = new Font("Segoe UI", 10F);
        txtMatKhauMoi.Location = new Point(8, 6);
        txtMatKhauMoi.PlaceholderText = "Tối thiểu 6 ký tự";
        txtMatKhauMoi.Size = new Size(364, 20);
        txtMatKhauMoi.UseSystemPasswordChar = true;

        lblXn.AutoSize = true;
        lblXn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblXn.ForeColor = Color.FromArgb(13, 39, 77);
        lblXn.Location = new Point(20, 177);
        lblXn.Text = "Xác nhận mật khẩu mới *";

        pnlXn.BackColor = Color.FromArgb(233, 239, 247);
        pnlXn.Location = new Point(20, 197);
        pnlXn.Size = new Size(380, 32);
        pnlXn.Controls.Add(txtXacNhan);
        txtXacNhan.BackColor = Color.FromArgb(233, 239, 247);
        txtXacNhan.BorderStyle = BorderStyle.None;
        txtXacNhan.Font = new Font("Segoe UI", 10F);
        txtXacNhan.Location = new Point(8, 6);
        txtXacNhan.PlaceholderText = "Nhập lại mật khẩu mới";
        txtXacNhan.Size = new Size(364, 20);
        txtXacNhan.UseSystemPasswordChar = true;

        btnXacNhan.BackColor = Color.FromArgb(13, 39, 77);
        btnXacNhan.FlatAppearance.BorderSize = 0;
        btnXacNhan.FlatStyle = FlatStyle.Flat;
        btnXacNhan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnXacNhan.ForeColor = Color.White;
        btnXacNhan.Location = new Point(20, 247);
        btnXacNhan.Size = new Size(190, 38);
        btnXacNhan.Text = "CẬP NHẬT MẬT KHẨU";

        btnHuy.BackColor = Color.White;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnHuy.ForeColor = Color.FromArgb(13, 39, 77);
        btnHuy.Location = new Point(220, 247);
        btnHuy.Size = new Size(100, 38);
        btnHuy.Text = "ĐÓNG";

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(460, 430);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đổi mật khẩu người dùng";
        Controls.Add(pnlCard);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        pnlCu.ResumeLayout(false);
        pnlCu.PerformLayout();
        pnlMoi.ResumeLayout(false);
        pnlMoi.PerformLayout();
        pnlXn.ResumeLayout(false);
        pnlXn.PerformLayout();
        ResumeLayout(false);
    }
}
