#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyHinhAnh
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Button btnTaiAnhMoi = null!;
    private System.Windows.Forms.Panel pnlFilter = null!;
    private System.Windows.Forms.TextBox txtTimKiem = null!;
    private System.Windows.Forms.ComboBox cboLoaiHinhAnh = null!;
    private System.Windows.Forms.ComboBox cboLocDoiTuong = null!;
    private System.Windows.Forms.CheckBox chkChiNhayCam = null!;
    private System.Windows.Forms.Button btnCheDoXem = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.Label lblTongSo = null!;
    private System.Windows.Forms.Label lblDungLuong = null!;
    private System.Windows.Forms.Panel pnlCenter = null!;
    private System.Windows.Forms.FlowLayoutPanel flowGallery = null!;
    private System.Windows.Forms.DataGridView dgvList = null!;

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
        btnTaiAnhMoi = new System.Windows.Forms.Button();
        pnlFilter = new System.Windows.Forms.Panel();
        txtTimKiem = new System.Windows.Forms.TextBox();
        cboLoaiHinhAnh = new System.Windows.Forms.ComboBox();
        cboLocDoiTuong = new System.Windows.Forms.ComboBox();
        chkChiNhayCam = new System.Windows.Forms.CheckBox();
        btnCheDoXem = new System.Windows.Forms.Button();
        pnlBottom = new System.Windows.Forms.Panel();
        lblTongSo = new System.Windows.Forms.Label();
        lblDungLuong = new System.Windows.Forms.Label();
        pnlCenter = new System.Windows.Forms.Panel();
        flowGallery = new System.Windows.Forms.FlowLayoutPanel();
        dgvList = new System.Windows.Forms.DataGridView();
        pnlHeader.SuspendLayout();
        pnlFilter.SuspendLayout();
        pnlBottom.SuspendLayout();
        pnlCenter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvList)).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(btnTaiAnhMoi);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1200, 64);
        pnlHeader.TabIndex = 0;

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(20, 12);
        lblTitle.Text = "KHO LƯU TRỮ HÌNH ẢNH & TỆP ĐA PHƯƠNG TIỆN ";

        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblSub.Location = new System.Drawing.Point(20, 36);
        lblSub.Text = "Quản lý hình ảnh khám nghiệm tử thi, chân dung người mất tích, phương tiện hiện trường và chứng từ pháp y";

        btnTaiAnhMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        btnTaiAnhMoi.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnTaiAnhMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTaiAnhMoi.FlatAppearance.BorderSize = 0;
        btnTaiAnhMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTaiAnhMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTaiAnhMoi.ForeColor = System.Drawing.Color.White;
        btnTaiAnhMoi.Location = new System.Drawing.Point(1030, 14);
        btnTaiAnhMoi.Name = "btnTaiAnhMoi";
        btnTaiAnhMoi.Size = new System.Drawing.Size(150, 36);
        btnTaiAnhMoi.Text = "+ TẢI ẢNH MỚI LÊN";
        btnTaiAnhMoi.UseVisualStyleBackColor = false;

        // pnlFilter
        pnlFilter.BackColor = System.Drawing.Color.White;
        pnlFilter.Controls.Add(txtTimKiem);
        pnlFilter.Controls.Add(cboLoaiHinhAnh);
        pnlFilter.Controls.Add(cboLocDoiTuong);
        pnlFilter.Controls.Add(chkChiNhayCam);
        pnlFilter.Controls.Add(btnCheDoXem);
        pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        pnlFilter.Location = new System.Drawing.Point(0, 64);
        pnlFilter.Name = "pnlFilter";
        pnlFilter.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
        pnlFilter.Size = new System.Drawing.Size(1200, 56);
        pnlFilter.TabIndex = 1;

        txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
        txtTimKiem.Location = new System.Drawing.Point(20, 12);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Tìm theo tên file, mô tả, người tải lên...";
        txtTimKiem.Size = new System.Drawing.Size(300, 32);

        cboLoaiHinhAnh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLoaiHinhAnh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLoaiHinhAnh.Location = new System.Drawing.Point(330, 12);
        cboLoaiHinhAnh.Name = "cboLoaiHinhAnh";
        cboLoaiHinhAnh.Size = new System.Drawing.Size(180, 32);

        cboLocDoiTuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLocDoiTuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLocDoiTuong.Location = new System.Drawing.Point(520, 12);
        cboLocDoiTuong.Name = "cboLocDoiTuong";
        cboLocDoiTuong.Size = new System.Drawing.Size(180, 32);

        chkChiNhayCam.AutoSize = true;
        chkChiNhayCam.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        chkChiNhayCam.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        chkChiNhayCam.Location = new System.Drawing.Point(715, 17);
        chkChiNhayCam.Name = "chkChiNhayCam";
        chkChiNhayCam.Text = "Chỉ ảnh nhạy cảm pháp y";

        btnCheDoXem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        btnCheDoXem.BackColor = System.Drawing.Color.White;
        btnCheDoXem.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCheDoXem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnCheDoXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCheDoXem.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnCheDoXem.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnCheDoXem.Location = new System.Drawing.Point(1020, 12);
        btnCheDoXem.Name = "btnCheDoXem";
        btnCheDoXem.Size = new System.Drawing.Size(160, 32);
        btnCheDoXem.Text = "📋 XEM BẢNG DỮ LIỆU";
        btnCheDoXem.UseVisualStyleBackColor = false;

        // pnlBottom
        pnlBottom.BackColor = System.Drawing.Color.White;
        pnlBottom.Controls.Add(lblTongSo);
        pnlBottom.Controls.Add(lblDungLuong);
        pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlBottom.Location = new System.Drawing.Point(0, 708);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new System.Drawing.Size(1200, 42);
        pnlBottom.TabIndex = 2;

        lblTongSo.AutoSize = true;
        lblTongSo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTongSo.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTongSo.Location = new System.Drawing.Point(20, 12);
        lblTongSo.Name = "lblTongSo";

        lblDungLuong.AutoSize = true;
        lblDungLuong.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblDungLuong.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblDungLuong.Location = new System.Drawing.Point(250, 13);
        lblDungLuong.Name = "lblDungLuong";

        // pnlCenter
        pnlCenter.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlCenter.Controls.Add(flowGallery);
        pnlCenter.Controls.Add(dgvList);
        pnlCenter.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlCenter.Location = new System.Drawing.Point(0, 120);
        pnlCenter.Name = "pnlCenter";
        pnlCenter.Size = new System.Drawing.Size(1200, 588);
        pnlCenter.TabIndex = 3;

        flowGallery.AutoScroll = true;
        flowGallery.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        flowGallery.Dock = System.Windows.Forms.DockStyle.Fill;
        flowGallery.Name = "flowGallery";
        flowGallery.Padding = new System.Windows.Forms.Padding(16);

        dgvList.AllowUserToAddRows = false;
        dgvList.AllowUserToDeleteRows = false;
        dgvList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvList.BackgroundColor = System.Drawing.Color.White;
        dgvList.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvList.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvList.MultiSelect = false;
        dgvList.Name = "dgvList";
        dgvList.ReadOnly = true;
        dgvList.RowHeadersVisible = false;
        dgvList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvList.Visible = false;

        // FrmQuanLyHinhAnh
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1200, 750);
        Controls.Add(pnlCenter);
        Controls.Add(pnlBottom);
        Controls.Add(pnlFilter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "FrmQuanLyHinhAnh";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Quản lý Kho Hình ảnh & Tệp đính kèm - Phân hệ Pháp y & DVI";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        pnlCenter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvList)).EndInit();
        ResumeLayout(false);
    }
}
