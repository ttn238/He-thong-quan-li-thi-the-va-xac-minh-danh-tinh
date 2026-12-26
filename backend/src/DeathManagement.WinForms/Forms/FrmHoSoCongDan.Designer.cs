#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmHoSoCongDan
{
    private System.ComponentModel.IContainer? components = null;

    private FlowLayoutPanel top = null!;
    private Label lblTuKhoa = null!;
    private TextBox txtSearch = null!;
    private Label lblGioiTinh = null!;
    private ComboBox cboGioiTinh = null!;
    private Label lblTrangThai = null!;
    private ComboBox cboTrangThai = null!;
    private Button btnTim = null!;
    private Label lblThiThe = null!;
    private ComboBox cboThiThe = null!;
    private Button btnDoiChieu = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Panel right = null!;
    private PictureBox picAnh = null!;
    private Panel detailBox = null!;
    private Label lblChiTiet = null!;
    private Panel left = null!;
    private Label lblMatchInfo = null!;
    private DataGridView dgv = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        top = new FlowLayoutPanel();
        lblTuKhoa = new Label();
        txtSearch = new TextBox();
        lblGioiTinh = new Label();
        cboGioiTinh = new ComboBox();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        btnTim = new Button();
        lblThiThe = new Label();
        cboThiThe = new ComboBox();
        btnDoiChieu = new Button();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        right = new Panel();
        picAnh = new PictureBox();
        detailBox = new Panel();
        lblChiTiet = new Label();
        left = new Panel();
        lblMatchInfo = new Label();
        dgv = new DataGridView();

        top.SuspendLayout();
        right.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAnh).BeginInit();
        detailBox.SuspendLayout();
        left.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        SuspendLayout();

        top.BackColor = Color.White;
        top.Dock = DockStyle.Top;
        top.Height = 46;
        top.Padding = new Padding(10, 8, 10, 6);
        top.WrapContents = true;
        top.AutoSize = true;
        top.SetFlowBreak(btnTim, true);
        top.SetFlowBreak(btnDoiChieu, true);
        top.Controls.Add(lblTuKhoa);
        top.Controls.Add(txtSearch);
        top.Controls.Add(lblGioiTinh);
        top.Controls.Add(cboGioiTinh);
        top.Controls.Add(lblTrangThai);
        top.Controls.Add(cboTrangThai);
        top.Controls.Add(btnTim);
        top.Controls.Add(lblThiThe);
        top.Controls.Add(cboThiThe);
        top.Controls.Add(btnDoiChieu);
        top.Controls.Add(btnThem);
        top.Controls.Add(btnSua);
        top.Controls.Add(btnXoa);

        lblTuKhoa.AutoSize = true; lblTuKhoa.Margin = new Padding(0, 6, 6, 0); lblTuKhoa.Text = "Từ khóa:";
        txtSearch.PlaceholderText = "Tìm CCCD, họ tên, quê quán, đặc điểm..."; txtSearch.Width = 260;
        lblGioiTinh.AutoSize = true; lblGioiTinh.Margin = new Padding(10, 6, 6, 0); lblGioiTinh.Text = "Giới tính:";
        cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList; cboGioiTinh.Width = 95;
        lblTrangThai.AutoSize = true; lblTrangThai.Margin = new Padding(10, 6, 6, 0); lblTrangThai.Text = "Trạng thái:";
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList; cboTrangThai.Width = 120;

        btnTim.BackColor = Color.FromArgb(21, 101, 192);
        btnTim.FlatAppearance.BorderSize = 0;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.ForeColor = Color.White;
        btnTim.Margin = new Padding(6, 0, 0, 0);
        btnTim.Size = new Size(100, 30);
        btnTim.Text = "🔍 Tìm kiếm";

        lblThiThe.AutoSize = true; lblThiThe.Margin = new Padding(14, 6, 6, 0); lblThiThe.Text = "Thi thể:";
        cboThiThe.DropDownStyle = ComboBoxStyle.DropDownList; cboThiThe.Width = 260;

        btnDoiChieu.BackColor = Color.FromArgb(15, 118, 110);
        btnDoiChieu.FlatAppearance.BorderSize = 0;
        btnDoiChieu.FlatStyle = FlatStyle.Flat;
        btnDoiChieu.ForeColor = Color.White;
        btnDoiChieu.Margin = new Padding(6, 0, 0, 0);
        btnDoiChieu.Size = new Size(145, 30);
        btnDoiChieu.Text = "⚖️ Đối chiếu thi thể";

        btnThem.BackColor = Color.FromArgb(22, 163, 74);
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.ForeColor = Color.White;
        btnThem.Margin = new Padding(0, 6, 8, 0);
        btnThem.Size = new Size(118, 30);
        btnThem.Text = "+ Thêm CCCD";

        btnSua.BackColor = Color.FromArgb(217, 119, 6);
        btnSua.FlatAppearance.BorderSize = 0;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.ForeColor = Color.White;
        btnSua.Margin = new Padding(0, 6, 8, 0);
        btnSua.Size = new Size(110, 30);
        btnSua.Text = "✏ Sửa CCCD";

        btnXoa.BackColor = Color.FromArgb(220, 38, 38);
        btnXoa.FlatAppearance.BorderSize = 0;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.ForeColor = Color.White;
        btnXoa.Margin = new Padding(0, 6, 0, 0);
        btnXoa.Size = new Size(110, 30);
        btnXoa.Text = "🗑 Xóa CCCD";

        right.BackColor = Color.White;
        right.Dock = DockStyle.Right;
        right.Padding = new Padding(12);
        right.Width = 360;
        right.Controls.Add(detailBox);
        right.Controls.Add(picAnh);

        picAnh.BackColor = Color.White;
        picAnh.BorderStyle = BorderStyle.FixedSingle;
        picAnh.Dock = DockStyle.Top;
        picAnh.Height = 250;
        picAnh.SizeMode = PictureBoxSizeMode.Zoom;

        detailBox.Dock = DockStyle.Fill;
        detailBox.Padding = new Padding(0, 10, 0, 0);
        detailBox.Controls.Add(lblChiTiet);

        lblChiTiet.Dock = DockStyle.Fill;
        lblChiTiet.Font = new Font("Segoe UI", 9.5F);

        left.Dock = DockStyle.Fill;
        left.Padding = new Padding(10);
        left.Controls.Add(dgv);
        left.Controls.Add(lblMatchInfo);

        lblMatchInfo.Dock = DockStyle.Top;
        lblMatchInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblMatchInfo.ForeColor = Color.FromArgb(15, 43, 77);
        lblMatchInfo.Height = 32;

        dgv.AllowUserToAddRows = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.Dock = DockStyle.Fill;
        dgv.MultiSelect = false;
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1180, 660);
        Font = new Font("Segoe UI", 9F);
        Text = "Kho Hồ sơ Công dân (CCCD) & Đối chiếu nhận dạng";
        Controls.Add(left);
        Controls.Add(right);
        Controls.Add(top);

        top.ResumeLayout(false);
        top.PerformLayout();
        right.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAnh).EndInit();
        detailBox.ResumeLayout(false);
        left.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        ResumeLayout(false);
    }
}
