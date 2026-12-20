#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmThongBao
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlTop = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Panel pnlActions = null!;
    private System.Windows.Forms.CheckBox chkChuaDoc = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Button btnDocTatCa = null!;
    private System.Windows.Forms.Button btnDanhDauDoc = null!;
    private System.Windows.Forms.Button btnXuLyKhanCap = null!;
    private System.Windows.Forms.DataGridView dgvThongBao = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.Label lblStatus = null!;
    private System.Windows.Forms.Button btnDong = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTop = new Panel();
        lblTitle = new Label();
        lblSub = new Label();
        pnlActions = new Panel();
        chkChuaDoc = new CheckBox();
        btnLamMoi = new Button();
        btnDocTatCa = new Button();
        btnDanhDauDoc = new Button();
        btnXuLyKhanCap = new Button();
        dgvThongBao = new DataGridView();
        pnlBottom = new Panel();
        lblStatus = new Label();
        btnDong = new Button();
        pnlTop.SuspendLayout();
        pnlActions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvThongBao).BeginInit();
        pnlBottom.SuspendLayout();
        SuspendLayout();

        pnlTop.BackColor = Color.FromArgb(15, 39, 68);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Padding = new Padding(16, 10, 16, 10);
        pnlTop.Size = new Size(920, 64);
        pnlTop.Controls.Add(lblSub);
        pnlTop.Controls.Add(lblTitle);

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(16, 10);
        lblTitle.Text = "🔔  THÔNG BÁO & CẢNH BÁO KHẨN CẤP";

        lblSub.AutoSize = true;
        lblSub.Font = new Font("Segoe UI", 9F);
        lblSub.ForeColor = Color.FromArgb(191, 219, 254);
        lblSub.Location = new Point(18, 36);
        lblSub.Text = "Các tin báo khẩn cấp được tô đỏ để cán bộ tiếp nhận và xử lý ngay.";

        pnlActions.BackColor = Color.FromArgb(248, 250, 252);
        pnlActions.Dock = DockStyle.Top;
        pnlActions.Padding = new Padding(14, 8, 14, 8);
        pnlActions.Size = new Size(920, 50);
        pnlActions.Controls.Add(chkChuaDoc);
        pnlActions.Controls.Add(btnLamMoi);
        pnlActions.Controls.Add(btnDanhDauDoc);
        pnlActions.Controls.Add(btnDocTatCa);
        pnlActions.Controls.Add(btnXuLyKhanCap);

        chkChuaDoc.AutoSize = true;
        chkChuaDoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkChuaDoc.Location = new Point(16, 14);
        chkChuaDoc.Text = "Chỉ hiện chưa đọc";

        btnLamMoi.BackColor = Color.White;
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnLamMoi.Location = new Point(180, 9);
        btnLamMoi.Size = new Size(105, 32);
        btnLamMoi.Text = "🔄 Làm mới";

        btnDanhDauDoc.BackColor = Color.FromArgb(37, 99, 235);
        btnDanhDauDoc.FlatAppearance.BorderSize = 0;
        btnDanhDauDoc.FlatStyle = FlatStyle.Flat;
        btnDanhDauDoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDanhDauDoc.ForeColor = Color.White;
        btnDanhDauDoc.Location = new Point(295, 9);
        btnDanhDauDoc.Size = new Size(155, 32);
        btnDanhDauDoc.Text = "✓ Đánh dấu đã đọc";

        btnDocTatCa.BackColor = Color.FromArgb(15, 118, 110);
        btnDocTatCa.FlatAppearance.BorderSize = 0;
        btnDocTatCa.FlatStyle = FlatStyle.Flat;
        btnDocTatCa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDocTatCa.ForeColor = Color.White;
        btnDocTatCa.Location = new Point(460, 9);
        btnDocTatCa.Size = new Size(155, 32);
        btnDocTatCa.Text = "✓✓ Đọc tất cả";

        btnXuLyKhanCap.BackColor = Color.FromArgb(220, 38, 38);
        btnXuLyKhanCap.FlatAppearance.BorderSize = 0;
        btnXuLyKhanCap.FlatStyle = FlatStyle.Flat;
        btnXuLyKhanCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnXuLyKhanCap.ForeColor = Color.White;
        btnXuLyKhanCap.Location = new Point(625, 9);
        btnXuLyKhanCap.Size = new Size(215, 32);
        btnXuLyKhanCap.Text = "🚨 Tiếp nhận & Xử lý ngay";

        dgvThongBao.AllowUserToAddRows = false;
        dgvThongBao.AllowUserToDeleteRows = false;
        dgvThongBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvThongBao.BackgroundColor = Color.White;
        dgvThongBao.BorderStyle = BorderStyle.None;
        dgvThongBao.Dock = DockStyle.Fill;
        dgvThongBao.MultiSelect = false;
        dgvThongBao.ReadOnly = true;
        dgvThongBao.RowHeadersVisible = false;
        dgvThongBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        pnlBottom.BackColor = Color.FromArgb(248, 250, 252);
        pnlBottom.Dock = DockStyle.Bottom;
        pnlBottom.Size = new Size(920, 48);
        pnlBottom.Controls.Add(lblStatus);
        pnlBottom.Controls.Add(btnDong);

        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.Location = new Point(16, 15);
        lblStatus.Text = "Đang sẵn sàng.";

        btnDong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnDong.BackColor = Color.FromArgb(226, 232, 240);
        btnDong.FlatStyle = FlatStyle.Flat;
        btnDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDong.Location = new Point(804, 8);
        btnDong.Size = new Size(100, 32);
        btnDong.Text = "Đóng";

        ClientSize = new Size(920, 560);
        MinimumSize = new Size(820, 460);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thông báo hệ thống";
        Controls.Add(dgvThongBao);
        Controls.Add(pnlActions);
        Controls.Add(pnlTop);
        Controls.Add(pnlBottom);

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlActions.ResumeLayout(false);
        pnlActions.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvThongBao).EndInit();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        ResumeLayout(false);
    }
}
