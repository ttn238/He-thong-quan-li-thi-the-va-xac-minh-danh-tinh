#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmThemSuaNguoiMatTich
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.Label lblSub = null!;
    private System.Windows.Forms.Panel pnlFooter = null!;
    private System.Windows.Forms.Button btnCancel = null!;
    private System.Windows.Forms.Button btnSave = null!;
    private System.Windows.Forms.TableLayoutPanel pnlBody = null!;
    private System.Windows.Forms.GroupBox grpBasic = null!;
    private System.Windows.Forms.TableLayoutPanel tblBasic = null!;
    private System.Windows.Forms.Label lblHoTen = null!;
    private System.Windows.Forms.TextBox txtHoTen = null!;
    private System.Windows.Forms.Label lblGioiTinh = null!;
    private System.Windows.Forms.ComboBox cboGioiTinh = null!;
    private System.Windows.Forms.Label lblNgaySinh = null!;
    private System.Windows.Forms.DateTimePicker dtpNgaySinh = null!;
    private System.Windows.Forms.Label lblThoiGianMatTich = null!;
    private System.Windows.Forms.DateTimePicker dtpThoiGianMatTich = null!;
    private System.Windows.Forms.Label lblNoiMatTich = null!;
    private System.Windows.Forms.TextBox txtNoiMatTich = null!;
    private DeathManagement.API.Forms.MissingPersonCharacteristicsControl _characteristicsControl = null!;
    private System.Windows.Forms.GroupBox grpRel = null!;
    private System.Windows.Forms.FlowLayoutPanel flpRelInput = null!;
    private System.Windows.Forms.TextBox txtRelTen = null!;
    private System.Windows.Forms.TextBox txtRelQuanHe = null!;
    private System.Windows.Forms.TextBox txtRelSdt = null!;
    private System.Windows.Forms.TextBox txtRelDiaChi = null!;
    private System.Windows.Forms.Button btnAddRel = null!;
    private System.Windows.Forms.Button btnRemoveRel = null!;
    private System.Windows.Forms.DataGridView dgvRelatives = null!;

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
        pnlFooter = new System.Windows.Forms.Panel();
        btnCancel = new System.Windows.Forms.Button();
        btnSave = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.TableLayoutPanel();
        grpBasic = new System.Windows.Forms.GroupBox();
        tblBasic = new System.Windows.Forms.TableLayoutPanel();
        lblHoTen = new System.Windows.Forms.Label();
        txtHoTen = new System.Windows.Forms.TextBox();
        lblGioiTinh = new System.Windows.Forms.Label();
        cboGioiTinh = new System.Windows.Forms.ComboBox();
        lblNgaySinh = new System.Windows.Forms.Label();
        dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
        lblThoiGianMatTich = new System.Windows.Forms.Label();
        dtpThoiGianMatTich = new System.Windows.Forms.DateTimePicker();
        lblNoiMatTich = new System.Windows.Forms.Label();
        txtNoiMatTich = new System.Windows.Forms.TextBox();
        _characteristicsControl = new DeathManagement.API.Forms.MissingPersonCharacteristicsControl();
        grpRel = new System.Windows.Forms.GroupBox();
        flpRelInput = new System.Windows.Forms.FlowLayoutPanel();
        txtRelTen = new System.Windows.Forms.TextBox();
        txtRelQuanHe = new System.Windows.Forms.TextBox();
        txtRelSdt = new System.Windows.Forms.TextBox();
        txtRelDiaChi = new System.Windows.Forms.TextBox();
        btnAddRel = new System.Windows.Forms.Button();
        btnRemoveRel = new System.Windows.Forms.Button();
        dgvRelatives = new System.Windows.Forms.DataGridView();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        grpBasic.SuspendLayout();
        tblBasic.SuspendLayout();
        grpRel.SuspendLayout();
        flpRelInput.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvRelatives)).BeginInit();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(920, 58);
        pnlHeader.TabIndex = 0;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(16, 8);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(260, 20);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "HỒ SƠ NGƯỜI MẤT TÍCH";

        // lblSub
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblSub.Location = new System.Drawing.Point(16, 32);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(360, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Nhập đầy đủ thông tin nhận dạng và thân nhân để hỗ trợ đối sánh tự động";

        // pnlFooter
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Controls.Add(new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Right, Width = 8 });
        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 628);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
        pnlFooter.Size = new System.Drawing.Size(920, 52);
        pnlFooter.TabIndex = 1;

        // btnCancel
        btnCancel.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCancel.Dock = System.Windows.Forms.DockStyle.Right;
        btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnCancel.Location = new System.Drawing.Point(674, 8);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new System.Drawing.Size(110, 36);
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Đóng";
        btnCancel.UseVisualStyleBackColor = false;

        // btnSave
        btnSave.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSave.Dock = System.Windows.Forms.DockStyle.Right;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnSave.ForeColor = System.Drawing.Color.White;
        btnSave.Location = new System.Drawing.Point(784, 8);
        btnSave.Name = "btnSave";
        btnSave.Size = new System.Drawing.Size(120, 36);
        btnSave.TabIndex = 1;
        btnSave.Text = "Lưu hồ sơ";
        btnSave.UseVisualStyleBackColor = false;

        // pnlBody
        pnlBody.AutoScroll = true;
        pnlBody.ColumnCount = 1;
        pnlBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        pnlBody.Controls.Add(grpBasic, 0, 0);
        pnlBody.Controls.Add(_characteristicsControl, 0, 1);
        pnlBody.Controls.Add(grpRel, 0, 2);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(0, 58);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new System.Windows.Forms.Padding(14);
        pnlBody.RowCount = 3;
        pnlBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 145F));
        pnlBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        pnlBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        pnlBody.Size = new System.Drawing.Size(920, 570);
        pnlBody.TabIndex = 2;

        // grpBasic
        grpBasic.BackColor = System.Drawing.Color.White;
        grpBasic.Controls.Add(tblBasic);
        grpBasic.Dock = System.Windows.Forms.DockStyle.Fill;
        grpBasic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        grpBasic.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        grpBasic.Location = new System.Drawing.Point(17, 17);
        grpBasic.Name = "grpBasic";
        grpBasic.Padding = new System.Windows.Forms.Padding(10);
        grpBasic.Size = new System.Drawing.Size(886, 139);
        grpBasic.TabIndex = 0;
        grpBasic.TabStop = false;
        grpBasic.Text = "Thông tin cơ bản";

        // tblBasic
        tblBasic.ColumnCount = 4;
        tblBasic.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
        tblBasic.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tblBasic.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 135F));
        tblBasic.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tblBasic.Controls.Add(lblHoTen, 0, 0);
        tblBasic.Controls.Add(txtHoTen, 1, 0);
        tblBasic.Controls.Add(lblGioiTinh, 2, 0);
        tblBasic.Controls.Add(cboGioiTinh, 3, 0);
        tblBasic.Controls.Add(lblNgaySinh, 0, 1);
        tblBasic.Controls.Add(dtpNgaySinh, 1, 1);
        tblBasic.Controls.Add(lblThoiGianMatTich, 2, 1);
        tblBasic.Controls.Add(dtpThoiGianMatTich, 3, 1);
        tblBasic.Controls.Add(lblNoiMatTich, 0, 2);
        tblBasic.Controls.Add(txtNoiMatTich, 1, 2);
        tblBasic.SetColumnSpan(txtNoiMatTich, 3);
        tblBasic.Dock = System.Windows.Forms.DockStyle.Fill;
        tblBasic.Font = new System.Drawing.Font("Segoe UI", 9F);
        tblBasic.Location = new System.Drawing.Point(10, 26);
        tblBasic.Name = "tblBasic";
        tblBasic.RowCount = 3;
        tblBasic.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        tblBasic.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        tblBasic.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        tblBasic.Size = new System.Drawing.Size(866, 103);
        tblBasic.TabIndex = 0;

        lblHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
        lblHoTen.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblHoTen.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblHoTen.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        lblHoTen.Text = "Họ tên (*):";
        lblHoTen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        txtHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
        txtHoTen.MaxLength = 150;
        txtHoTen.Name = "txtHoTen";

        lblGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
        lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblGioiTinh.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        lblGioiTinh.Text = "Giới tính:";
        lblGioiTinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        cboGioiTinh.Dock = System.Windows.Forms.DockStyle.Fill;
        cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboGioiTinh.Name = "cboGioiTinh";

        lblNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
        lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblNgaySinh.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        lblNgaySinh.Text = "Ngày sinh:";
        lblNgaySinh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        dtpNgaySinh.Checked = false;
        dtpNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
        dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpNgaySinh.Name = "dtpNgaySinh";
        dtpNgaySinh.ShowCheckBox = true;

        lblThoiGianMatTich.Dock = System.Windows.Forms.DockStyle.Fill;
        lblThoiGianMatTich.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblThoiGianMatTich.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblThoiGianMatTich.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        lblThoiGianMatTich.Text = "Thời gian mất tích:";
        lblThoiGianMatTich.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        dtpThoiGianMatTich.Checked = false;
        dtpThoiGianMatTich.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpThoiGianMatTich.Dock = System.Windows.Forms.DockStyle.Fill;
        dtpThoiGianMatTich.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        dtpThoiGianMatTich.Name = "dtpThoiGianMatTich";
        dtpThoiGianMatTich.ShowCheckBox = true;

        lblNoiMatTich.Dock = System.Windows.Forms.DockStyle.Fill;
        lblNoiMatTich.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblNoiMatTich.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblNoiMatTich.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        lblNoiMatTich.Text = "Nơi mất tích:";
        lblNoiMatTich.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        txtNoiMatTich.Dock = System.Windows.Forms.DockStyle.Fill;
        txtNoiMatTich.MaxLength = 255;
        txtNoiMatTich.Name = "txtNoiMatTich";

        // _characteristicsControl
        _characteristicsControl.Dock = System.Windows.Forms.DockStyle.Fill;
        _characteristicsControl.Location = new System.Drawing.Point(17, 162);
        _characteristicsControl.Name = "_characteristicsControl";
        _characteristicsControl.Size = new System.Drawing.Size(886, 204);
        _characteristicsControl.TabIndex = 1;

        // grpRel
        grpRel.BackColor = System.Drawing.Color.White;
        grpRel.Controls.Add(dgvRelatives);
        grpRel.Controls.Add(flpRelInput);
        grpRel.Dock = System.Windows.Forms.DockStyle.Fill;
        grpRel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        grpRel.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        grpRel.Location = new System.Drawing.Point(17, 472);
        grpRel.MinimumSize = new System.Drawing.Size(0, 180);
        grpRel.Name = "grpRel";
        grpRel.Padding = new System.Windows.Forms.Padding(10);
        grpRel.Size = new System.Drawing.Size(886, 181);
        grpRel.TabIndex = 2;
        grpRel.TabStop = false;
        grpRel.Text = "Thông tin thân nhân liên hệ (tùy chọn)";

        // flpRelInput
        flpRelInput.AutoScroll = true;
        flpRelInput.Controls.Add(txtRelTen);
        flpRelInput.Controls.Add(txtRelQuanHe);
        flpRelInput.Controls.Add(txtRelSdt);
        flpRelInput.Controls.Add(txtRelDiaChi);
        flpRelInput.Controls.Add(btnAddRel);
        flpRelInput.Controls.Add(btnRemoveRel);
        flpRelInput.Dock = System.Windows.Forms.DockStyle.Top;
        flpRelInput.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        flpRelInput.Location = new System.Drawing.Point(10, 26);
        flpRelInput.Name = "flpRelInput";
        flpRelInput.Size = new System.Drawing.Size(866, 36);
        flpRelInput.TabIndex = 0;
        flpRelInput.WrapContents = false;

        txtRelTen.Name = "txtRelTen";
        txtRelTen.PlaceholderText = "Họ tên thân nhân (*)";
        txtRelTen.Size = new System.Drawing.Size(170, 23);

        txtRelQuanHe.Name = "txtRelQuanHe";
        txtRelQuanHe.PlaceholderText = "Quan hệ (Cha/Mẹ...)";
        txtRelQuanHe.Size = new System.Drawing.Size(120, 23);

        txtRelSdt.Name = "txtRelSdt";
        txtRelSdt.PlaceholderText = "Số điện thoại";
        txtRelSdt.Size = new System.Drawing.Size(120, 23);

        txtRelDiaChi.Name = "txtRelDiaChi";
        txtRelDiaChi.PlaceholderText = "Địa chỉ";
        txtRelDiaChi.Size = new System.Drawing.Size(210, 23);

        btnAddRel.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnAddRel.Cursor = System.Windows.Forms.Cursors.Hand;
        btnAddRel.FlatAppearance.BorderSize = 0;
        btnAddRel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAddRel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnAddRel.ForeColor = System.Drawing.Color.White;
        btnAddRel.Name = "btnAddRel";
        btnAddRel.Size = new System.Drawing.Size(110, 28);
        btnAddRel.Text = "+ Thêm TN";
        btnAddRel.UseVisualStyleBackColor = false;

        btnRemoveRel.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnRemoveRel.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRemoveRel.FlatAppearance.BorderSize = 0;
        btnRemoveRel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRemoveRel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnRemoveRel.ForeColor = System.Drawing.Color.White;
        btnRemoveRel.Name = "btnRemoveRel";
        btnRemoveRel.Size = new System.Drawing.Size(85, 28);
        btnRemoveRel.Text = "Xóa dòng";
        btnRemoveRel.UseVisualStyleBackColor = false;

        // dgvRelatives
        dgvRelatives.AllowUserToAddRows = false;
        dgvRelatives.AllowUserToDeleteRows = false;
        dgvRelatives.AutoGenerateColumns = false;
        dgvRelatives.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvRelatives.BackgroundColor = System.Drawing.Color.White;
        dgvRelatives.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        dgvRelatives.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvRelatives.Location = new System.Drawing.Point(10, 62);
        dgvRelatives.MultiSelect = false;
        dgvRelatives.Name = "dgvRelatives";
        dgvRelatives.ReadOnly = true;
        dgvRelatives.RowHeadersVisible = false;
        dgvRelatives.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvRelatives.Size = new System.Drawing.Size(866, 109);
        dgvRelatives.TabIndex = 1;

        // FrmThemSuaNguoiMatTich
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(920, 780);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        MinimumSize = new System.Drawing.Size(820, 600);
        Name = "FrmThemSuaNguoiMatTich";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Thêm hồ sơ người mất tích";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        grpBasic.ResumeLayout(false);
        tblBasic.ResumeLayout(false);
        tblBasic.PerformLayout();
        grpRel.ResumeLayout(false);
        flpRelInput.ResumeLayout(false);
        flpRelInput.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvRelatives)).EndInit();
        ResumeLayout(false);
    }
}
