#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyDoVat
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.FlowLayoutPanel pnlTop = null!;
    private System.Windows.Forms.Label lblKw = null!;
    private DeathManagement.API.Forms.ImeSearchTextBox txtKeyword = null!;
    private System.Windows.Forms.Label lblLoai = null!;
    private System.Windows.Forms.ComboBox cboLoai = null!;
    private System.Windows.Forms.Label lblHs = null!;
    private System.Windows.Forms.NumericUpDown nudMaHoSo = null!;
    private System.Windows.Forms.Button btnTim = null!;
    private System.Windows.Forms.Button btnThem = null!;
    private System.Windows.Forms.Panel pnlGridHost = null!;
    private System.Windows.Forms.Panel pnlBorder = null!;
    private System.Windows.Forms.DataGridView dgv = null!;
    private System.Windows.Forms.Panel pnlBottom = null!;
    private System.Windows.Forms.Label lblStatus = null!;
    private System.Windows.Forms.FlowLayoutPanel flpActions = null!;
    private System.Windows.Forms.Button btnMoHoSo = null!;
    private System.Windows.Forms.Button btnAnhDoVat = null!;
    private System.Windows.Forms.Button btnSua = null!;
    private System.Windows.Forms.Button btnXoa = null!;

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
        pnlTop = new System.Windows.Forms.FlowLayoutPanel();
        lblKw = new System.Windows.Forms.Label();
        txtKeyword = new DeathManagement.API.Forms.ImeSearchTextBox();
        lblLoai = new System.Windows.Forms.Label();
        cboLoai = new System.Windows.Forms.ComboBox();
        lblHs = new System.Windows.Forms.Label();
        nudMaHoSo = new System.Windows.Forms.NumericUpDown();
        btnTim = new System.Windows.Forms.Button();
        btnThem = new System.Windows.Forms.Button();
        pnlGridHost = new System.Windows.Forms.Panel();
        pnlBorder = new System.Windows.Forms.Panel();
        dgv = new System.Windows.Forms.DataGridView();
        pnlBottom = new System.Windows.Forms.Panel();
        lblStatus = new System.Windows.Forms.Label();
        flpActions = new System.Windows.Forms.FlowLayoutPanel();
        btnMoHoSo = new System.Windows.Forms.Button();
        btnAnhDoVat = new System.Windows.Forms.Button();
        btnSua = new System.Windows.Forms.Button();
        btnXoa = new System.Windows.Forms.Button();
        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(nudMaHoSo)).BeginInit();
        pnlGridHost.SuspendLayout();
        pnlBorder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgv)).BeginInit();
        pnlBottom.SuspendLayout();
        flpActions.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.BackColor = System.Drawing.Color.White;
        pnlTop.Controls.Add(lblKw);
        pnlTop.Controls.Add(txtKeyword);
        pnlTop.Controls.Add(lblLoai);
        pnlTop.Controls.Add(cboLoai);
        pnlTop.Controls.Add(lblHs);
        pnlTop.Controls.Add(nudMaHoSo);
        pnlTop.Controls.Add(btnTim);
        pnlTop.Controls.Add(btnThem);
        pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTop.Location = new System.Drawing.Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new System.Windows.Forms.Padding(12, 11, 12, 8);
        pnlTop.Size = new System.Drawing.Size(1104, 56);
        pnlTop.TabIndex = 0;
        pnlTop.WrapContents = true;
        pnlTop.AutoSize = true;

        lblKw.AutoSize = true;
        lblKw.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblKw.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
        lblKw.Text = "Từ khóa:";

        txtKeyword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtKeyword.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Tìm tên đồ vật, mô tả, mã hồ sơ...";
        txtKeyword.Size = new System.Drawing.Size(240, 24);

        lblLoai.AutoSize = true;
        lblLoai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblLoai.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
        lblLoai.Text = "Loại:";

        cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboLoai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboLoai.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
        cboLoai.Name = "cboLoai";
        cboLoai.Size = new System.Drawing.Size(190, 24);

        lblHs.AutoSize = true;
        lblHs.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblHs.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
        lblHs.Text = "Mã HS (0=Tất cả):";

        nudMaHoSo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        nudMaHoSo.Margin = new System.Windows.Forms.Padding(0, 2, 12, 0);
        nudMaHoSo.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
        nudMaHoSo.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        nudMaHoSo.Name = "nudMaHoSo";
        nudMaHoSo.Size = new System.Drawing.Size(110, 24);

        btnTim.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTim.FlatAppearance.BorderSize = 0;
        btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnTim.ForeColor = System.Drawing.Color.White;
        btnTim.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        btnTim.Name = "btnTim";
        btnTim.Size = new System.Drawing.Size(95, 32);
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;

        btnThem.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnThem.ForeColor = System.Drawing.Color.White;
        btnThem.Name = "btnThem";
        btnThem.Size = new System.Drawing.Size(140, 32);
        btnThem.Text = "+ Thêm đồ vật";
        btnThem.UseVisualStyleBackColor = false;

        // pnlGridHost
        pnlGridHost.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlGridHost.Controls.Add(pnlBorder);
        pnlGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridHost.Location = new System.Drawing.Point(0, 56);
        pnlGridHost.Name = "pnlGridHost";
        pnlGridHost.Padding = new System.Windows.Forms.Padding(12);
        pnlGridHost.Size = new System.Drawing.Size(1104, 513);
        pnlGridHost.TabIndex = 1;

        pnlBorder.BackColor = System.Drawing.Color.White;
        pnlBorder.Controls.Add(dgv);
        pnlBorder.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBorder.Name = "pnlBorder";

        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoGenerateColumns = false;
        dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = System.Drawing.Color.White;
        dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgv.ColumnHeadersHeight = 36;
        dgv.Dock = System.Windows.Forms.DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlBottom
        pnlBottom.BackColor = System.Drawing.Color.White;
        pnlBottom.Controls.Add(lblStatus);
        pnlBottom.Controls.Add(flpActions);
        pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlBottom.Location = new System.Drawing.Point(0, 569);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Size = new System.Drawing.Size(1104, 52);
        pnlBottom.TabIndex = 2;

        lblStatus.AutoSize = true;
        lblStatus.Dock = System.Windows.Forms.DockStyle.Left;
        lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblStatus.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new System.Windows.Forms.Padding(14, 10, 0, 0);

        flpActions.AutoSize = true;
        flpActions.BackColor = System.Drawing.Color.Transparent;
        flpActions.Controls.Add(btnMoHoSo);
        flpActions.Controls.Add(btnAnhDoVat);
        flpActions.Controls.Add(btnSua);
        flpActions.Controls.Add(btnXoa);
        flpActions.Dock = System.Windows.Forms.DockStyle.Right;
        flpActions.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        flpActions.Padding = new System.Windows.Forms.Padding(0, 9, 12, 0);
        flpActions.WrapContents = false;

        btnMoHoSo.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnMoHoSo.Cursor = System.Windows.Forms.Cursors.Hand;
        btnMoHoSo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnMoHoSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnMoHoSo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnMoHoSo.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnMoHoSo.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        btnMoHoSo.Name = "btnMoHoSo";
        btnMoHoSo.Size = new System.Drawing.Size(155, 32);
        btnMoHoSo.Text = "Xem hồ sơ thi thể";
        btnMoHoSo.UseVisualStyleBackColor = false;

        btnAnhDoVat.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        btnAnhDoVat.Cursor = System.Windows.Forms.Cursors.Hand;
        btnAnhDoVat.FlatAppearance.BorderSize = 0;
        btnAnhDoVat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAnhDoVat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnAnhDoVat.ForeColor = System.Drawing.Color.White;
        btnAnhDoVat.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        btnAnhDoVat.Name = "btnAnhDoVat";
        btnAnhDoVat.Size = new System.Drawing.Size(130, 32);
        btnAnhDoVat.Text = "📷 Ảnh đồ vật";
        btnAnhDoVat.UseVisualStyleBackColor = false;

        btnSua.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSua.FlatAppearance.BorderSize = 0;
        btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnSua.ForeColor = System.Drawing.Color.White;
        btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        btnSua.Name = "btnSua";
        btnSua.Size = new System.Drawing.Size(115, 32);
        btnSua.Text = "Chỉnh sửa";
        btnSua.UseVisualStyleBackColor = false;

        btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXoa.FlatAppearance.BorderSize = 0;
        btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnXoa.ForeColor = System.Drawing.Color.White;
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new System.Drawing.Size(85, 32);
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;

        // FrmQuanLyDoVat
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1104, 621);
        Controls.Add(pnlGridHost);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(880, 500);
        Name = "FrmQuanLyDoVat";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Quản lý Đồ vật cá nhân & Di vật";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(nudMaHoSo)).EndInit();
        pnlGridHost.ResumeLayout(false);
        pnlBorder.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgv)).EndInit();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        flpActions.ResumeLayout(false);
        ResumeLayout(false);
    }
}
