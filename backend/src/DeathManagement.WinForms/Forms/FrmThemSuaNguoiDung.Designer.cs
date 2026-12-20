#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmThemSuaNguoiDung
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblTitle = null!;
    private Panel pnlCard = null!;
    private TextBox txtTenDangNhap = null!;
    private TextBox txtMatKhau = null!;
    private TextBox txtHoTen = null!;
    private TextBox txtEmail = null!;
    private TextBox txtSoDienThoai = null!;
    private TextBox txtCCCD = null!;
    private TextBox txtDonVi = null!;
    private TextBox txtChucVu = null!;
    private ComboBox cboVaiTro = null!;
    private ComboBox cboTrangThai = null!;
    private Button btnLuu = null!;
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
        pnlCard = new Panel();
        txtTenDangNhap = new TextBox();
        txtMatKhau = new TextBox();
        txtHoTen = new TextBox();
        txtEmail = new TextBox();
        txtSoDienThoai = new TextBox();
        txtCCCD = new TextBox();
        txtDonVi = new TextBox();
        txtChucVu = new TextBox();
        cboVaiTro = new ComboBox();
        cboTrangThai = new ComboBox();
        btnLuu = new Button();
        btnHuy = new Button();

        pnlHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        SuspendLayout();

        pnlHeader.BackColor = Color.FromArgb(13, 39, 77);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 60;
        pnlHeader.Controls.Add(lblTitle);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 18);
        lblTitle.Text = "THÔNG TIN TÀI KHOẢN NGƯỜI DÙNG";

        pnlCard.BackColor = Color.White;
        pnlCard.Location = new Point(20, 75);
        pnlCard.Size = new Size(540, 465);
        pnlCard.Controls.Add(btnLuu);
        pnlCard.Controls.Add(btnHuy);

        txtTenDangNhap.Font = new Font("Segoe UI", 10F);
        txtMatKhau.Font = new Font("Segoe UI", 10F);
        txtMatKhau.UseSystemPasswordChar = true;
        txtHoTen.Font = new Font("Segoe UI", 10F);
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtSoDienThoai.Font = new Font("Segoe UI", 10F);
        txtCCCD.Font = new Font("Segoe UI", 10F);
        txtDonVi.Font = new Font("Segoe UI", 10F);
        txtChucVu.Font = new Font("Segoe UI", 10F);
        cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVaiTro.Font = new Font("Segoe UI", 9.5F);
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Font = new Font("Segoe UI", 9.5F);

        btnLuu.BackColor = Color.FromArgb(13, 39, 77);
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(20, 360);
        btnLuu.Size = new Size(150, 38);
        btnLuu.Text = "LƯU THÔNG TIN";

        btnHuy.BackColor = Color.White;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnHuy.ForeColor = Color.FromArgb(13, 39, 77);
        btnHuy.Location = new Point(185, 360);
        btnHuy.Size = new Size(100, 38);
        btnHuy.Text = "HỦY BỎ";

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(580, 560);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tài khoản người dùng";
        Controls.Add(pnlCard);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlCard.ResumeLayout(false);
        SuspendLayout();
        ResumeLayout(false);
    }
}
