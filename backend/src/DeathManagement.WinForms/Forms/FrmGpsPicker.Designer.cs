#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmGpsPicker
{
    private System.ComponentModel.IContainer? components = null;

    private Panel header = null!;
    private Label lblHeadTitle = null!;
    private Label lblHeadSub = null!;
    private Panel content = null!;
    private FlowLayoutPanel rowSearch = null!;
    private TextBox txtQuery = null!;
    private Button btnFindAddress = null!;
    private FlowLayoutPanel rowActions = null!;
    private Button btnGetGps = null!;
    private Button btnOpenMap = null!;
    private TableLayoutPanel grid = null!;
    private Label lblLat = null!;
    private TextBox txtLat = null!;
    private Label lblLon = null!;
    private TextBox txtLon = null!;
    private Label lblTinh = null!;
    private TextBox txtTinh = null!;
    private Label lblHuyen = null!;
    private TextBox txtHuyen = null!;
    private Label lblXa = null!;
    private TextBox txtXa = null!;
    private Label lblCuThe = null!;
    private TextBox txtCuThe = null!;
    private Label lblStatus = null!;
    private FlowLayoutPanel footer = null!;
    private Button btnConfirm = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        header = new Panel();
        lblHeadTitle = new Label();
        lblHeadSub = new Label();
        content = new Panel();
        rowSearch = new FlowLayoutPanel();
        txtQuery = new TextBox();
        btnFindAddress = new Button();
        rowActions = new FlowLayoutPanel();
        btnGetGps = new Button();
        btnOpenMap = new Button();
        grid = new TableLayoutPanel();
        lblLat = new Label();
        txtLat = new TextBox();
        lblLon = new Label();
        txtLon = new TextBox();
        lblTinh = new Label();
        txtTinh = new TextBox();
        lblHuyen = new Label();
        txtHuyen = new TextBox();
        lblXa = new Label();
        txtXa = new TextBox();
        lblCuThe = new Label();
        txtCuThe = new TextBox();
        lblStatus = new Label();
        footer = new FlowLayoutPanel();
        btnConfirm = new Button();
        btnCancel = new Button();

        header.SuspendLayout();
        content.SuspendLayout();
        rowSearch.SuspendLayout();
        rowActions.SuspendLayout();
        grid.SuspendLayout();
        footer.SuspendLayout();
        SuspendLayout();

        header.BackColor = Color.FromArgb(13, 39, 77);
        header.Dock = DockStyle.Top;
        header.Height = 58;
        header.Padding = new Padding(16, 8, 16, 8);
        header.Controls.Add(lblHeadTitle);
        header.Controls.Add(lblHeadSub);

        lblHeadTitle.AutoSize = true;
        lblHeadTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHeadTitle.ForeColor = Color.White;
        lblHeadTitle.Location = new Point(16, 10);
        lblHeadTitle.Text = "ĐỊNH VỊ TỌA ĐỘ GPS & CHUẨN HÓA ĐỊA CHỈ";

        lblHeadSub.AutoSize = true;
        lblHeadSub.Font = new Font("Segoe UI", 8.5F);
        lblHeadSub.ForeColor = Color.FromArgb(245, 158, 11);
        lblHeadSub.Location = new Point(16, 34);
        lblHeadSub.Text = "Bắt GPS từ thiết bị Windows hoặc tìm tọa độ chính xác theo địa điểm xảy ra.";

        content.BackColor = Color.White;
        content.Dock = DockStyle.Fill;
        content.Padding = new Padding(16);
        content.Controls.Add(lblStatus);
        content.Controls.Add(grid);
        content.Controls.Add(rowActions);
        content.Controls.Add(rowSearch);

        rowSearch.Dock = DockStyle.Top;
        rowSearch.Height = 66;
        rowSearch.WrapContents = false;
        rowSearch.Controls.Add(txtQuery);
        rowSearch.Controls.Add(btnFindAddress);

        txtQuery.PlaceholderText = "Nhập địa chỉ cần tìm tọa độ (VD: Bến Thành, Quận 1, TP.HCM)...";
        txtQuery.Width = 360;

        btnFindAddress.AutoSize = true;
        btnFindAddress.BackColor = Color.FromArgb(29, 99, 220);
        btnFindAddress.FlatAppearance.BorderSize = 0;
        btnFindAddress.FlatStyle = FlatStyle.Flat;
        btnFindAddress.ForeColor = Color.White;
        btnFindAddress.Padding = new Padding(10, 5, 10, 5);
        btnFindAddress.Text = "🔍 Tìm từ địa chỉ";

        rowActions.Dock = DockStyle.Top;
        rowActions.Height = 66;
        rowActions.Padding = new Padding(0, 4, 0, 4);
        rowActions.WrapContents = false;
        rowActions.Controls.Add(btnGetGps);
        rowActions.Controls.Add(btnOpenMap);

        btnGetGps.AutoSize = true;
        btnGetGps.BackColor = Color.FromArgb(15, 118, 110);
        btnGetGps.FlatAppearance.BorderSize = 0;
        btnGetGps.FlatStyle = FlatStyle.Flat;
        btnGetGps.ForeColor = Color.White;
        btnGetGps.Padding = new Padding(10, 5, 10, 5);
        btnGetGps.Text = "📡 Bắt GPS thiết bị";

        btnOpenMap.AutoSize = true;
        btnOpenMap.BackColor = Color.FromArgb(233, 239, 247);
        btnOpenMap.FlatAppearance.BorderSize = 0;
        btnOpenMap.FlatStyle = FlatStyle.Flat;
        btnOpenMap.ForeColor = Color.FromArgb(13, 39, 77);
        btnOpenMap.Padding = new Padding(10, 5, 10, 5);
        btnOpenMap.Text = "🗺️ Xem trên Bản đồ";

        grid.ColumnCount = 4;
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        grid.Dock = DockStyle.Top;
        grid.Height = 195;
        grid.Padding = new Padding(0, 8, 0, 4);
        grid.RowCount = 4;
        for (int i = 0; i < 4; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lblLat.AutoSize = true; lblLat.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblLat.Margin = new Padding(0, 6, 0, 0); lblLat.Text = "Vĩ độ (Lat):";
        txtLat.PlaceholderText = "Vĩ độ (VD: 10.776889)"; txtLat.Width = 140;
        lblLon.AutoSize = true; lblLon.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblLon.Margin = new Padding(8, 6, 0, 0); lblLon.Text = "Kinh độ (Lon):";
        txtLon.PlaceholderText = "Kinh độ (VD: 106.700806)"; txtLon.Width = 140;
        lblTinh.AutoSize = true; lblTinh.Margin = new Padding(0, 6, 0, 0); lblTinh.Text = "Tỉnh / Thành phố:";
        txtTinh.Width = 175;
        lblHuyen.AutoSize = true; lblHuyen.Margin = new Padding(8, 6, 0, 0); lblHuyen.Text = "Quận / Huyện:";
        txtHuyen.Width = 175;
        lblXa.AutoSize = true; lblXa.Margin = new Padding(0, 6, 0, 0); lblXa.Text = "Xã / Phường:";
        txtXa.Width = 175;
        lblCuThe.AutoSize = true; lblCuThe.Margin = new Padding(0, 6, 0, 0); lblCuThe.Text = "Địa chỉ cụ thể:";
        txtCuThe.Width = 380;

        grid.Controls.Add(lblLat, 0, 0);
        grid.Controls.Add(txtLat, 1, 0);
        grid.Controls.Add(lblLon, 2, 0);
        grid.Controls.Add(txtLon, 3, 0);
        grid.Controls.Add(lblTinh, 0, 1);
        grid.Controls.Add(txtTinh, 1, 1);
        grid.Controls.Add(lblHuyen, 2, 1);
        grid.Controls.Add(txtHuyen, 3, 1);
        grid.Controls.Add(lblXa, 0, 2);
        grid.Controls.Add(txtXa, 1, 2);
        grid.Controls.Add(lblCuThe, 0, 3);
        grid.SetColumnSpan(txtCuThe, 3);
        grid.Controls.Add(txtCuThe, 1, 3);

        lblStatus.Dock = DockStyle.Top;
        lblStatus.ForeColor = Color.FromArgb(13, 39, 77);
        lblStatus.Height = 44;
        lblStatus.Padding = new Padding(4, 6, 4, 4);

        footer.BackColor = Color.FromArgb(243, 246, 250);
        footer.Dock = DockStyle.Bottom;
        footer.FlowDirection = FlowDirection.RightToLeft;
        footer.Height = 66;
        footer.Padding = new Padding(16, 8, 16, 8);
        footer.Controls.Add(btnConfirm);
        footer.Controls.Add(btnCancel);

        btnConfirm.AutoSize = true;
        btnConfirm.BackColor = Color.FromArgb(13, 39, 77);
        btnConfirm.FlatAppearance.BorderSize = 0;
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.ForeColor = Color.White;
        btnConfirm.Padding = new Padding(14, 6, 14, 6);
        btnConfirm.Text = "✅ Xác nhận vị trí";

        btnCancel.AutoSize = true;
        btnCancel.BackColor = Color.FromArgb(233, 239, 247);
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(15, 23, 42);
        btnCancel.Padding = new Padding(12, 6, 12, 6);
        btnCancel.Text = "Hủy";

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(680, 510);
        MinimumSize = new Size(720, 580);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Định vị GPS & Chuẩn hóa Địa chỉ GIS";
        Controls.Add(content);
        Controls.Add(footer);
        Controls.Add(header);

        header.ResumeLayout(false);
        header.PerformLayout();
        content.ResumeLayout(false);
        rowSearch.ResumeLayout(false);
        rowSearch.PerformLayout();
        rowActions.ResumeLayout(false);
        rowActions.PerformLayout();
        grid.ResumeLayout(false);
        grid.PerformLayout();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        ResumeLayout(false);
    }
}
