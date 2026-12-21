#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmTheoDoiTinBao
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblHeadTitle = null!;
    private Label lblHeadSub = null!;
    private FlowLayoutPanel toolbar = null!;
    private Label lblMaTin = null!;
    private TextBox txtMaTin = null!;
    private Label lblSdt = null!;
    private TextBox txtSdt = null!;
    private Button btnTraCuu = null!;
    private Label lblNotice = null!;
    private FlowLayoutPanel pnlResults = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblHeadTitle = new Label();
        lblHeadSub = new Label();
        toolbar = new FlowLayoutPanel();
        lblMaTin = new Label();
        txtMaTin = new TextBox();
        lblSdt = new Label();
        txtSdt = new TextBox();
        btnTraCuu = new Button();
        lblNotice = new Label();
        pnlResults = new FlowLayoutPanel();

        pnlHeader.SuspendLayout();
        toolbar.SuspendLayout();
        SuspendLayout();

        pnlHeader.BackColor = Color.FromArgb(13, 39, 77);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 70;
        pnlHeader.Padding = new Padding(18, 10, 18, 8);
        pnlHeader.Controls.Add(lblHeadTitle);
        pnlHeader.Controls.Add(lblHeadSub);

        lblHeadTitle.AutoSize = true;
        lblHeadTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblHeadTitle.ForeColor = Color.White;
        lblHeadTitle.Location = new Point(18, 10);
        lblHeadTitle.Text = "THEO DÕI TIẾN TRÌNH XỬ LÝ TIN BÁO";

        lblHeadSub.AutoSize = true;
        lblHeadSub.Font = new Font("Segoe UI", 9F);
        lblHeadSub.ForeColor = Color.FromArgb(245, 158, 11);
        lblHeadSub.Location = new Point(20, 38);
        lblHeadSub.Text = "Nhập mã tin báo (TB000001) hoặc số điện thoại để xem tiến độ xử lý & phản hồi từ cán bộ.";

        toolbar.BackColor = Color.White;
        toolbar.Dock = DockStyle.Top;
        toolbar.Height = 58;
        toolbar.Padding = new Padding(14, 12, 14, 8);
        toolbar.WrapContents = true;
        toolbar.AutoSize = true;
        toolbar.Controls.Add(lblMaTin);
        toolbar.Controls.Add(txtMaTin);
        toolbar.Controls.Add(lblSdt);
        toolbar.Controls.Add(txtSdt);
        toolbar.Controls.Add(btnTraCuu);
        toolbar.Controls.Add(lblNotice);

        lblMaTin.AutoSize = true; lblMaTin.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblMaTin.Margin = new Padding(2, 6, 4, 0); lblMaTin.Text = "Mã tin:";
        txtMaTin.MaxLength = 15; txtMaTin.PlaceholderText = "VD: TB000001"; txtMaTin.Width = 170;
        lblSdt.AutoSize = true; lblSdt.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblSdt.Margin = new Padding(10, 6, 4, 0); lblSdt.Text = "Số điện thoại:";
        txtSdt.MaxLength = 15; txtSdt.PlaceholderText = "Hoặc SĐT người gửi"; txtSdt.Width = 170;

        btnTraCuu.AutoSize = true;
        btnTraCuu.BackColor = Color.FromArgb(13, 39, 77);
        btnTraCuu.FlatAppearance.BorderSize = 0;
        btnTraCuu.FlatStyle = FlatStyle.Flat;
        btnTraCuu.ForeColor = Color.White;
        btnTraCuu.Padding = new Padding(12, 6, 12, 6);
        btnTraCuu.Text = "🔍 TRA CỨU TIẾN TRÌNH";

        lblNotice.AutoSize = true;
        lblNotice.ForeColor = Color.FromArgb(100, 116, 139);
        lblNotice.Padding = new Padding(8, 7, 0, 0);

        pnlResults.AutoScroll = true;
        pnlResults.BackColor = Color.FromArgb(243, 246, 250);
        pnlResults.Dock = DockStyle.Fill;
        pnlResults.FlowDirection = FlowDirection.TopDown;
        pnlResults.Padding = new Padding(16);
        pnlResults.WrapContents = false;

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(964, 641);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(760, 520);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Theo dõi trạng thái tin báo (Task 10.4)";
        Controls.Add(pnlResults);
        Controls.Add(toolbar);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        ResumeLayout(false);
    }
}
