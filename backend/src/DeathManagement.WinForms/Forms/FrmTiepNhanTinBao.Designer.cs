#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmTiepNhanTinBao
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.Label lblTrangThai = null!;
    private System.Windows.Forms.FlowLayoutPanel flowNut = null!;
    private System.Windows.Forms.Button btnGui = null!;
    private System.Windows.Forms.Button btnIn = null!;
    private System.Windows.Forms.Button btnHuy = null!;
    private System.Windows.Forms.Panel pnlBody = null!;
    private System.Windows.Forms.Panel pnlLeft = null!;
    private System.Windows.Forms.GroupBox gbAnh = null!;
    private System.Windows.Forms.PictureBox picHienTruong = null!;
    private System.Windows.Forms.ListView lvAnh = null!;
    private System.Windows.Forms.Label lblTenAnh = null!;
    private System.Windows.Forms.FlowLayoutPanel flowAnh = null!;
    private System.Windows.Forms.Button btnChonAnh = null!;
    private System.Windows.Forms.Button btnWebcam = null!;
    private System.Windows.Forms.Button btnXoaAnh = null!;
    private System.Windows.Forms.Panel pnlLeftSpacer = null!;
    private System.Windows.Forms.GroupBox gbAi = null!;
    private System.Windows.Forms.Label lblAiTrangThai = null!;
    private System.Windows.Forms.Label lblAiOcrTitle = null!;
    private System.Windows.Forms.TextBox txtOcr = null!;
    private System.Windows.Forms.FlowLayoutPanel flowAi = null!;
    private System.Windows.Forms.Button btnPhanTichAi = null!;
    private System.Windows.Forms.Button btnMoKetQuaAi = null!;
    private System.Windows.Forms.Button btnApDung = null!;
    private System.Windows.Forms.Panel pnlBodySpacer = null!;
    private System.Windows.Forms.Panel pnlRight = null!;
    private System.Windows.Forms.GroupBox gbSuViec = null!;
    private System.Windows.Forms.TableLayoutPanel tblSuViec = null!;
    private System.Windows.Forms.TextBox txtTieuDe = null!;
    private System.Windows.Forms.DateTimePicker dtpThoiDiem = null!;
    private System.Windows.Forms.ComboBox cboLoai = null!;
    private System.Windows.Forms.TextBox txtTinhThanh = null!;
    private System.Windows.Forms.TextBox txtQuanHuyen = null!;
    private System.Windows.Forms.TextBox txtXaPhuong = null!;
    private System.Windows.Forms.Panel pnlDiaDiem = null!;
    private System.Windows.Forms.TextBox txtDiaDiem = null!;
    private System.Windows.Forms.Button btnBanDo = null!;
    private System.Windows.Forms.TextBox txtMoTa = null!;
    private System.Windows.Forms.Label lblDem = null!;
    private System.Windows.Forms.Panel pnlRightSpacer = null!;
    private System.Windows.Forms.GroupBox gbNguoiBao = null!;
    private System.Windows.Forms.TableLayoutPanel tblNguoiBao = null!;
    private System.Windows.Forms.CheckBox chkAnDanh = null!;
    private System.Windows.Forms.TextBox txtHoTen = null!;
    private System.Windows.Forms.TextBox txtSdt = null!;
    private System.Windows.Forms.TextBox txtCccd = null!;
    private System.Windows.Forms.ComboBox cboKenh = null!;
    private System.Windows.Forms.ComboBox cboMucDo = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new System.Windows.Forms.Panel();
        lblHeaderTitle = new System.Windows.Forms.Label();
        lblHeaderSub = new System.Windows.Forms.Label();
        pnlBottom = new System.Windows.Forms.Panel();
        lblTrangThai = new System.Windows.Forms.Label();
        flowNut = new System.Windows.Forms.FlowLayoutPanel();
        btnGui = new System.Windows.Forms.Button();
        btnIn = new System.Windows.Forms.Button();
        btnHuy = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.Panel();
        pnlLeft = new System.Windows.Forms.Panel();
        gbAnh = new System.Windows.Forms.GroupBox();
        picHienTruong = new System.Windows.Forms.PictureBox();
        lvAnh = new System.Windows.Forms.ListView();
        lblTenAnh = new System.Windows.Forms.Label();
        flowAnh = new System.Windows.Forms.FlowLayoutPanel();
        btnChonAnh = new System.Windows.Forms.Button();
        btnWebcam = new System.Windows.Forms.Button();
        btnXoaAnh = new System.Windows.Forms.Button();
        pnlLeftSpacer = new System.Windows.Forms.Panel();
        gbAi = new System.Windows.Forms.GroupBox();
        lblAiTrangThai = new System.Windows.Forms.Label();
        lblAiOcrTitle = new System.Windows.Forms.Label();
        txtOcr = new System.Windows.Forms.TextBox();
        flowAi = new System.Windows.Forms.FlowLayoutPanel();
        btnPhanTichAi = new System.Windows.Forms.Button();
        btnMoKetQuaAi = new System.Windows.Forms.Button();
        btnApDung = new System.Windows.Forms.Button();
        pnlBodySpacer = new System.Windows.Forms.Panel();
        pnlRight = new System.Windows.Forms.Panel();
        gbSuViec = new System.Windows.Forms.GroupBox();
        tblSuViec = new System.Windows.Forms.TableLayoutPanel();
        txtTieuDe = new System.Windows.Forms.TextBox();
        dtpThoiDiem = new System.Windows.Forms.DateTimePicker();
        cboLoai = new System.Windows.Forms.ComboBox();
        txtTinhThanh = new System.Windows.Forms.TextBox();
        txtQuanHuyen = new System.Windows.Forms.TextBox();
        txtXaPhuong = new System.Windows.Forms.TextBox();
        pnlDiaDiem = new System.Windows.Forms.Panel();
        txtDiaDiem = new System.Windows.Forms.TextBox();
        btnBanDo = new System.Windows.Forms.Button();
        txtMoTa = new System.Windows.Forms.TextBox();
        lblDem = new System.Windows.Forms.Label();
        pnlRightSpacer = new System.Windows.Forms.Panel();
        gbNguoiBao = new System.Windows.Forms.GroupBox();
        tblNguoiBao = new System.Windows.Forms.TableLayoutPanel();
        chkAnDanh = new System.Windows.Forms.CheckBox();
        txtHoTen = new System.Windows.Forms.TextBox();
        txtSdt = new System.Windows.Forms.TextBox();
        txtCccd = new System.Windows.Forms.TextBox();
        cboKenh = new System.Windows.Forms.ComboBox();
        cboMucDo = new System.Windows.Forms.ComboBox();
        pnlHeader.SuspendLayout();
        pnlBottom.SuspendLayout();
        flowNut.SuspendLayout();
        pnlBody.SuspendLayout();
        pnlLeft.SuspendLayout();
        gbAnh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(picHienTruong)).BeginInit();
        flowAnh.SuspendLayout();
        gbAi.SuspendLayout();
        flowAi.SuspendLayout();
        pnlRight.SuspendLayout();
        gbSuViec.SuspendLayout();
        pnlDiaDiem.SuspendLayout();
        gbNguoiBao.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1200, 52);
        pnlHeader.TabIndex = 0;

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(16, 8);
        lblHeaderTitle.Text = "TIẾP NHẬN TIN BÁO SỰ VIỆC";

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(16, 30);

        // pnlBottom
        pnlBottom.BackColor = System.Drawing.Color.White;
        pnlBottom.Controls.Add(flowNut);
        pnlBottom.Controls.Add(lblTrangThai);
        pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlBottom.Location = new System.Drawing.Point(0, 724);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        pnlBottom.Size = new System.Drawing.Size(1200, 56);
        pnlBottom.TabIndex = 1;

        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblTrangThai.Location = new System.Drawing.Point(12, 20);

        flowNut.Controls.Add(btnGui);
        flowNut.Controls.Add(btnIn);
        flowNut.Controls.Add(btnHuy);
        flowNut.Dock = System.Windows.Forms.DockStyle.Right;
        flowNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        flowNut.Width = 400;
        flowNut.WrapContents = false;

        btnGui.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnGui.Cursor = System.Windows.Forms.Cursors.Hand;
        btnGui.FlatAppearance.BorderSize = 0;
        btnGui.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnGui.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnGui.ForeColor = System.Drawing.Color.White;
        btnGui.Size = new System.Drawing.Size(150, 34);
        btnGui.Text = "GỬI TIN BÁO";
        btnGui.UseVisualStyleBackColor = false;

        btnIn.BackColor = System.Drawing.Color.White;
        btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
        btnIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnIn.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnIn.Size = new System.Drawing.Size(110, 34);
        btnIn.Text = "In Phiếu (F11)";
        btnIn.UseVisualStyleBackColor = false;

        btnHuy.BackColor = System.Drawing.Color.White;
        btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnHuy.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnHuy.Size = new System.Drawing.Size(100, 34);
        btnHuy.Text = "HỦY BỎ";
        btnHuy.UseVisualStyleBackColor = false;

        // pnlBody
        pnlBody.Controls.Add(pnlRight);
        pnlBody.Controls.Add(pnlBodySpacer);
        pnlBody.Controls.Add(pnlLeft);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(0, 52);
        pnlBody.Padding = new System.Windows.Forms.Padding(10);
        pnlBody.Size = new System.Drawing.Size(1200, 672);
        pnlBody.TabIndex = 2;

        // pnlLeft
        pnlLeft.Controls.Add(gbAi);
        pnlLeft.Controls.Add(pnlLeftSpacer);
        pnlLeft.Controls.Add(gbAnh);
        pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
        pnlLeft.Width = 445;

        gbAnh.BackColor = System.Drawing.Color.White;
        gbAnh.Controls.Add(picHienTruong);
        gbAnh.Controls.Add(lvAnh);
        gbAnh.Controls.Add(lblTenAnh);
        gbAnh.Controls.Add(flowAnh);
        gbAnh.Dock = System.Windows.Forms.DockStyle.Top;
        gbAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        gbAnh.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        gbAnh.Height = 365;
        gbAnh.Padding = new System.Windows.Forms.Padding(10);
        gbAnh.Text = "Hình Ảnh Hiện Trường & Phân Tích AI";

        picHienTruong.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
        picHienTruong.Dock = System.Windows.Forms.DockStyle.Fill;
        picHienTruong.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

        lvAnh.Dock = System.Windows.Forms.DockStyle.Bottom;
        lvAnh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lvAnh.FullRowSelect = true;
        lvAnh.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
        lvAnh.Height = 110;
        lvAnh.HideSelection = false;
        lvAnh.MultiSelect = false;
        lvAnh.View = System.Windows.Forms.View.Details;

        lblTenAnh.Dock = System.Windows.Forms.DockStyle.Bottom;
        lblTenAnh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblTenAnh.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTenAnh.Height = 22;
        lblTenAnh.Text = "Chưa chọn ảnh hiện trường";
        lblTenAnh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        flowAnh.Controls.Add(btnChonAnh);
        flowAnh.Controls.Add(btnWebcam);
        flowAnh.Controls.Add(btnXoaAnh);
        flowAnh.Dock = System.Windows.Forms.DockStyle.Bottom;
        flowAnh.Height = 40;
        flowAnh.WrapContents = false;

        btnChonAnh.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnChonAnh.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChonAnh.FlatAppearance.BorderSize = 0;
        btnChonAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChonAnh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnChonAnh.ForeColor = System.Drawing.Color.White;
        btnChonAnh.Size = new System.Drawing.Size(130, 32);
        btnChonAnh.Text = "Chọn / Tải ảnh lên";
        btnChonAnh.UseVisualStyleBackColor = false;

        btnWebcam.BackColor = System.Drawing.Color.White;
        btnWebcam.Cursor = System.Windows.Forms.Cursors.Hand;
        btnWebcam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnWebcam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnWebcam.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnWebcam.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnWebcam.Size = new System.Drawing.Size(120, 32);
        btnWebcam.Text = "Chụp từ Webcam";
        btnWebcam.UseVisualStyleBackColor = false;

        btnXoaAnh.BackColor = System.Drawing.Color.White;
        btnXoaAnh.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXoaAnh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnXoaAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXoaAnh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnXoaAnh.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnXoaAnh.Size = new System.Drawing.Size(80, 32);
        btnXoaAnh.Text = "Xóa ảnh";
        btnXoaAnh.UseVisualStyleBackColor = false;

        pnlLeftSpacer.Dock = System.Windows.Forms.DockStyle.Top;
        pnlLeftSpacer.Height = 8;

        gbAi.BackColor = System.Drawing.Color.White;
        gbAi.Controls.Add(txtOcr);
        gbAi.Controls.Add(flowAi);
        gbAi.Controls.Add(lblAiOcrTitle);
        gbAi.Controls.Add(lblAiTrangThai);
        gbAi.Dock = System.Windows.Forms.DockStyle.Fill;
        gbAi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        gbAi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        gbAi.Padding = new System.Windows.Forms.Padding(10);
        gbAi.Text = "Kết quả AI chỉ mang tính gợi ý";

        lblAiTrangThai.Dock = System.Windows.Forms.DockStyle.Top;
        lblAiTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblAiTrangThai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblAiTrangThai.Height = 38;
        lblAiTrangThai.Text = "Sẵn sàng: Chọn ảnh hiện trường và bấm [Phân tích AI] để bóc tách thông tin.";

        lblAiOcrTitle.Dock = System.Windows.Forms.DockStyle.Top;
        lblAiOcrTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblAiOcrTitle.Height = 20;
        lblAiOcrTitle.Text = "Ký tự OCR & Đối tượng nhận dạng được:";

        txtOcr.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        txtOcr.Dock = System.Windows.Forms.DockStyle.Fill;
        txtOcr.Font = new System.Drawing.Font("Segoe UI", 9F);
        txtOcr.Multiline = true;
        txtOcr.ReadOnly = true;

        flowAi.Controls.Add(btnPhanTichAi);
        flowAi.Controls.Add(btnMoKetQuaAi);
        flowAi.Controls.Add(btnApDung);
        flowAi.Dock = System.Windows.Forms.DockStyle.Bottom;
        flowAi.Height = 38;
        flowAi.WrapContents = false;

        btnPhanTichAi.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnPhanTichAi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnPhanTichAi.FlatAppearance.BorderSize = 0;
        btnPhanTichAi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnPhanTichAi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnPhanTichAi.ForeColor = System.Drawing.Color.White;
        btnPhanTichAi.Size = new System.Drawing.Size(110, 32);
        btnPhanTichAi.Text = "⚡ Phân tích AI";
        btnPhanTichAi.UseVisualStyleBackColor = false;

        btnMoKetQuaAi.BackColor = System.Drawing.Color.White;
        btnMoKetQuaAi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnMoKetQuaAi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnMoKetQuaAi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnMoKetQuaAi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnMoKetQuaAi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnMoKetQuaAi.Size = new System.Drawing.Size(110, 32);
        btnMoKetQuaAi.Text = "👁️ Chi tiết AI";
        btnMoKetQuaAi.UseVisualStyleBackColor = false;

        btnApDung.BackColor = System.Drawing.Color.White;
        btnApDung.Cursor = System.Windows.Forms.Cursors.Hand;
        btnApDung.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnApDung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnApDung.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnApDung.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnApDung.Size = new System.Drawing.Size(140, 32);
        btnApDung.Text = "Áp dụng vào biểu mẫu";
        btnApDung.UseVisualStyleBackColor = false;

        pnlBodySpacer.Dock = System.Windows.Forms.DockStyle.Left;
        pnlBodySpacer.Width = 10;

        // pnlRight
        pnlRight.Controls.Add(gbSuViec);
        pnlRight.Controls.Add(pnlRightSpacer);
        pnlRight.Controls.Add(gbNguoiBao);
        pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;

        gbSuViec.BackColor = System.Drawing.Color.White;
        gbSuViec.Controls.Add(tblSuViec);
        gbSuViec.Dock = System.Windows.Forms.DockStyle.Fill;
        gbSuViec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        gbSuViec.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        gbSuViec.Padding = new System.Windows.Forms.Padding(10);
        gbSuViec.Text = "Chi Tiết Thông Tin Sự Việc";

        tblSuViec.ColumnCount = 6;
        tblSuViec.Dock = System.Windows.Forms.DockStyle.Fill;
        tblSuViec.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        txtTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTieuDe.MaxLength = 200;
        txtTieuDe.PlaceholderText = "Nhập tiêu đề ngắn gọn của tin báo (bắt buộc)";

        dtpThoiDiem.CustomFormat = "dd/MM/yyyy HH:mm:ss";
        dtpThoiDiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dtpThoiDiem.Format = System.Windows.Forms.DateTimePickerFormat.Custom;

        cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLoai.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        txtTinhThanh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTinhThanh.MaxLength = 100;
        txtTinhThanh.PlaceholderText = "Tỉnh / Thành phố...";

        txtQuanHuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtQuanHuyen.MaxLength = 100;
        txtQuanHuyen.PlaceholderText = "Quận / Huyện...";

        txtXaPhuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtXaPhuong.MaxLength = 100;
        txtXaPhuong.PlaceholderText = "Xã / Phường...";

        pnlDiaDiem.Controls.Add(txtDiaDiem);
        pnlDiaDiem.Controls.Add(btnBanDo);
        pnlDiaDiem.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlDiaDiem.Height = 30;
        pnlDiaDiem.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);

        txtDiaDiem.Dock = System.Windows.Forms.DockStyle.Fill;
        txtDiaDiem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtDiaDiem.MaxLength = 250;
        txtDiaDiem.PlaceholderText = "Số nhà, tên đường, địa điểm cụ thể...";

        btnBanDo.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        btnBanDo.Cursor = System.Windows.Forms.Cursors.Hand;
        btnBanDo.Dock = System.Windows.Forms.DockStyle.Right;
        btnBanDo.FlatAppearance.BorderSize = 0;
        btnBanDo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnBanDo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnBanDo.ForeColor = System.Drawing.Color.White;
        btnBanDo.Size = new System.Drawing.Size(115, 30);
        btnBanDo.Text = "📍 Định vị GPS";
        btnBanDo.UseVisualStyleBackColor = false;

        txtMoTa.Dock = System.Windows.Forms.DockStyle.Fill;
        txtMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtMoTa.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
        txtMoTa.MaxLength = 2000;
        txtMoTa.MinimumSize = new System.Drawing.Size(0, 78);
        txtMoTa.Multiline = true;
        txtMoTa.PlaceholderText = "Nêu rõ mô tả chi tiết";
        txtMoTa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        lblDem.Anchor = System.Windows.Forms.AnchorStyles.Right;
        lblDem.AutoSize = true;
        lblDem.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblDem.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);

        pnlRightSpacer.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlRightSpacer.Height = 8;

        gbNguoiBao.BackColor = System.Drawing.Color.White;
        gbNguoiBao.Controls.Add(tblNguoiBao);
        gbNguoiBao.Dock = System.Windows.Forms.DockStyle.Bottom;
        gbNguoiBao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        gbNguoiBao.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        gbNguoiBao.Height = 225;
        gbNguoiBao.Padding = new System.Windows.Forms.Padding(10);
        gbNguoiBao.Text = "Thông Tin Người Báo Cáo";

        tblNguoiBao.ColumnCount = 6;
        tblNguoiBao.Dock = System.Windows.Forms.DockStyle.Fill;
        tblNguoiBao.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        chkAnDanh.AutoSize = true;
        chkAnDanh.Font = new System.Drawing.Font("Segoe UI", 9F);
        chkAnDanh.Text = "Gửi ẩn danh (Bảo vệ danh tính người tố giác / cung cấp tin báo)";

        txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtHoTen.MaxLength = 150;

        txtSdt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtSdt.MaxLength = 20;

        txtCccd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtCccd.MaxLength = 20;

        cboKenh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboKenh.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        cboMucDo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboMucDo.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // FrmTiepNhanTinBao
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1200, 780);
        Controls.Add(pnlBody);
        Controls.Add(pnlBottom);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1040, 680);
        Name = "FrmTiepNhanTinBao";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Hệ Thống Quản Lý Thi Thể & Xác Minh Danh Tính — [Form Tiếp Nhận Tin Báo Sự Việc]";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        flowNut.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        pnlLeft.ResumeLayout(false);
        gbAnh.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(picHienTruong)).EndInit();
        flowAnh.ResumeLayout(false);
        gbAi.ResumeLayout(false);
        gbAi.PerformLayout();
        flowAi.ResumeLayout(false);
        pnlRight.ResumeLayout(false);
        gbSuViec.ResumeLayout(false);
        pnlDiaDiem.ResumeLayout(false);
        pnlDiaDiem.PerformLayout();
        gbNguoiBao.ResumeLayout(false);
        ResumeLayout(false);
    }
}
