#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmChiTietTinBao
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblCaseCode = null!;
    private System.Windows.Forms.Label lblStatusBadge = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblMeta = null!;
    private System.Windows.Forms.Button btnLapThiThe = null!;
    private System.Windows.Forms.TableLayoutPanel tblBody = null!;
    private System.Windows.Forms.Panel pnlLeft = null!;
    private System.Windows.Forms.GroupBox grpContent = null!;
    private System.Windows.Forms.TextBox txtNoiDung = null!;
    private System.Windows.Forms.GroupBox grpImages = null!;
    private System.Windows.Forms.FlowLayoutPanel flpImages = null!;
    private System.Windows.Forms.GroupBox grpProcess = null!;
    private System.Windows.Forms.TextBox txtGhiChu = null!;
    private System.Windows.Forms.FlowLayoutPanel flpProcessBtns = null!;
    private System.Windows.Forms.Button btnTiepNhan = null!;
    private System.Windows.Forms.Button btnBoSung = null!;
    private System.Windows.Forms.Button btnTuChoi = null!;
    private System.Windows.Forms.Button btnXacMinh = null!;
    private System.Windows.Forms.Button btnChuyenTuyen = null!;
    private System.Windows.Forms.Button btnLapBottom = null!;
    private System.Windows.Forms.Panel pnlRight = null!;
    private System.Windows.Forms.GroupBox grpReporter = null!;
    private System.Windows.Forms.Label lblReporter = null!;
    private System.Windows.Forms.GroupBox grpLocation = null!;
    private System.Windows.Forms.Label lblDiaDiem = null!;
    private System.Windows.Forms.Button btnOpenMap = null!;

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
        lblCaseCode = new System.Windows.Forms.Label();
        lblStatusBadge = new System.Windows.Forms.Label();
        lblTitle = new System.Windows.Forms.Label();
        lblMeta = new System.Windows.Forms.Label();
        btnLapThiThe = new System.Windows.Forms.Button();
        tblBody = new System.Windows.Forms.TableLayoutPanel();
        pnlLeft = new System.Windows.Forms.Panel();
        grpContent = new System.Windows.Forms.GroupBox();
        txtNoiDung = new System.Windows.Forms.TextBox();
        grpImages = new System.Windows.Forms.GroupBox();
        flpImages = new System.Windows.Forms.FlowLayoutPanel();
        grpProcess = new System.Windows.Forms.GroupBox();
        txtGhiChu = new System.Windows.Forms.TextBox();
        flpProcessBtns = new System.Windows.Forms.FlowLayoutPanel();
        btnTiepNhan = new System.Windows.Forms.Button();
        btnBoSung = new System.Windows.Forms.Button();
        btnTuChoi = new System.Windows.Forms.Button();
        btnXacMinh = new System.Windows.Forms.Button();
        btnChuyenTuyen = new System.Windows.Forms.Button();
        btnLapBottom = new System.Windows.Forms.Button();
        pnlRight = new System.Windows.Forms.Panel();
        grpReporter = new System.Windows.Forms.GroupBox();
        lblReporter = new System.Windows.Forms.Label();
        grpLocation = new System.Windows.Forms.GroupBox();
        lblDiaDiem = new System.Windows.Forms.Label();
        btnOpenMap = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        tblBody.SuspendLayout();
        pnlLeft.SuspendLayout();
        grpContent.SuspendLayout();
        grpImages.SuspendLayout();
        grpProcess.SuspendLayout();
        flpProcessBtns.SuspendLayout();
        pnlRight.SuspendLayout();
        grpReporter.SuspendLayout();
        grpLocation.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 23, 28);
        pnlHeader.Controls.Add(lblCaseCode);
        pnlHeader.Controls.Add(lblStatusBadge);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblMeta);
        pnlHeader.Controls.Add(btnLapThiThe);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
        pnlHeader.Size = new System.Drawing.Size(1060, 86);
        pnlHeader.TabIndex = 0;

        lblCaseCode.AutoSize = true;
        lblCaseCode.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
        lblCaseCode.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
        lblCaseCode.Location = new System.Drawing.Point(18, 10);
        lblCaseCode.Name = "lblCaseCode";

        lblStatusBadge.AutoSize = true;
        lblStatusBadge.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        lblStatusBadge.Location = new System.Drawing.Point(210, 9);
        lblStatusBadge.Name = "lblStatusBadge";
        lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);

        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(18, 34);
        lblTitle.Name = "lblTitle";

        lblMeta.AutoSize = true;
        lblMeta.Font = new System.Drawing.Font("Consolas", 8.5F);
        lblMeta.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        lblMeta.Location = new System.Drawing.Point(18, 60);
        lblMeta.Name = "lblMeta";

        btnLapThiThe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        btnLapThiThe.AutoSize = true;
        btnLapThiThe.BackColor = System.Drawing.Color.FromArgb(20, 23, 28);
        btnLapThiThe.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLapThiThe.FlatAppearance.BorderSize = 0;
        btnLapThiThe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLapThiThe.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLapThiThe.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
        btnLapThiThe.Location = new System.Drawing.Point(780, 24);
        btnLapThiThe.Name = "btnLapThiThe";
        btnLapThiThe.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
        btnLapThiThe.Text = "🗂️ Lập hồ sơ thi thể từ tin báo này";
        btnLapThiThe.UseVisualStyleBackColor = false;

        // tblBody
        tblBody.BackColor = System.Drawing.Color.FromArgb(244, 239, 230);
        tblBody.ColumnCount = 2;
        tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
        tblBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
        tblBody.Controls.Add(pnlLeft, 0, 0);
        tblBody.Controls.Add(pnlRight, 1, 0);
        tblBody.Dock = System.Windows.Forms.DockStyle.Fill;
        tblBody.Location = new System.Drawing.Point(0, 86);
        tblBody.Name = "tblBody";
        tblBody.Padding = new System.Windows.Forms.Padding(14);
        tblBody.RowCount = 1;
        tblBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tblBody.Size = new System.Drawing.Size(1060, 614);
        tblBody.TabIndex = 1;

        // pnlLeft
        pnlLeft.Controls.Add(grpImages);
        pnlLeft.Controls.Add(grpContent);
        pnlLeft.Controls.Add(grpProcess);
        pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);

        // grpContent
        grpContent.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        grpContent.Controls.Add(txtNoiDung);
        grpContent.Dock = System.Windows.Forms.DockStyle.Top;
        grpContent.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        grpContent.ForeColor = System.Drawing.Color.FromArgb(201, 42, 42);
        grpContent.Height = 190;
        grpContent.Padding = new System.Windows.Forms.Padding(10);
        grpContent.Text = "TOÀN VĂN NỘI DUNG TIN BÁO";

        txtNoiDung.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        txtNoiDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
        txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtNoiDung.Multiline = true;
        txtNoiDung.ReadOnly = true;
        txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // grpImages
        grpImages.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        grpImages.Controls.Add(flpImages);
        grpImages.Dock = System.Windows.Forms.DockStyle.Fill;
        grpImages.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        grpImages.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
        grpImages.Padding = new System.Windows.Forms.Padding(10);
        grpImages.Text = "THƯ VIỆN ẢNH & TỆP ĐÍNH KÈM";

        flpImages.AutoScroll = true;
        flpImages.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        flpImages.Dock = System.Windows.Forms.DockStyle.Fill;
        flpImages.Padding = new System.Windows.Forms.Padding(6);

        // grpProcess
        grpProcess.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        grpProcess.Controls.Add(txtGhiChu);
        grpProcess.Controls.Add(flpProcessBtns);
        grpProcess.Dock = System.Windows.Forms.DockStyle.Bottom;
        grpProcess.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        grpProcess.ForeColor = System.Drawing.Color.FromArgb(30, 142, 90);
        grpProcess.Height = 268;
        grpProcess.Padding = new System.Windows.Forms.Padding(10);
        grpProcess.Text = "BẢNG ĐIỀU KHIỂN XỬ LÝ";

        txtGhiChu.BackColor = System.Drawing.Color.White;
        txtGhiChu.Dock = System.Windows.Forms.DockStyle.Top;
        txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtGhiChu.Height = 68;
        txtGhiChu.MaxLength = 1000;
        txtGhiChu.Multiline = true;
        txtGhiChu.PlaceholderText = "Nhập ghi chú xử lý / phản hồi cho người báo tin...";

        flpProcessBtns.Controls.Add(btnTiepNhan);
        flpProcessBtns.Controls.Add(btnBoSung);
        flpProcessBtns.Controls.Add(btnTuChoi);
        flpProcessBtns.Controls.Add(btnXacMinh);
        flpProcessBtns.Controls.Add(btnChuyenTuyen);
        flpProcessBtns.Controls.Add(btnLapBottom);
        flpProcessBtns.Dock = System.Windows.Forms.DockStyle.Bottom;
        flpProcessBtns.AutoSize = true;
        flpProcessBtns.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        flpProcessBtns.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        flpProcessBtns.WrapContents = true;

        btnTiepNhan.AutoSize = true;
        btnTiepNhan.BackColor = System.Drawing.Color.FromArgb(30, 142, 90);
        btnTiepNhan.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTiepNhan.FlatAppearance.BorderSize = 0;
        btnTiepNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTiepNhan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTiepNhan.ForeColor = System.Drawing.Color.White;
        btnTiepNhan.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
        btnTiepNhan.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnTiepNhan.Text = "✓ Tiếp nhận";
        btnTiepNhan.UseVisualStyleBackColor = false;

        btnBoSung.AutoSize = true;
        btnBoSung.BackColor = System.Drawing.Color.FromArgb(212, 175, 55);
        btnBoSung.Cursor = System.Windows.Forms.Cursors.Hand;
        btnBoSung.FlatAppearance.BorderSize = 0;
        btnBoSung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnBoSung.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnBoSung.ForeColor = System.Drawing.Color.FromArgb(20, 23, 28);
        btnBoSung.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
        btnBoSung.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnBoSung.Text = "? Yêu cầu bổ sung";
        btnBoSung.UseVisualStyleBackColor = false;

        btnTuChoi.AutoSize = true;
        btnTuChoi.BackColor = System.Drawing.Color.FromArgb(201, 42, 42);
        btnTuChoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTuChoi.FlatAppearance.BorderSize = 0;
        btnTuChoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTuChoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTuChoi.ForeColor = System.Drawing.Color.White;
        btnTuChoi.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
        btnTuChoi.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnTuChoi.Text = "✕ Từ chối tin báo";
        btnTuChoi.UseVisualStyleBackColor = false;

        btnXacMinh.AutoSize = true;
        btnXacMinh.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnXacMinh.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXacMinh.FlatAppearance.BorderSize = 0;
        btnXacMinh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXacMinh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnXacMinh.ForeColor = System.Drawing.Color.White;
        btnXacMinh.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
        btnXacMinh.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnXacMinh.Text = "🔍 Chuyển xác minh";
        btnXacMinh.UseVisualStyleBackColor = false;

        btnChuyenTuyen.AutoSize = true;
        btnChuyenTuyen.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnChuyenTuyen.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChuyenTuyen.FlatAppearance.BorderSize = 0;
        btnChuyenTuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChuyenTuyen.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnChuyenTuyen.ForeColor = System.Drawing.Color.White;
        btnChuyenTuyen.Margin = new System.Windows.Forms.Padding(0, 0, 6, 6);
        btnChuyenTuyen.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnChuyenTuyen.Text = "⬆️ Chuyển tuyến trên";
        btnChuyenTuyen.UseVisualStyleBackColor = false;

        btnLapBottom.AutoSize = true;
        btnLapBottom.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLapBottom.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLapBottom.FlatAppearance.BorderSize = 0;
        btnLapBottom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLapBottom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLapBottom.ForeColor = System.Drawing.Color.White;
        btnLapBottom.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnLapBottom.Text = "🗂️ Lập hồ sơ thi thể";
        btnLapBottom.UseVisualStyleBackColor = false;

        // pnlRight
        pnlRight.Controls.Add(grpLocation);
        pnlRight.Controls.Add(grpReporter);
        pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlRight.Name = "pnlRight";

        // grpReporter
        grpReporter.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        grpReporter.Controls.Add(lblReporter);
        grpReporter.Dock = System.Windows.Forms.DockStyle.Top;
        grpReporter.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        grpReporter.ForeColor = System.Drawing.Color.FromArgb(20, 23, 28);
        grpReporter.Height = 165;
        grpReporter.Padding = new System.Windows.Forms.Padding(10);
        grpReporter.Text = "THÔNG TIN NGƯỜI TRÌNH BÁO";

        lblReporter.AutoSize = true;
        lblReporter.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblReporter.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblReporter.Location = new System.Drawing.Point(12, 36);

        // grpLocation
        grpLocation.BackColor = System.Drawing.Color.FromArgb(250, 247, 240);
        grpLocation.Controls.Add(lblDiaDiem);
        grpLocation.Controls.Add(btnOpenMap);
        grpLocation.Dock = System.Windows.Forms.DockStyle.Fill;
        grpLocation.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
        grpLocation.ForeColor = System.Drawing.Color.FromArgb(30, 142, 90);
        grpLocation.Padding = new System.Windows.Forms.Padding(10);
        grpLocation.Text = "ĐỊA ĐIỂM & BẢN ĐỒ";

        lblDiaDiem.AutoSize = true;
        lblDiaDiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblDiaDiem.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblDiaDiem.Location = new System.Drawing.Point(12, 36);
        lblDiaDiem.MaximumSize = new System.Drawing.Size(340, 0);

        btnOpenMap.AutoSize = true;
        btnOpenMap.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnOpenMap.Cursor = System.Windows.Forms.Cursors.Hand;
        btnOpenMap.FlatAppearance.BorderSize = 0;
        btnOpenMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnOpenMap.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnOpenMap.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
        btnOpenMap.Location = new System.Drawing.Point(12, 110);
        btnOpenMap.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
        btnOpenMap.Text = "📍 Mở vị trí trên Google Maps";
        btnOpenMap.UseVisualStyleBackColor = false;

        // FrmChiTietTinBao
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(244, 239, 230);
        ClientSize = new System.Drawing.Size(1060, 700);
        Controls.Add(tblBody);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(900, 600);
        Name = "FrmChiTietTinBao";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Hồ sơ Tin báo";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        tblBody.ResumeLayout(false);
        pnlLeft.ResumeLayout(false);
        grpContent.ResumeLayout(false);
        grpContent.PerformLayout();
        grpImages.ResumeLayout(false);
        grpProcess.ResumeLayout(false);
        grpProcess.PerformLayout();
        flpProcessBtns.ResumeLayout(false);
        flpProcessBtns.PerformLayout();
        pnlRight.ResumeLayout(false);
        grpReporter.ResumeLayout(false);
        grpReporter.PerformLayout();
        grpLocation.ResumeLayout(false);
        grpLocation.PerformLayout();
        ResumeLayout(false);
    }
}
