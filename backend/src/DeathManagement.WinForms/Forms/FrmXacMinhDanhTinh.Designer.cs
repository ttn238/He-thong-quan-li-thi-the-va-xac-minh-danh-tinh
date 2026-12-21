#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmXacMinhDanhTinh
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.SplitContainer split = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlLeftFilter = null!;
    private System.Windows.Forms.ComboBox cboTrangThai = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.DataGridView dgvPhien = null!;
    private System.Windows.Forms.Panel pnlRight = null!;
    private System.Windows.Forms.Panel pnlPairInfo = null!;
    private System.Windows.Forms.Label lblPairTitle = null!;
    private System.Windows.Forms.Label lblPairMeta = null!;
    private System.Windows.Forms.TableLayoutPanel pnlForm = null!;
    private System.Windows.Forms.ComboBox cboPhuongPhap = null!;
    private System.Windows.Forms.Panel pnlConfidence = null!;
    private System.Windows.Forms.TrackBar trkChacChan = null!;
    private System.Windows.Forms.NumericUpDown nudChacChan = null!;
    private System.Windows.Forms.TextBox txtNhanXet = null!;
    private System.Windows.Forms.Panel pnlEvidence = null!;
    private System.Windows.Forms.TextBox txtBangChung = null!;
    private System.Windows.Forms.Button btnChonBangChung = null!;
    private System.Windows.Forms.TextBox txtYKienDuyet = null!;
    private System.Windows.Forms.FlowLayoutPanel flpButtons = null!;
    private System.Windows.Forms.Button btnKetLuanKhop = null!;
    private System.Windows.Forms.Button btnKetLuanKhongKhop = null!;
    private System.Windows.Forms.Button btnDuyet = null!;
    private System.Windows.Forms.Button btnTuChoiDuyet = null!;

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
        split = new System.Windows.Forms.SplitContainer();
        pnlLeftFilter = new System.Windows.Forms.FlowLayoutPanel();
        cboTrangThai = new System.Windows.Forms.ComboBox();
        btnLamMoi = new System.Windows.Forms.Button();
        dgvPhien = new System.Windows.Forms.DataGridView();
        pnlRight = new System.Windows.Forms.Panel();
        pnlPairInfo = new System.Windows.Forms.Panel();
        lblPairTitle = new System.Windows.Forms.Label();
        lblPairMeta = new System.Windows.Forms.Label();
        pnlForm = new System.Windows.Forms.TableLayoutPanel();
        cboPhuongPhap = new System.Windows.Forms.ComboBox();
        pnlConfidence = new System.Windows.Forms.Panel();
        trkChacChan = new System.Windows.Forms.TrackBar();
        nudChacChan = new System.Windows.Forms.NumericUpDown();
        txtNhanXet = new System.Windows.Forms.TextBox();
        pnlEvidence = new System.Windows.Forms.Panel();
        txtBangChung = new System.Windows.Forms.TextBox();
        btnChonBangChung = new System.Windows.Forms.Button();
        txtYKienDuyet = new System.Windows.Forms.TextBox();
        flpButtons = new System.Windows.Forms.FlowLayoutPanel();
        btnKetLuanKhop = new System.Windows.Forms.Button();
        btnKetLuanKhongKhop = new System.Windows.Forms.Button();
        btnDuyet = new System.Windows.Forms.Button();
        btnTuChoiDuyet = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(split)).BeginInit();
        split.Panel1.SuspendLayout();
        split.Panel2.SuspendLayout();
        split.SuspendLayout();
        pnlLeftFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvPhien)).BeginInit();
        pnlRight.SuspendLayout();
        pnlPairInfo.SuspendLayout();
        pnlConfidence.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(trkChacChan)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(nudChacChan)).BeginInit();
        pnlEvidence.SuspendLayout();
        flpButtons.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1240, 62);
        pnlHeader.TabIndex = 0;

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(16, 10);
        lblHeaderTitle.Text = "THẨM TRA, KẾT LUẬN & PHÊ DUYỆT XÁC MINH DANH TÍNH";
        lblHeaderTitle.UseMnemonic = false;

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(16, 36);
        lblHeaderSub.Text = "Cán bộ thẩm tra đánh giá bằng chứng → Kết luận Khớp / Không khớp → Trình lãnh đạo phê duyệt";
        lblHeaderSub.UseMnemonic = false;

        // split
        split.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        split.Dock = System.Windows.Forms.DockStyle.Fill;
        split.Location = new System.Drawing.Point(0, 62);
        split.Name = "split";
        split.Padding = new System.Windows.Forms.Padding(12);
        split.Panel1.Controls.Add(dgvPhien);
        split.Panel1.Controls.Add(pnlLeftFilter);
        split.Panel2.Controls.Add(pnlRight);
        split.Size = new System.Drawing.Size(1240, 658);
        split.SplitterDistance = 430;
        split.TabIndex = 1;

        // pnlLeftFilter
        pnlLeftFilter.BackColor = System.Drawing.Color.White;
        pnlLeftFilter.Controls.Add(cboTrangThai);
        pnlLeftFilter.Controls.Add(btnLamMoi);
        pnlLeftFilter.Dock = System.Windows.Forms.DockStyle.Top;
        pnlLeftFilter.Height = 42;
        pnlLeftFilter.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
        pnlLeftFilter.WrapContents = false;

        cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new System.Drawing.Size(185, 23);

        btnLamMoi.AutoSize = true;
        btnLamMoi.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatAppearance.BorderSize = 0;
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnLamMoi.Text = "↻ Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;

        // dgvPhien
        dgvPhien.AllowUserToAddRows = false;
        dgvPhien.AllowUserToDeleteRows = false;
        dgvPhien.AutoGenerateColumns = false;
        dgvPhien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhien.BackgroundColor = System.Drawing.Color.White;
        dgvPhien.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvPhien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPhien.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvPhien.EnableHeadersVisualStyles = false;
        dgvPhien.MultiSelect = false;
        dgvPhien.ReadOnly = true;
        dgvPhien.RowHeadersVisible = false;
        dgvPhien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlRight
        pnlRight.AutoScroll = true;
        pnlRight.BackColor = System.Drawing.Color.White;
        pnlRight.Controls.Add(flpButtons);
        pnlRight.Controls.Add(pnlForm);
        pnlRight.Controls.Add(pnlPairInfo);
        pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlRight.Padding = new System.Windows.Forms.Padding(16);

        // pnlPairInfo
        pnlPairInfo.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        pnlPairInfo.Controls.Add(lblPairTitle);
        pnlPairInfo.Controls.Add(lblPairMeta);
        pnlPairInfo.Dock = System.Windows.Forms.DockStyle.Top;
        pnlPairInfo.Height = 64;
        pnlPairInfo.Padding = new System.Windows.Forms.Padding(10);

        lblPairTitle.AutoSize = true;
        lblPairTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        lblPairTitle.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblPairTitle.Location = new System.Drawing.Point(10, 8);
        lblPairTitle.Text = "Chưa chọn phiên xác minh";

        lblPairMeta.AutoSize = true;
        lblPairMeta.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblPairMeta.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblPairMeta.Location = new System.Drawing.Point(10, 34);

        // pnlForm
        pnlForm.ColumnCount = 2;
        pnlForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
        pnlForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        pnlForm.Dock = System.Windows.Forms.DockStyle.Top;
        pnlForm.Height = 365;
        pnlForm.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);

        cboPhuongPhap.Dock = System.Windows.Forms.DockStyle.Fill;
        cboPhuongPhap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        pnlConfidence.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlConfidence.Height = 40;
        pnlConfidence.Controls.Add(trkChacChan);
        pnlConfidence.Controls.Add(nudChacChan);

        trkChacChan.Dock = System.Windows.Forms.DockStyle.Fill;
        trkChacChan.Maximum = 100;
        trkChacChan.Minimum = 0;
        trkChacChan.TickFrequency = 10;
        trkChacChan.Value = 80;

        nudChacChan.Dock = System.Windows.Forms.DockStyle.Right;
        nudChacChan.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        nudChacChan.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        nudChacChan.Value = new decimal(new int[] { 80, 0, 0, 0 });
        nudChacChan.Width = 70;

        txtNhanXet.Dock = System.Windows.Forms.DockStyle.Fill;
        txtNhanXet.Multiline = true;
        txtNhanXet.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        pnlEvidence.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlEvidence.Height = 68;
        pnlEvidence.Controls.Add(txtBangChung);
        pnlEvidence.Controls.Add(btnChonBangChung);

        txtBangChung.Dock = System.Windows.Forms.DockStyle.Fill;
        txtBangChung.Multiline = true;
        txtBangChung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        btnChonBangChung.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnChonBangChung.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChonBangChung.Dock = System.Windows.Forms.DockStyle.Right;
        btnChonBangChung.FlatAppearance.BorderSize = 0;
        btnChonBangChung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChonBangChung.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnChonBangChung.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnChonBangChung.Text = "📎 Chọn tệp bằng chứng";
        btnChonBangChung.UseVisualStyleBackColor = false;
        btnChonBangChung.Width = 210;

        txtYKienDuyet.Dock = System.Windows.Forms.DockStyle.Fill;
        txtYKienDuyet.Multiline = true;
        txtYKienDuyet.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // flpButtons
        flpButtons.Controls.Add(btnKetLuanKhop);
        flpButtons.Controls.Add(btnKetLuanKhongKhop);
        flpButtons.Controls.Add(btnDuyet);
        flpButtons.Controls.Add(btnTuChoiDuyet);
        flpButtons.Dock = System.Windows.Forms.DockStyle.Top;
        flpButtons.AutoSize = true;
        flpButtons.WrapContents = true;
        flpButtons.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);

        btnKetLuanKhop.AutoSize = true;
        btnKetLuanKhop.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnKetLuanKhop.Cursor = System.Windows.Forms.Cursors.Hand;
        btnKetLuanKhop.FlatAppearance.BorderSize = 0;
        btnKetLuanKhop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnKetLuanKhop.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnKetLuanKhop.ForeColor = System.Drawing.Color.White;
        btnKetLuanKhop.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnKetLuanKhop.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        btnKetLuanKhop.Text = "✓ Trình duyệt kết luận khớp";
        btnKetLuanKhop.UseVisualStyleBackColor = false;

        btnKetLuanKhongKhop.AutoSize = true;
        btnKetLuanKhongKhop.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
        btnKetLuanKhongKhop.Cursor = System.Windows.Forms.Cursors.Hand;
        btnKetLuanKhongKhop.FlatAppearance.BorderSize = 0;
        btnKetLuanKhongKhop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnKetLuanKhongKhop.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnKetLuanKhongKhop.ForeColor = System.Drawing.Color.White;
        btnKetLuanKhongKhop.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnKetLuanKhongKhop.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        btnKetLuanKhongKhop.Text = "✕ Kết luận KHÔNG KHỚP";
        btnKetLuanKhongKhop.UseVisualStyleBackColor = false;

        btnDuyet.AutoSize = true;
        btnDuyet.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
        btnDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDuyet.FlatAppearance.BorderSize = 0;
        btnDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDuyet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnDuyet.ForeColor = System.Drawing.Color.White;
        btnDuyet.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnDuyet.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        btnDuyet.Text = "✅ Phê duyệt xác minh";
        btnDuyet.UseVisualStyleBackColor = false;

        btnTuChoiDuyet.AutoSize = true;
        btnTuChoiDuyet.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnTuChoiDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTuChoiDuyet.FlatAppearance.BorderSize = 0;
        btnTuChoiDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTuChoiDuyet.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTuChoiDuyet.ForeColor = System.Drawing.Color.White;
        btnTuChoiDuyet.Margin = new System.Windows.Forms.Padding(0, 0, 8, 6);
        btnTuChoiDuyet.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
        btnTuChoiDuyet.Text = "⛔ Từ chối phê duyệt";
        btnTuChoiDuyet.UseVisualStyleBackColor = false;

        // FrmXacMinhDanhTinh
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1240, 720);
        Controls.Add(split);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1020, 620);
        Name = "FrmXacMinhDanhTinh";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Thẩm tra, Kết luận & Phê duyệt Xác minh danh tính";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        split.Panel1.ResumeLayout(false);
        split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(split)).EndInit();
        split.ResumeLayout(false);
        pnlLeftFilter.ResumeLayout(false);
        pnlLeftFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvPhien)).EndInit();
        pnlRight.ResumeLayout(false);
        pnlPairInfo.ResumeLayout(false);
        pnlPairInfo.PerformLayout();
        pnlConfidence.ResumeLayout(false);
        pnlConfidence.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(trkChacChan)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(nudChacChan)).EndInit();
        pnlEvidence.ResumeLayout(false);
        pnlEvidence.PerformLayout();
        flpButtons.ResumeLayout(false);
        flpButtons.PerformLayout();
        ResumeLayout(false);
    }
}
