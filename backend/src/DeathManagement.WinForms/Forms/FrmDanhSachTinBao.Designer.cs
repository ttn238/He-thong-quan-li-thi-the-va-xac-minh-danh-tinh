#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmDanhSachTinBao
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.TableLayoutPanel pnlFilterContainer = null!;
    private System.Windows.Forms.FlowLayoutPanel row1 = null!;
    private System.Windows.Forms.Label lblKeyword = null!;
    private DeathManagement.API.Forms.ImeSearchTextBox txtKeyword = null!;
    private System.Windows.Forms.Label lblLoaiTin = null!;
    private System.Windows.Forms.ComboBox cboLoaiTinBao = null!;
    private System.Windows.Forms.Label lblNguonTin = null!;
    private System.Windows.Forms.ComboBox cboNguonTin = null!;
    private System.Windows.Forms.Label lblUuTien = null!;
    private System.Windows.Forms.ComboBox cboUuTien = null!;
    private System.Windows.Forms.Label lblTrangThai = null!;
    private System.Windows.Forms.ComboBox cboTrangThai = null!;
    private System.Windows.Forms.FlowLayoutPanel row2 = null!;
    private System.Windows.Forms.Button btnSearch = null!;
    private System.Windows.Forms.Button btnReset = null!;
    private System.Windows.Forms.Button btnCreate = null!;
    private System.Windows.Forms.DataGridView grid = null!;
    private System.Windows.Forms.FlowLayoutPanel footer = null!;
    private System.Windows.Forms.Button btnPrevious = null!;
    private System.Windows.Forms.Button btnNext = null!;
    private System.Windows.Forms.Label lblPaging = null!;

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
        pnlHeader = new Panel();
        lblHeaderTitle = new Label();
        lblHeaderSub = new Label();
        pnlFilterContainer = new TableLayoutPanel();
        row2 = new FlowLayoutPanel();
        btnSearch = new Button();
        btnReset = new Button();
        btnCreate = new Button();
        row1 = new FlowLayoutPanel();
        lblKeyword = new Label();
        txtKeyword = new ImeSearchTextBox();
        lblLoaiTin = new Label();
        cboLoaiTinBao = new ComboBox();
        lblNguonTin = new Label();
        cboNguonTin = new ComboBox();
        lblUuTien = new Label();
        cboUuTien = new ComboBox();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        grid = new DataGridView();
        footer = new FlowLayoutPanel();
        btnPrevious = new Button();
        btnNext = new Button();
        lblPaging = new Label();
        pnlHeader.SuspendLayout();
        pnlFilterContainer.SuspendLayout();
        row2.SuspendLayout();
        row1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        footer.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1344, 64);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHeaderTitle.ForeColor = Color.White;
        lblHeaderTitle.Location = new Point(18, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(391, 25);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "DANH SÁCH & TRA CỨU TIN BÁO SỰ VIỆC";
        lblHeaderTitle.UseMnemonic = false;
        // 
        // lblHeaderSub
        // 
        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new Font("Segoe UI", 8.5F);
        lblHeaderSub.ForeColor = Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new Point(18, 36);
        lblHeaderSub.Name = "lblHeaderSub";
        lblHeaderSub.Size = new Size(662, 20);
        lblHeaderSub.TabIndex = 1;
        lblHeaderSub.Text = "Lọc theo mức ưu tiên hoặc tìm mã tin. Bấm đúp vào dòng để xem và xử lý.";
        lblHeaderSub.UseMnemonic = false;
        // 
        // pnlFilterContainer
        // 
        pnlFilterContainer.AutoSize = true;
        pnlFilterContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFilterContainer.BackColor = Color.White;
        pnlFilterContainer.ColumnCount = 1;
        pnlFilterContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlFilterContainer.RowCount = 2;
        pnlFilterContainer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlFilterContainer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlFilterContainer.Controls.Add(row1, 0, 0);
        pnlFilterContainer.Controls.Add(row2, 0, 1);
        pnlFilterContainer.Dock = DockStyle.Top;
        pnlFilterContainer.Location = new Point(0, 64);
        pnlFilterContainer.Name = "pnlFilterContainer";
        pnlFilterContainer.Padding = new Padding(12, 8, 12, 8);
        pnlFilterContainer.Size = new Size(1344, 104);
        pnlFilterContainer.TabIndex = 1;
        // 
        // row2
        // 
        row2.AutoSize = true;
        row2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        row2.Controls.Add(btnSearch);
        row2.Controls.Add(btnReset);
        row2.Controls.Add(btnCreate);
        row2.Dock = DockStyle.Fill;
        row2.Location = new Point(12, 49);
        row2.Margin = new Padding(0);
        row2.Name = "row2";
        row2.Padding = new Padding(0, 2, 0, 2);
        row2.Size = new Size(1320, 47);
        row2.TabIndex = 0;
        // 
        // btnSearch
        // 
        btnSearch.AutoSize = true;
        btnSearch.BackColor = Color.FromArgb(37, 99, 235);
        btnSearch.Cursor = Cursors.Hand;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(3, 5);
        btnSearch.Name = "btnSearch";
        btnSearch.Padding = new Padding(8, 2, 8, 2);
        btnSearch.Size = new Size(128, 37);
        btnSearch.TabIndex = 0;
        btnSearch.Text = "🔍 Tìm kiếm";
        btnSearch.UseVisualStyleBackColor = false;
        // 
        // btnReset
        // 
        btnReset.AutoSize = true;
        btnReset.BackColor = Color.FromArgb(226, 232, 240);
        btnReset.Cursor = Cursors.Hand;
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.ForeColor = Color.FromArgb(15, 39, 68);
        btnReset.Location = new Point(137, 5);
        btnReset.Name = "btnReset";
        btnReset.Padding = new Padding(8, 2, 8, 2);
        btnReset.Size = new Size(108, 37);
        btnReset.TabIndex = 1;
        btnReset.Text = "🔄 Đặt lại";
        btnReset.UseVisualStyleBackColor = false;
        // 
        // btnCreate
        // 
        btnCreate.AutoSize = true;
        btnCreate.BackColor = Color.FromArgb(15, 39, 68);
        btnCreate.Cursor = Cursors.Hand;
        btnCreate.FlatStyle = FlatStyle.Flat;
        btnCreate.ForeColor = Color.White;
        btnCreate.Location = new Point(251, 5);
        btnCreate.Name = "btnCreate";
        btnCreate.Padding = new Padding(8, 2, 8, 2);
        btnCreate.Size = new Size(144, 37);
        btnCreate.TabIndex = 2;
        btnCreate.Text = "+ Thêm tin báo";
        btnCreate.UseVisualStyleBackColor = false;
        // 
        // row1
        // 
        row1.AutoSize = true;
        row1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        row1.Controls.Add(lblKeyword);
        row1.Controls.Add(txtKeyword);
        row1.Controls.Add(lblLoaiTin);
        row1.Controls.Add(cboLoaiTinBao);
        row1.Controls.Add(lblNguonTin);
        row1.Controls.Add(cboNguonTin);
        row1.Controls.Add(lblUuTien);
        row1.Controls.Add(cboUuTien);
        row1.Controls.Add(lblTrangThai);
        row1.Controls.Add(cboTrangThai);
        row1.Dock = DockStyle.Fill;
        row1.Location = new Point(12, 8);
        row1.Margin = new Padding(0);
        row1.Name = "row1";
        row1.Padding = new Padding(0, 2, 0, 4);
        row1.Size = new Size(1320, 41);
        row1.TabIndex = 1;
        // 
        // lblKeyword
        // 
        lblKeyword.AutoSize = true;
        lblKeyword.Location = new Point(0, 8);
        lblKeyword.Margin = new Padding(0, 6, 2, 0);
        lblKeyword.Name = "lblKeyword";
        lblKeyword.Size = new Size(77, 21);
        lblKeyword.TabIndex = 0;
        lblKeyword.Text = "Tìm kiếm:";
        // 
        // txtKeyword
        // 
        txtKeyword.Location = new Point(82, 5);
        txtKeyword.MaxLength = 200;
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Mã tin (TB...) hoặc tiêu đề...";
        txtKeyword.Size = new Size(220, 29);
        txtKeyword.TabIndex = 1;
        // 
        // lblLoaiTin
        // 
        lblLoaiTin.AutoSize = true;
        lblLoaiTin.Location = new Point(313, 8);
        lblLoaiTin.Margin = new Padding(8, 6, 2, 0);
        lblLoaiTin.Name = "lblLoaiTin";
        lblLoaiTin.Size = new Size(64, 21);
        lblLoaiTin.TabIndex = 2;
        lblLoaiTin.Text = "Loại tin:";
        // 
        // cboLoaiTinBao
        // 
        cboLoaiTinBao.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoaiTinBao.Location = new Point(382, 5);
        cboLoaiTinBao.Name = "cboLoaiTinBao";
        cboLoaiTinBao.Size = new Size(175, 29);
        cboLoaiTinBao.TabIndex = 3;
        // 
        // lblNguonTin
        // 
        lblNguonTin.AutoSize = true;
        lblNguonTin.Location = new Point(568, 8);
        lblNguonTin.Margin = new Padding(8, 6, 2, 0);
        lblNguonTin.Name = "lblNguonTin";
        lblNguonTin.Size = new Size(83, 21);
        lblNguonTin.TabIndex = 4;
        lblNguonTin.Text = "Nguồn tin:";
        // 
        // cboNguonTin
        // 
        cboNguonTin.DropDownStyle = ComboBoxStyle.DropDownList;
        cboNguonTin.Location = new Point(656, 5);
        cboNguonTin.Name = "cboNguonTin";
        cboNguonTin.Size = new Size(140, 29);
        cboNguonTin.TabIndex = 5;
        // 
        // lblUuTien
        // 
        lblUuTien.AutoSize = true;
        lblUuTien.Location = new Point(807, 8);
        lblUuTien.Margin = new Padding(8, 6, 2, 0);
        lblUuTien.Name = "lblUuTien";
        lblUuTien.Size = new Size(63, 21);
        lblUuTien.TabIndex = 6;
        lblUuTien.Text = "Ưu tiên:";
        // 
        // cboUuTien
        // 
        cboUuTien.DropDownStyle = ComboBoxStyle.DropDownList;
        cboUuTien.Location = new Point(875, 5);
        cboUuTien.Name = "cboUuTien";
        cboUuTien.Size = new Size(145, 29);
        cboUuTien.TabIndex = 7;
        // 
        // lblTrangThai
        // 
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(1031, 8);
        lblTrangThai.Margin = new Padding(8, 6, 2, 0);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(82, 21);
        lblTrangThai.TabIndex = 8;
        lblTrangThai.Text = "Trạng thái:";
        // 
        // cboTrangThai
        // 
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Location = new Point(1118, 5);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(165, 29);
        cboTrangThai.TabIndex = 9;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.Location = new Point(0, 168);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowHeadersWidth = 51;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1344, 525);
        grid.TabIndex = 2;
        // 
        // footer
        // 
        footer.BackColor = Color.White;
        footer.Controls.Add(btnPrevious);
        footer.Controls.Add(btnNext);
        footer.Controls.Add(lblPaging);
        footer.Dock = DockStyle.Bottom;
        footer.Location = new Point(0, 693);
        footer.Name = "footer";
        footer.Padding = new Padding(12, 8, 12, 8);
        footer.Size = new Size(1344, 48);
        footer.TabIndex = 3;
        // 
        // btnPrevious
        // 
        btnPrevious.AutoSize = true;
        btnPrevious.Location = new Point(15, 11);
        btnPrevious.Name = "btnPrevious";
        btnPrevious.Padding = new Padding(6, 2, 6, 2);
        btnPrevious.Size = new Size(130, 35);
        btnPrevious.TabIndex = 0;
        btnPrevious.Text = "◀ Trang trước";
        btnPrevious.UseVisualStyleBackColor = true;
        // 
        // btnNext
        // 
        btnNext.AutoSize = true;
        btnNext.Location = new Point(151, 11);
        btnNext.Name = "btnNext";
        btnNext.Padding = new Padding(6, 2, 6, 2);
        btnNext.Size = new Size(117, 35);
        btnNext.TabIndex = 1;
        btnNext.Text = "Trang sau ▶";
        btnNext.UseVisualStyleBackColor = true;
        // 
        // lblPaging
        // 
        lblPaging.AutoSize = true;
        lblPaging.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPaging.ForeColor = Color.FromArgb(15, 39, 68);
        lblPaging.Location = new Point(274, 8);
        lblPaging.Name = "lblPaging";
        lblPaging.Padding = new Padding(8, 8, 8, 0);
        lblPaging.Size = new Size(16, 28);
        lblPaging.TabIndex = 2;
        // 
        // FrmDanhSachTinBao
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1344, 741);
        Controls.Add(grid);
        Controls.Add(pnlFilterContainer);
        Controls.Add(footer);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(1000, 580);
        Name = "FrmDanhSachTinBao";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Danh sách tin báo sự việc";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFilterContainer.ResumeLayout(false);
        pnlFilterContainer.PerformLayout();
        row2.ResumeLayout(false);
        row2.PerformLayout();
        row1.ResumeLayout(false);
        row1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
