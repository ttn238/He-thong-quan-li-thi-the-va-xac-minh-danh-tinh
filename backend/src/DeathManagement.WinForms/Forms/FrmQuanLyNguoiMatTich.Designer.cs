#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyNguoiMatTich
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.TableLayoutPanel pnlFilterContainer = null!;
    private System.Windows.Forms.FlowLayoutPanel row1 = null!;
    private System.Windows.Forms.Label lblKeyword = null!;
    private DeathManagement.API.Forms.ImeSearchTextBox txtKeyword = null!;
    private System.Windows.Forms.Label lblNoiMatTich = null!;
    private System.Windows.Forms.TextBox txtNoiMatTich = null!;
    private System.Windows.Forms.Label lblGender = null!;
    private System.Windows.Forms.ComboBox cboGender = null!;
    private System.Windows.Forms.Label lblStatus = null!;
    private System.Windows.Forms.ComboBox cboStatus = null!;
    private System.Windows.Forms.FlowLayoutPanel row2 = null!;
    private System.Windows.Forms.Label lblFrom = null!;
    private System.Windows.Forms.DateTimePicker dtpFrom = null!;
    private System.Windows.Forms.Label lblTo = null!;
    private System.Windows.Forms.DateTimePicker dtpTo = null!;
    private System.Windows.Forms.CheckBox chkFilterAge = null!;
    private System.Windows.Forms.NumericUpDown numAgeMin = null!;
    private System.Windows.Forms.Label lblAgeDash = null!;
    private System.Windows.Forms.NumericUpDown numAgeMax = null!;
    private System.Windows.Forms.Label lblAgeUnit = null!;
    private System.Windows.Forms.Button btnFilter = null!;
    private System.Windows.Forms.Button btnReset = null!;
    private System.Windows.Forms.FlowLayoutPanel row3 = null!;
    private System.Windows.Forms.Button btnViewDetail = null!;
    private System.Windows.Forms.Button btnCreate = null!;
    private System.Windows.Forms.Button btnEdit = null!;
    private System.Windows.Forms.Button btnDoiSanhNguoiLa = null!;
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
        pnlHeader = new System.Windows.Forms.Panel();
        lblHeaderTitle = new System.Windows.Forms.Label();
        lblHeaderSub = new System.Windows.Forms.Label();
        pnlFilterContainer = new System.Windows.Forms.TableLayoutPanel();
        row1 = new System.Windows.Forms.FlowLayoutPanel();
        lblKeyword = new System.Windows.Forms.Label();
        txtKeyword = new DeathManagement.API.Forms.ImeSearchTextBox();
        lblNoiMatTich = new System.Windows.Forms.Label();
        txtNoiMatTich = new System.Windows.Forms.TextBox();
        lblGender = new System.Windows.Forms.Label();
        cboGender = new System.Windows.Forms.ComboBox();
        lblStatus = new System.Windows.Forms.Label();
        cboStatus = new System.Windows.Forms.ComboBox();
        row2 = new System.Windows.Forms.FlowLayoutPanel();
        lblFrom = new System.Windows.Forms.Label();
        dtpFrom = new System.Windows.Forms.DateTimePicker();
        lblTo = new System.Windows.Forms.Label();
        dtpTo = new System.Windows.Forms.DateTimePicker();
        chkFilterAge = new System.Windows.Forms.CheckBox();
        numAgeMin = new System.Windows.Forms.NumericUpDown();
        lblAgeDash = new System.Windows.Forms.Label();
        numAgeMax = new System.Windows.Forms.NumericUpDown();
        lblAgeUnit = new System.Windows.Forms.Label();
        btnFilter = new System.Windows.Forms.Button();
        btnReset = new System.Windows.Forms.Button();
        row3 = new System.Windows.Forms.FlowLayoutPanel();
        btnViewDetail = new System.Windows.Forms.Button();
        btnCreate = new System.Windows.Forms.Button();
        btnEdit = new System.Windows.Forms.Button();
        btnDoiSanhNguoiLa = new System.Windows.Forms.Button();
        grid = new System.Windows.Forms.DataGridView();
        footer = new System.Windows.Forms.FlowLayoutPanel();
        btnPrevious = new System.Windows.Forms.Button();
        btnNext = new System.Windows.Forms.Button();
        lblPaging = new System.Windows.Forms.Label();
        pnlHeader.SuspendLayout();
        pnlFilterContainer.SuspendLayout();
        row1.SuspendLayout();
        row2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(numAgeMin)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(numAgeMax)).BeginInit();
        row3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(grid)).BeginInit();
        footer.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(1384, 64);
        pnlHeader.TabIndex = 0;

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
        lblHeaderTitle.Text = "QUẢN LÝ HỒ SƠ NGƯỜI MẤT TÍCH & BỘ LỌC ĐA TIÊU CHÍ";
        lblHeaderTitle.UseMnemonic = false;

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(18, 36);
        lblHeaderSub.Text = "Lọc kết hợp theo Giới tính, Trạng thái, Khoảng độ tuổi, Khoảng thời gian mất tích và Địa bàn xảy ra";
        lblHeaderSub.UseMnemonic = false;

        // pnlFilterContainer
        pnlFilterContainer.AutoSize = true;
        pnlFilterContainer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlFilterContainer.BackColor = System.Drawing.Color.White;
        pnlFilterContainer.ColumnCount = 1;
        pnlFilterContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        pnlFilterContainer.RowCount = 3;
        pnlFilterContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlFilterContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlFilterContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlFilterContainer.Controls.Add(row1, 0, 0);
        pnlFilterContainer.Controls.Add(row2, 0, 1);
        pnlFilterContainer.Controls.Add(row3, 0, 2);
        pnlFilterContainer.Dock = System.Windows.Forms.DockStyle.Top;
        pnlFilterContainer.Location = new System.Drawing.Point(0, 64);
        pnlFilterContainer.Name = "pnlFilterContainer";
        pnlFilterContainer.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        pnlFilterContainer.Size = new System.Drawing.Size(1384, 120);
        pnlFilterContainer.TabIndex = 1;

        row1.AutoSize = true;
        row1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        row1.Controls.Add(lblKeyword);
        row1.Controls.Add(txtKeyword);
        row1.Controls.Add(lblNoiMatTich);
        row1.Controls.Add(txtNoiMatTich);
        row1.Controls.Add(lblGender);
        row1.Controls.Add(cboGender);
        row1.Controls.Add(lblStatus);
        row1.Controls.Add(cboStatus);
        row1.Dock = System.Windows.Forms.DockStyle.Fill;
        row1.Margin = new System.Windows.Forms.Padding(0);
        row1.Padding = new System.Windows.Forms.Padding(0, 2, 0, 4);
        row1.WrapContents = true;

        lblKeyword.AutoSize = true;
        lblKeyword.Margin = new System.Windows.Forms.Padding(0, 6, 2, 0);
        lblKeyword.Text = "Tìm kiếm:";

        txtKeyword.MaxLength = 255;
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Họ tên, nơi mất tích, thân nhân/SĐT...";
        txtKeyword.Size = new System.Drawing.Size(210, 24);

        lblNoiMatTich.AutoSize = true;
        lblNoiMatTich.Margin = new System.Windows.Forms.Padding(8, 6, 2, 0);
        lblNoiMatTich.Text = "Nơi mất tích:";

        txtNoiMatTich.MaxLength = 255;
        txtNoiMatTich.Name = "txtNoiMatTich";
        txtNoiMatTich.PlaceholderText = "Tỉnh/TP, Quận/Huyện...";
        txtNoiMatTich.Size = new System.Drawing.Size(155, 24);

        lblGender.AutoSize = true;
        lblGender.Margin = new System.Windows.Forms.Padding(8, 6, 2, 0);
        lblGender.Text = "Giới tính:";

        cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboGender.Name = "cboGender";
        cboGender.Size = new System.Drawing.Size(125, 24);

        lblStatus.AutoSize = true;
        lblStatus.Margin = new System.Windows.Forms.Padding(8, 6, 2, 0);
        lblStatus.Text = "Trạng thái:";

        cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboStatus.Name = "cboStatus";
        cboStatus.Size = new System.Drawing.Size(160, 24);

        row2.AutoSize = true;
        row2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        row2.Controls.Add(lblFrom);
        row2.Controls.Add(dtpFrom);
        row2.Controls.Add(lblTo);
        row2.Controls.Add(dtpTo);
        row2.Controls.Add(chkFilterAge);
        row2.Controls.Add(numAgeMin);
        row2.Controls.Add(lblAgeDash);
        row2.Controls.Add(numAgeMax);
        row2.Controls.Add(lblAgeUnit);
        row2.Controls.Add(btnFilter);
        row2.Controls.Add(btnReset);
        row2.Dock = System.Windows.Forms.DockStyle.Fill;
        row2.Margin = new System.Windows.Forms.Padding(0);
        row2.Padding = new System.Windows.Forms.Padding(0, 2, 0, 4);
        row2.WrapContents = true;

        lblFrom.AutoSize = true;
        lblFrom.Margin = new System.Windows.Forms.Padding(0, 6, 2, 0);
        lblFrom.Text = "Mất tích từ:";

        dtpFrom.Checked = false;
        dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpFrom.Name = "dtpFrom";
        dtpFrom.ShowCheckBox = true;
        dtpFrom.Size = new System.Drawing.Size(132, 24);

        lblTo.AutoSize = true;
        lblTo.Margin = new System.Windows.Forms.Padding(6, 6, 2, 0);
        lblTo.Text = "Đến:";

        dtpTo.Checked = false;
        dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpTo.Name = "dtpTo";
        dtpTo.ShowCheckBox = true;
        dtpTo.Size = new System.Drawing.Size(132, 24);

        chkFilterAge.AutoSize = true;
        chkFilterAge.Margin = new System.Windows.Forms.Padding(8, 6, 2, 0);
        chkFilterAge.Name = "chkFilterAge";
        chkFilterAge.Text = "Lọc tuổi:";

        numAgeMin.Enabled = false;
        numAgeMin.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        numAgeMin.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numAgeMin.Name = "numAgeMin";
        numAgeMin.Size = new System.Drawing.Size(55, 24);

        lblAgeDash.AutoSize = true;
        lblAgeDash.Enabled = false;
        lblAgeDash.Margin = new System.Windows.Forms.Padding(2, 6, 2, 0);
        lblAgeDash.Text = "-";

        numAgeMax.Enabled = false;
        numAgeMax.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        numAgeMax.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numAgeMax.Name = "numAgeMax";
        numAgeMax.Size = new System.Drawing.Size(55, 24);
        numAgeMax.Value = new decimal(new int[] { 100, 0, 0, 0 });

        lblAgeUnit.AutoSize = true;
        lblAgeUnit.Margin = new System.Windows.Forms.Padding(2, 6, 12, 0);
        lblAgeUnit.Text = "tuổi";

        btnFilter.AutoSize = true;
        btnFilter.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
        btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnFilter.ForeColor = System.Drawing.Color.White;
        btnFilter.Name = "btnFilter";
        btnFilter.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnFilter.Text = "Tìm kiếm";
        btnFilter.UseVisualStyleBackColor = false;

        btnReset.AutoSize = true;
        btnReset.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
        btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnReset.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnReset.Name = "btnReset";
        btnReset.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnReset.Text = "Đặt lại bộ lọc";
        btnReset.UseVisualStyleBackColor = false;

        row3.AutoSize = true;
        row3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        row3.Controls.Add(btnViewDetail);
        row3.Controls.Add(btnCreate);
        row3.Controls.Add(btnEdit);
        row3.Controls.Add(btnDoiSanhNguoiLa);
        row3.Dock = System.Windows.Forms.DockStyle.Fill;
        row3.Margin = new System.Windows.Forms.Padding(0);
        row3.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
        row3.WrapContents = true;

        btnViewDetail.AutoSize = true;
        btnViewDetail.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnViewDetail.Cursor = System.Windows.Forms.Cursors.Hand;
        btnViewDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnViewDetail.ForeColor = System.Drawing.Color.White;
        btnViewDetail.Name = "btnViewDetail";
        btnViewDetail.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnViewDetail.Text = "Xem chi tiết";
        btnViewDetail.UseVisualStyleBackColor = false;

        btnCreate.AutoSize = true;
        btnCreate.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCreate.ForeColor = System.Drawing.Color.White;
        btnCreate.Name = "btnCreate";
        btnCreate.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnCreate.Text = "+ Lập hồ sơ";
        btnCreate.UseVisualStyleBackColor = false;

        btnEdit.AutoSize = true;
        btnEdit.BackColor = System.Drawing.Color.FromArgb(250, 204, 21);
        btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnEdit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnEdit.Text = "Sửa / Đặc điểm";
        btnEdit.UseVisualStyleBackColor = false;

        btnDoiSanhNguoiLa.AutoSize = true;
        btnDoiSanhNguoiLa.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        btnDoiSanhNguoiLa.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDoiSanhNguoiLa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDoiSanhNguoiLa.ForeColor = System.Drawing.Color.White;
        btnDoiSanhNguoiLa.Name = "btnDoiSanhNguoiLa";
        btnDoiSanhNguoiLa.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnDoiSanhNguoiLa.Text = "📷 Đối sánh ảnh người lạ";
        btnDoiSanhNguoiLa.UseVisualStyleBackColor = false;

        // grid
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = System.Drawing.Color.White;
        grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Dock = System.Windows.Forms.DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.Location = new System.Drawing.Point(0, 184);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new System.Drawing.Size(1384, 549);
        grid.TabIndex = 2;

        // footer
        footer.BackColor = System.Drawing.Color.White;
        footer.Controls.Add(btnPrevious);
        footer.Controls.Add(btnNext);
        footer.Controls.Add(lblPaging);
        footer.Dock = System.Windows.Forms.DockStyle.Bottom;
        footer.Location = new System.Drawing.Point(0, 733);
        footer.Name = "footer";
        footer.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        footer.Size = new System.Drawing.Size(1384, 48);
        footer.TabIndex = 3;

        btnPrevious.AutoSize = true;
        btnPrevious.Name = "btnPrevious";
        btnPrevious.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        btnPrevious.Text = "◀ Trang trước";
        btnPrevious.UseVisualStyleBackColor = true;

        btnNext.AutoSize = true;
        btnNext.Name = "btnNext";
        btnNext.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        btnNext.Text = "Trang sau ▶";
        btnNext.UseVisualStyleBackColor = true;

        lblPaging.AutoSize = true;
        lblPaging.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblPaging.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblPaging.Name = "lblPaging";
        lblPaging.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);

        // FrmQuanLyNguoiMatTich
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1384, 781);
        Controls.Add(grid);
        Controls.Add(pnlFilterContainer);
        Controls.Add(footer);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1060, 620);
        Name = "FrmQuanLyNguoiMatTich";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Quản lý Hồ sơ Người mất tích & Bộ lọc dữ liệu";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFilterContainer.ResumeLayout(false);
        pnlFilterContainer.PerformLayout();
        row1.ResumeLayout(false);
        row1.PerformLayout();
        row2.ResumeLayout(false);
        row2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(numAgeMin)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(numAgeMax)).EndInit();
        row3.ResumeLayout(false);
        row3.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(grid)).EndInit();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
