#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmLapHoSoThiThe
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.TableLayoutPanel tbl = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.DateTimePicker dtpThoiGian = null!;
    private System.Windows.Forms.Panel pnlDiaDiem = null!;
    private System.Windows.Forms.TextBox txtDiaDiem = null!;
    private System.Windows.Forms.Button btnGps = null!;
    private System.Windows.Forms.ComboBox cboGioiTinh = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlTuoi = null!;
    private System.Windows.Forms.CheckBox chkTuoiKhongXacDinh = null!;
    private System.Windows.Forms.NumericUpDown nudTuoi = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlChieuCao = null!;
    private System.Windows.Forms.CheckBox chkChieuCaoKhongXacDinh = null!;
    private System.Windows.Forms.NumericUpDown nudChieuCao = null!;
    private System.Windows.Forms.Label lblCm = null!;
    private System.Windows.Forms.TextBox txtDacDiem = null!;
    private System.Windows.Forms.ComboBox cboTinBao = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.FlowLayoutPanel flowBottom = null!;
    private System.Windows.Forms.Button btnLap = null!;
    private System.Windows.Forms.Button btnHuy = null!;
    private System.Windows.Forms.Label lblTrangThai = null!;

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
        tbl = new System.Windows.Forms.TableLayoutPanel();
        lblTitle = new System.Windows.Forms.Label();
        dtpThoiGian = new System.Windows.Forms.DateTimePicker();
        pnlDiaDiem = new System.Windows.Forms.Panel();
        txtDiaDiem = new System.Windows.Forms.TextBox();
        btnGps = new System.Windows.Forms.Button();
        cboGioiTinh = new System.Windows.Forms.ComboBox();
        pnlTuoi = new System.Windows.Forms.FlowLayoutPanel();
        chkTuoiKhongXacDinh = new System.Windows.Forms.CheckBox();
        nudTuoi = new System.Windows.Forms.NumericUpDown();
        pnlChieuCao = new System.Windows.Forms.FlowLayoutPanel();
        chkChieuCaoKhongXacDinh = new System.Windows.Forms.CheckBox();
        nudChieuCao = new System.Windows.Forms.NumericUpDown();
        lblCm = new System.Windows.Forms.Label();
        txtDacDiem = new System.Windows.Forms.TextBox();
        cboTinBao = new System.Windows.Forms.ComboBox();
        pnlBottom = new System.Windows.Forms.Panel();
        flowBottom = new System.Windows.Forms.FlowLayoutPanel();
        btnLap = new System.Windows.Forms.Button();
        btnHuy = new System.Windows.Forms.Button();
        lblTrangThai = new System.Windows.Forms.Label();
        pnlDiaDiem.SuspendLayout();
        pnlTuoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(nudTuoi)).BeginInit();
        pnlChieuCao.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(nudChieuCao)).BeginInit();
        pnlBottom.SuspendLayout();
        flowBottom.SuspendLayout();
        SuspendLayout();

        // tbl
        tbl.AutoScroll = true;
        tbl.ColumnCount = 2;
        tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
        tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tbl.Dock = System.Windows.Forms.DockStyle.Fill;
        tbl.Location = new System.Drawing.Point(0, 0);
        tbl.Name = "tbl";
        tbl.Padding = new System.Windows.Forms.Padding(16);
        tbl.Size = new System.Drawing.Size(744, 551);
        tbl.TabIndex = 0;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
        lblTitle.Text = "🗂 LẬP HỒ SƠ THI THỂ";

        // dtpThoiGian
        dtpThoiGian.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpThoiGian.Dock = System.Windows.Forms.DockStyle.Fill;
        dtpThoiGian.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        dtpThoiGian.Name = "dtpThoiGian";

        // pnlDiaDiem
        pnlDiaDiem.Controls.Add(txtDiaDiem);
        pnlDiaDiem.Controls.Add(btnGps);
        pnlDiaDiem.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlDiaDiem.Height = 28;

        txtDiaDiem.Dock = System.Windows.Forms.DockStyle.Fill;
        txtDiaDiem.MaxLength = 255;
        txtDiaDiem.Name = "txtDiaDiem";
        txtDiaDiem.PlaceholderText = "Nhập địa điểm phát hiện thi thể...";

        btnGps.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        btnGps.Cursor = System.Windows.Forms.Cursors.Hand;
        btnGps.Dock = System.Windows.Forms.DockStyle.Right;
        btnGps.FlatAppearance.BorderSize = 0;
        btnGps.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnGps.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnGps.ForeColor = System.Drawing.Color.White;
        btnGps.Name = "btnGps";
        btnGps.Text = "📍 Bắt GPS";
        btnGps.UseVisualStyleBackColor = false;
        btnGps.Width = 96;

        // cboGioiTinh
        cboGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
        cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboGioiTinh.Name = "cboGioiTinh";

        // pnlTuoi
        pnlTuoi.AutoSize = true;
        pnlTuoi.Controls.Add(chkTuoiKhongXacDinh);
        pnlTuoi.Controls.Add(nudTuoi);
        pnlTuoi.Dock = System.Windows.Forms.DockStyle.Fill;

        chkTuoiKhongXacDinh.AutoSize = true;
        chkTuoiKhongXacDinh.Checked = true;
        chkTuoiKhongXacDinh.CheckState = System.Windows.Forms.CheckState.Checked;
        chkTuoiKhongXacDinh.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
        chkTuoiKhongXacDinh.Name = "chkTuoiKhongXacDinh";
        chkTuoiKhongXacDinh.Text = "Không xác định";

        nudTuoi.Enabled = false;
        nudTuoi.Maximum = new decimal(new int[] { 130, 0, 0, 0 });
        nudTuoi.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        nudTuoi.Name = "nudTuoi";
        nudTuoi.Value = new decimal(new int[] { 30, 0, 0, 0 });
        nudTuoi.Width = 100;

        // pnlChieuCao
        pnlChieuCao.AutoSize = true;
        pnlChieuCao.Controls.Add(chkChieuCaoKhongXacDinh);
        pnlChieuCao.Controls.Add(nudChieuCao);
        pnlChieuCao.Controls.Add(lblCm);
        pnlChieuCao.Dock = System.Windows.Forms.DockStyle.Fill;

        chkChieuCaoKhongXacDinh.AutoSize = true;
        chkChieuCaoKhongXacDinh.Checked = true;
        chkChieuCaoKhongXacDinh.CheckState = System.Windows.Forms.CheckState.Checked;
        chkChieuCaoKhongXacDinh.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
        chkChieuCaoKhongXacDinh.Name = "chkChieuCaoKhongXacDinh";
        chkChieuCaoKhongXacDinh.Text = "Không xác định";

        nudChieuCao.DecimalPlaces = 2;
        nudChieuCao.Enabled = false;
        nudChieuCao.Maximum = new decimal(new int[] { 250, 0, 0, 0 });
        nudChieuCao.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        nudChieuCao.Name = "nudChieuCao";
        nudChieuCao.Value = new decimal(new int[] { 165, 0, 0, 0 });
        nudChieuCao.Width = 100;

        lblCm.AutoSize = true;
        lblCm.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblCm.Margin = new System.Windows.Forms.Padding(2, 6, 0, 0);
        lblCm.Text = "cm";

        // txtDacDiem
        txtDacDiem.Dock = System.Windows.Forms.DockStyle.Fill;
        txtDacDiem.Height = 90;
        txtDacDiem.Multiline = true;
        txtDacDiem.Name = "txtDacDiem";
        txtDacDiem.PlaceholderText = "Mô tả đặc điểm nhận dạng, trang phục, vết sẹo, hình xăm...";
        txtDacDiem.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // cboTinBao
        cboTinBao.Dock = System.Windows.Forms.DockStyle.Fill;
        cboTinBao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboTinBao.Name = "cboTinBao";

        // pnlBottom
        pnlBottom.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        pnlBottom.Controls.Add(flowBottom);
        pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlBottom.Location = new System.Drawing.Point(0, 551);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
        pnlBottom.Size = new System.Drawing.Size(744, 50);
        pnlBottom.TabIndex = 1;

        flowBottom.Controls.Add(btnLap);
        flowBottom.Controls.Add(btnHuy);
        flowBottom.Controls.Add(lblTrangThai);
        flowBottom.Dock = System.Windows.Forms.DockStyle.Fill;
        flowBottom.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        flowBottom.WrapContents = false;

        btnLap.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLap.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLap.FlatAppearance.BorderSize = 0;
        btnLap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnLap.ForeColor = System.Drawing.Color.White;
        btnLap.Name = "btnLap";
        btnLap.Size = new System.Drawing.Size(150, 34);
        btnLap.Text = "LẬP HỒ SƠ";
        btnLap.UseVisualStyleBackColor = false;

        btnHuy.BackColor = System.Drawing.Color.White;
        btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnHuy.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new System.Drawing.Size(100, 34);
        btnHuy.Text = "HỦY BỎ";
        btnHuy.UseVisualStyleBackColor = false;

        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblTrangThai.Name = "lblTrangThai";

        // FrmLapHoSoThiThe
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(744, 601);
        Controls.Add(tbl);
        Controls.Add(pnlBottom);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        MinimumSize = new System.Drawing.Size(680, 580);
        Name = "FrmLapHoSoThiThe";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Lập hồ sơ thi thể";
        pnlDiaDiem.ResumeLayout(false);
        pnlDiaDiem.PerformLayout();
        pnlTuoi.ResumeLayout(false);
        pnlTuoi.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(nudTuoi)).EndInit();
        pnlChieuCao.ResumeLayout(false);
        pnlChieuCao.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(nudChieuCao)).EndInit();
        pnlBottom.ResumeLayout(false);
        flowBottom.ResumeLayout(false);
        flowBottom.PerformLayout();
        ResumeLayout(false);
    }
}
