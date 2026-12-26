#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmThongKeBaoCao
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblHeaderTitle = null!;
    private Label lblHeaderSub = null!;
    private FlowLayoutPanel toolbar = null!;
    private Label lblTuNgay = null!;
    private DateTimePicker dtpTuNgay = null!;
    private Label lblDenNgay = null!;
    private DateTimePicker dtpDenNgay = null!;
    private Label lblDiaBan = null!;
    private TextBox txtDiaBan = null!;
    private Button btnLoc = null!;
    private Button btnReset = null!;
    private Label lblStatus = null!;
    private TableLayoutPanel kpiRow = null!;
    private Panel pnlKpi1 = null!;
    private Label lblKpi1Title = null!;
    private Label lblKpiTinBao = null!;
    private Panel pnlKpi2 = null!;
    private Label lblKpi2Title = null!;
    private Label lblKpiThiThe = null!;
    private Panel pnlKpi3 = null!;
    private Label lblKpi3Title = null!;
    private Label lblKpiMatTich = null!;
    private Panel pnlKpi4 = null!;
    private Label lblKpi4Title = null!;
    private Label lblKpiTyLe = null!;
    private Panel bodyWrap = null!;
    private TabControl tabs = null!;
    private TabPage tab1 = null!;
    private TabPage tab2 = null!;
    private TabPage tab3 = null!;
    private DataGridView gridBreakdown = null!;
    private DataGridView gridDiaBan = null!;
    private DataGridView gridChuaXacDinh = null!;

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
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        lblDiaBan = new Label();
        txtDiaBan = new TextBox();
        btnLoc = new Button();
        btnReset = new Button();
        lblStatus = new Label();
        kpiRow = new TableLayoutPanel();
        pnlKpi1 = new Panel();
        lblKpi1Title = new Label();
        lblKpiTinBao = new Label();
        pnlKpi2 = new Panel();
        lblKpi2Title = new Label();
        lblKpiThiThe = new Label();
        pnlKpi3 = new Panel();
        lblKpi3Title = new Label();
        lblKpiMatTich = new Label();
        pnlKpi4 = new Panel();
        lblKpi4Title = new Label();
        lblKpiTyLe = new Label();
        bodyWrap = new Panel();
        tabs = new TabControl();
        tab1 = new TabPage();
        tab2 = new TabPage();
        tab3 = new TabPage();
        gridBreakdown = new DataGridView();
        gridDiaBan = new DataGridView();
        gridChuaXacDinh = new DataGridView();

        pnlHeader.SuspendLayout();
        toolbar.SuspendLayout();
        kpiRow.SuspendLayout();
        pnlKpi1.SuspendLayout();
        pnlKpi2.SuspendLayout();
        pnlKpi3.SuspendLayout();
        pnlKpi4.SuspendLayout();
        bodyWrap.SuspendLayout();
        tabs.SuspendLayout();
        tab1.SuspendLayout();
        tab2.SuspendLayout();
        tab3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridBreakdown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridDiaBan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridChuaXacDinh).BeginInit();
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
        lblHeaderTitle.Text = "THỐNG KÊ CHUYÊN ĐỀ: TIN BÁO, THI THỂ & TỶ LỆ XÁC MINH";

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new Font("Segoe UI", 8.8F);
        lblHeaderSub.ForeColor = Color.FromArgb(245, 158, 11);
        lblHeaderSub.Location = new Point(20, 38);
        lblHeaderSub.Text = "Lọc theo khoảng thời gian & địa bàn; đối chiếu thi thể đã/chưa xác định danh tính, người mất tích và tỷ lệ xác minh khớp.";

        toolbar.BackColor = Color.White;
        toolbar.Dock = DockStyle.Top;
        toolbar.Height = 58;
        toolbar.Padding = new Padding(14, 12, 14, 8);
        toolbar.WrapContents = true;
        toolbar.AutoSize = true;
        toolbar.Controls.Add(lblTuNgay);
        toolbar.Controls.Add(dtpTuNgay);
        toolbar.Controls.Add(lblDenNgay);
        toolbar.Controls.Add(dtpDenNgay);
        toolbar.Controls.Add(lblDiaBan);
        toolbar.Controls.Add(txtDiaBan);
        toolbar.Controls.Add(btnLoc);
        toolbar.Controls.Add(btnReset);
        toolbar.Controls.Add(lblStatus);

        lblTuNgay.AutoSize = true;
        lblTuNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTuNgay.Margin = new Padding(2, 6, 4, 0);
        lblTuNgay.Text = "Từ ngày:";

        dtpTuNgay.Format = DateTimePickerFormat.Short;
        dtpTuNgay.ShowCheckBox = true;
        dtpTuNgay.Width = 115;

        lblDenNgay.AutoSize = true;
        lblDenNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDenNgay.Margin = new Padding(8, 6, 4, 0);
        lblDenNgay.Text = "Đến ngày:";

        dtpDenNgay.Format = DateTimePickerFormat.Short;
        dtpDenNgay.ShowCheckBox = true;
        dtpDenNgay.Width = 115;

        lblDiaBan.AutoSize = true;
        lblDiaBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDiaBan.Margin = new Padding(8, 6, 4, 0);
        lblDiaBan.Text = "Địa bàn:";

        txtDiaBan.PlaceholderText = "Tỉnh/TP hoặc Quận/Huyện...";
        txtDiaBan.Width = 190;

        btnLoc.AutoSize = true;
        btnLoc.BackColor = Color.FromArgb(13, 39, 77);
        btnLoc.FlatAppearance.BorderSize = 0;
        btnLoc.FlatStyle = FlatStyle.Flat;
        btnLoc.ForeColor = Color.White;
        btnLoc.Padding = new Padding(12, 6, 12, 6);
        btnLoc.Text = "📊 THỐNG KÊ";

        btnReset.AutoSize = true;
        btnReset.BackColor = Color.FromArgb(233, 239, 247);
        btnReset.FlatAppearance.BorderSize = 0;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.ForeColor = Color.FromArgb(13, 39, 77);
        btnReset.Padding = new Padding(10, 6, 10, 6);
        btnReset.Text = "Đặt lại";

        lblStatus.AutoSize = true;
        lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
        lblStatus.Padding = new Padding(8, 7, 0, 0);

        kpiRow.BackColor = Color.FromArgb(243, 246, 250);
        kpiRow.ColumnCount = 4;
        kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiRow.Dock = DockStyle.Top;
        kpiRow.Height = 86;
        kpiRow.Padding = new Padding(12, 8, 12, 4);
        kpiRow.RowCount = 1;
        kpiRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kpiRow.Controls.Add(pnlKpi1, 0, 0);
        kpiRow.Controls.Add(pnlKpi2, 1, 0);
        kpiRow.Controls.Add(pnlKpi3, 2, 0);
        kpiRow.Controls.Add(pnlKpi4, 3, 0);

        pnlKpi1.BackColor = Color.White; pnlKpi1.Dock = DockStyle.Fill; pnlKpi1.Margin = new Padding(4); pnlKpi1.Padding = new Padding(12, 8, 12, 8);
        pnlKpi1.Controls.Add(lblKpiTinBao); pnlKpi1.Controls.Add(lblKpi1Title);
        lblKpi1Title.Dock = DockStyle.Top; lblKpi1Title.Font = new Font("Segoe UI", 8F, FontStyle.Bold); lblKpi1Title.ForeColor = Color.FromArgb(100, 116, 139); lblKpi1Title.Height = 20; lblKpi1Title.Text = "TỔNG TIN BÁO";
        lblKpiTinBao.Dock = DockStyle.Fill; lblKpiTinBao.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblKpiTinBao.ForeColor = Color.FromArgb(29, 99, 220);

        pnlKpi2.BackColor = Color.White; pnlKpi2.Dock = DockStyle.Fill; pnlKpi2.Margin = new Padding(4); pnlKpi2.Padding = new Padding(12, 8, 12, 8);
        pnlKpi2.Controls.Add(lblKpiThiThe); pnlKpi2.Controls.Add(lblKpi2Title);
        lblKpi2Title.Dock = DockStyle.Top; lblKpi2Title.Font = new Font("Segoe UI", 8F, FontStyle.Bold); lblKpi2Title.ForeColor = Color.FromArgb(100, 116, 139); lblKpi2Title.Height = 20; lblKpi2Title.Text = "THI THỂ CHƯA XÁC ĐỊNH / TỔNG";
        lblKpiThiThe.Dock = DockStyle.Fill; lblKpiThiThe.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblKpiThiThe.ForeColor = Color.FromArgb(217, 119, 6);

        pnlKpi3.BackColor = Color.White; pnlKpi3.Dock = DockStyle.Fill; pnlKpi3.Margin = new Padding(4); pnlKpi3.Padding = new Padding(12, 8, 12, 8);
        pnlKpi3.Controls.Add(lblKpiMatTich); pnlKpi3.Controls.Add(lblKpi3Title);
        lblKpi3Title.Dock = DockStyle.Top; lblKpi3Title.Font = new Font("Segoe UI", 8F, FontStyle.Bold); lblKpi3Title.ForeColor = Color.FromArgb(100, 116, 139); lblKpi3Title.Height = 20; lblKpi3Title.Text = "MẤT TÍCH ĐANG TÌM / TÌM THẤY";
        lblKpiMatTich.Dock = DockStyle.Fill; lblKpiMatTich.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblKpiMatTich.ForeColor = Color.FromArgb(13, 39, 77);

        pnlKpi4.BackColor = Color.White; pnlKpi4.Dock = DockStyle.Fill; pnlKpi4.Margin = new Padding(4); pnlKpi4.Padding = new Padding(12, 8, 12, 8);
        pnlKpi4.Controls.Add(lblKpiTyLe); pnlKpi4.Controls.Add(lblKpi4Title);
        lblKpi4Title.Dock = DockStyle.Top; lblKpi4Title.Font = new Font("Segoe UI", 8F, FontStyle.Bold); lblKpi4Title.ForeColor = Color.FromArgb(100, 116, 139); lblKpi4Title.Height = 20; lblKpi4Title.Text = "TỶ LỆ XÁC MINH KHỚP";
        lblKpiTyLe.Dock = DockStyle.Fill; lblKpiTyLe.Font = new Font("Segoe UI", 14F, FontStyle.Bold); lblKpiTyLe.ForeColor = Color.FromArgb(5, 150, 105);

        bodyWrap.BackColor = Color.FromArgb(243, 246, 250);
        bodyWrap.Dock = DockStyle.Fill;
        bodyWrap.Padding = new Padding(12);
        bodyWrap.Controls.Add(tabs);

        tabs.Dock = DockStyle.Fill;
        tabs.Padding = new Point(12, 6);
        tabs.Controls.Add(tab1);
        tabs.Controls.Add(tab2);
        tabs.Controls.Add(tab3);

        tab1.Text = "Phân bố Tin báo / Thi thể / Mất tích";
        tab1.Controls.Add(gridBreakdown);
        tab2.Text = "Thống kê theo Địa bàn";
        tab2.Controls.Add(gridDiaBan);
        tab3.Text = "Thi thể chưa xác định danh tính";
        tab3.Controls.Add(gridChuaXacDinh);

        foreach (var g in new[] { gridBreakdown, gridDiaBan, gridChuaXacDinh })
        {
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AutoGenerateColumns = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.Dock = DockStyle.Fill;
            g.EnableHeadersVisualStyles = false;
            g.ReadOnly = true;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1264, 781);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(980, 640);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Báo cáo Thống kê Chuyên đề (Task 11.3)";
        Controls.Add(bodyWrap);
        Controls.Add(kpiRow);
        Controls.Add(toolbar);
        Controls.Add(pnlHeader);

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        toolbar.ResumeLayout(false);
        toolbar.PerformLayout();
        kpiRow.ResumeLayout(false);
        pnlKpi1.ResumeLayout(false);
        pnlKpi2.ResumeLayout(false);
        pnlKpi3.ResumeLayout(false);
        pnlKpi4.ResumeLayout(false);
        bodyWrap.ResumeLayout(false);
        tabs.ResumeLayout(false);
        tab1.ResumeLayout(false);
        tab2.ResumeLayout(false);
        tab3.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridBreakdown).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridDiaBan).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridChuaXacDinh).EndInit();
        ResumeLayout(false);
    }
}
