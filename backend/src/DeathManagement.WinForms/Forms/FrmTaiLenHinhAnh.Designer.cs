#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmTaiLenHinhAnh
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Panel pnlCard = null!;
    private System.Windows.Forms.Label lblFile = null!;
    private System.Windows.Forms.TextBox txtDuongDanTep = null!;
    private System.Windows.Forms.Button btnChonFile = null!;
    private System.Windows.Forms.PictureBox picPreview = null!;
    private System.Windows.Forms.Label lblLoai = null!;
    private System.Windows.Forms.ComboBox cboLoaiHinhAnh = null!;
    private System.Windows.Forms.Label lblThiThe = null!;
    private System.Windows.Forms.NumericUpDown numMaThiThe = null!;
    private System.Windows.Forms.Label lblMatTich = null!;
    private System.Windows.Forms.NumericUpDown numMaMatTich = null!;
    private System.Windows.Forms.Label lblTinBao = null!;
    private System.Windows.Forms.NumericUpDown numMaTinBao = null!;
    private System.Windows.Forms.Label lblXacMinh = null!;
    private System.Windows.Forms.NumericUpDown numMaXacMinh = null!;
    private System.Windows.Forms.CheckBox chkNhayCam = null!;
    private System.Windows.Forms.Label lblMoTa = null!;
    private System.Windows.Forms.TextBox txtMoTa = null!;
    private System.Windows.Forms.ProgressBar prgTienTrinh = null!;
    private System.Windows.Forms.Label lblTrangThai = null!;
    private System.Windows.Forms.Button btnTaiLen = null!;
    private System.Windows.Forms.Button btnHuy = null!;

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
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        pnlCard = new System.Windows.Forms.Panel();
        lblFile = new System.Windows.Forms.Label();
        txtDuongDanTep = new System.Windows.Forms.TextBox();
        btnChonFile = new System.Windows.Forms.Button();
        picPreview = new System.Windows.Forms.PictureBox();
        lblLoai = new System.Windows.Forms.Label();
        cboLoaiHinhAnh = new System.Windows.Forms.ComboBox();
        lblThiThe = new System.Windows.Forms.Label();
        numMaThiThe = new System.Windows.Forms.NumericUpDown();
        lblMatTich = new System.Windows.Forms.Label();
        numMaMatTich = new System.Windows.Forms.NumericUpDown();
        lblTinBao = new System.Windows.Forms.Label();
        numMaTinBao = new System.Windows.Forms.NumericUpDown();
        lblXacMinh = new System.Windows.Forms.Label();
        numMaXacMinh = new System.Windows.Forms.NumericUpDown();
        chkNhayCam = new System.Windows.Forms.CheckBox();
        lblMoTa = new System.Windows.Forms.Label();
        txtMoTa = new System.Windows.Forms.TextBox();
        prgTienTrinh = new System.Windows.Forms.ProgressBar();
        lblTrangThai = new System.Windows.Forms.Label();
        btnTaiLen = new System.Windows.Forms.Button();
        btnHuy = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(picPreview)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(numMaThiThe)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(numMaMatTich)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(numMaTinBao)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(numMaXacMinh)).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(680, 60);
        pnlHeader.TabIndex = 0;

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(20, 12);
        lblTitle.Text = "TẢI HÌNH ẢNH & ĐA PHƯƠNG TIỆN MỚI";

        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblSub.Location = new System.Drawing.Point(20, 34);
        lblSub.Text = "Hỗ trợ JPG, JPEG, PNG, BMP | Tối đa 10 MB/ảnh | Tối đa 5 ảnh/lần";

        // pnlCard
        pnlCard.BackColor = System.Drawing.Color.White;
        pnlCard.Controls.Add(lblFile);
        pnlCard.Controls.Add(txtDuongDanTep);
        pnlCard.Controls.Add(btnChonFile);
        pnlCard.Controls.Add(lblLoai);
        pnlCard.Controls.Add(cboLoaiHinhAnh);
        pnlCard.Controls.Add(lblThiThe);
        pnlCard.Controls.Add(numMaThiThe);
        pnlCard.Controls.Add(lblMatTich);
        pnlCard.Controls.Add(numMaMatTich);
        pnlCard.Controls.Add(lblTinBao);
        pnlCard.Controls.Add(numMaTinBao);
        pnlCard.Controls.Add(lblXacMinh);
        pnlCard.Controls.Add(numMaXacMinh);
        pnlCard.Controls.Add(chkNhayCam);
        pnlCard.Controls.Add(lblMoTa);
        pnlCard.Controls.Add(txtMoTa);
        pnlCard.Controls.Add(picPreview);
        pnlCard.Controls.Add(prgTienTrinh);
        pnlCard.Controls.Add(lblTrangThai);
        pnlCard.Controls.Add(btnTaiLen);
        pnlCard.Controls.Add(btnHuy);
        pnlCard.Location = new System.Drawing.Point(20, 75);
        pnlCard.Name = "pnlCard";
        pnlCard.Padding = new System.Windows.Forms.Padding(24);
        pnlCard.Size = new System.Drawing.Size(640, 560);
        pnlCard.TabIndex = 1;

        lblFile.AutoSize = true;
        lblFile.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblFile.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblFile.Location = new System.Drawing.Point(24, 20);
        lblFile.Text = "TỆP NGUỒN CẦN TẢI LÊN:";

        txtDuongDanTep.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtDuongDanTep.Location = new System.Drawing.Point(24, 42);
        txtDuongDanTep.Name = "txtDuongDanTep";
        txtDuongDanTep.PlaceholderText = "Chọn tệp ảnh từ máy hoặc kéo thả vào đây...";
        txtDuongDanTep.ReadOnly = true;
        txtDuongDanTep.Size = new System.Drawing.Size(460, 32);

        btnChonFile.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnChonFile.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChonFile.FlatAppearance.BorderSize = 0;
        btnChonFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChonFile.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnChonFile.ForeColor = System.Drawing.Color.White;
        btnChonFile.Location = new System.Drawing.Point(494, 40);
        btnChonFile.Name = "btnChonFile";
        btnChonFile.Size = new System.Drawing.Size(110, 32);
        btnChonFile.Text = "DUYỆT FILE...";
        btnChonFile.UseVisualStyleBackColor = false;

        picPreview.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
        picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        picPreview.Location = new System.Drawing.Point(444, 90);
        picPreview.Name = "picPreview";
        picPreview.Size = new System.Drawing.Size(160, 160);
        picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

        lblLoai.AutoSize = true;
        lblLoai.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblLoai.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblLoai.Location = new System.Drawing.Point(24, 90);
        lblLoai.Text = "PHÂN LOẠI MỤC ĐÍCH ẢNH:";

        cboLoaiHinhAnh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLoaiHinhAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLoaiHinhAnh.Location = new System.Drawing.Point(24, 112);
        cboLoaiHinhAnh.Name = "cboLoaiHinhAnh";
        cboLoaiHinhAnh.Size = new System.Drawing.Size(400, 30);

        lblThiThe.AutoSize = true;
        lblThiThe.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblThiThe.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblThiThe.Location = new System.Drawing.Point(24, 155);
        lblThiThe.Text = "MÃ HỒ SƠ TỬ THI (NẾU CÓ):";

        numMaThiThe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numMaThiThe.Location = new System.Drawing.Point(24, 177);
        numMaThiThe.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numMaThiThe.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numMaThiThe.Name = "numMaThiThe";
        numMaThiThe.Size = new System.Drawing.Size(190, 30);

        lblMatTich.AutoSize = true;
        lblMatTich.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblMatTich.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblMatTich.Location = new System.Drawing.Point(234, 155);
        lblMatTich.Text = "MÃ HỒ SƠ MẤT TÍCH (NẾU CÓ):";

        numMaMatTich.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numMaMatTich.Location = new System.Drawing.Point(234, 177);
        numMaMatTich.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numMaMatTich.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numMaMatTich.Name = "numMaMatTich";
        numMaMatTich.Size = new System.Drawing.Size(190, 30);

        lblTinBao.AutoSize = true;
        lblTinBao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblTinBao.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTinBao.Location = new System.Drawing.Point(24, 220);
        lblTinBao.Text = "MÃ TIN BÁO (NẾU CÓ):";

        numMaTinBao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numMaTinBao.Location = new System.Drawing.Point(24, 242);
        numMaTinBao.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numMaTinBao.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numMaTinBao.Name = "numMaTinBao";
        numMaTinBao.Size = new System.Drawing.Size(190, 30);

        lblXacMinh.AutoSize = true;
        lblXacMinh.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblXacMinh.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblXacMinh.Location = new System.Drawing.Point(234, 220);
        lblXacMinh.Text = "MÃ XÁC MINH (NẾU CÓ):";

        numMaXacMinh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numMaXacMinh.Location = new System.Drawing.Point(234, 242);
        numMaXacMinh.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numMaXacMinh.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numMaXacMinh.Name = "numMaXacMinh";
        numMaXacMinh.Size = new System.Drawing.Size(190, 30);

        chkNhayCam.AutoSize = true;
        chkNhayCam.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        chkNhayCam.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        chkNhayCam.Location = new System.Drawing.Point(24, 282);
        chkNhayCam.Name = "chkNhayCam";
        chkNhayCam.Text = "Ảnh nhạy cảm pháp y (Chỉ cán bộ & Admin có quyền xem - NFR1.2)";

        lblMoTa.AutoSize = true;
        lblMoTa.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblMoTa.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblMoTa.Location = new System.Drawing.Point(24, 312);
        lblMoTa.Text = "MÔ TẢ ĐẶC ĐIỂM HOẶC GHI CHÚ:";

        txtMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtMoTa.Location = new System.Drawing.Point(24, 334);
        txtMoTa.Multiline = true;
        txtMoTa.Name = "txtMoTa";
        txtMoTa.PlaceholderText = "Nhập ghi chú hoặc mô tả đặc điểm nhận dạng trong ảnh...";
        txtMoTa.Size = new System.Drawing.Size(580, 60);

        prgTienTrinh.Location = new System.Drawing.Point(24, 410);
        prgTienTrinh.Name = "prgTienTrinh";
        prgTienTrinh.Size = new System.Drawing.Size(580, 16);
        prgTienTrinh.Visible = false;

        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTrangThai.Location = new System.Drawing.Point(24, 432);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Visible = false;

        btnTaiLen.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnTaiLen.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTaiLen.FlatAppearance.BorderSize = 0;
        btnTaiLen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTaiLen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnTaiLen.ForeColor = System.Drawing.Color.White;
        btnTaiLen.Location = new System.Drawing.Point(344, 470);
        btnTaiLen.Name = "btnTaiLen";
        btnTaiLen.Size = new System.Drawing.Size(160, 38);
        btnTaiLen.Text = "BẮT ĐẦU TẢI LÊN";
        btnTaiLen.UseVisualStyleBackColor = false;

        btnHuy.BackColor = System.Drawing.Color.White;
        btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnHuy.Location = new System.Drawing.Point(514, 470);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new System.Drawing.Size(100, 38);
        btnHuy.Text = "ĐÓNG";
        btnHuy.UseVisualStyleBackColor = false;

        // FrmTaiLenHinhAnh
        AllowDrop = true;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(680, 660);
        Controls.Add(pnlCard);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmTaiLenHinhAnh";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Tải hình ảnh & Tệp đính kèm mới vào hệ thống";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(picPreview)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(numMaThiThe)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(numMaMatTich)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(numMaTinBao)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(numMaXacMinh)).EndInit();
        ResumeLayout(false);
    }
}
