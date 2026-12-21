#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmPhanViTriThiThe
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.Panel pnlInfo = null!;
    private System.Windows.Forms.Label lblBodyTitle = null!;
    private System.Windows.Forms.Label lblBodyStatus = null!;
    private System.Windows.Forms.Label lblCurrentSlot = null!;
    private System.Windows.Forms.Label lblHint = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlFilter = null!;
    private System.Windows.Forms.Label lblKhu = null!;
    private System.Windows.Forms.ComboBox cboKhu = null!;
    private System.Windows.Forms.Label lblTu = null!;
    private System.Windows.Forms.ComboBox cboTu = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Panel pnlGrid = null!;
    private System.Windows.Forms.DataGridView dgvSlots = null!;
    private System.Windows.Forms.Panel pnlFooter = null!;
    private System.Windows.Forms.Label lblSelectedSlot = null!;
    private System.Windows.Forms.Label lblMessage = null!;
    private System.Windows.Forms.FlowLayoutPanel pnlButtons = null!;
    private System.Windows.Forms.Button btnXacNhan = null!;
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
        lblHeaderTitle = new System.Windows.Forms.Label();
        lblHeaderSub = new System.Windows.Forms.Label();
        pnlInfo = new System.Windows.Forms.Panel();
        lblBodyTitle = new System.Windows.Forms.Label();
        lblBodyStatus = new System.Windows.Forms.Label();
        lblCurrentSlot = new System.Windows.Forms.Label();
        lblHint = new System.Windows.Forms.Label();
        pnlFilter = new System.Windows.Forms.FlowLayoutPanel();
        lblKhu = new System.Windows.Forms.Label();
        cboKhu = new System.Windows.Forms.ComboBox();
        lblTu = new System.Windows.Forms.Label();
        cboTu = new System.Windows.Forms.ComboBox();
        btnLamMoi = new System.Windows.Forms.Button();
        pnlGrid = new System.Windows.Forms.Panel();
        dgvSlots = new System.Windows.Forms.DataGridView();
        pnlFooter = new System.Windows.Forms.Panel();
        lblSelectedSlot = new System.Windows.Forms.Label();
        lblMessage = new System.Windows.Forms.Label();
        pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
        btnXacNhan = new System.Windows.Forms.Button();
        btnHuy = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        pnlInfo.SuspendLayout();
        pnlFilter.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(dgvSlots)).BeginInit();
        pnlFooter.SuspendLayout();
        pnlButtons.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(844, 64);
        pnlHeader.TabIndex = 0;

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
        lblHeaderTitle.Text = "PHÂN VỊ TRÍ NGĂN LƯU TRỮ CHO THI THỂ";
        lblHeaderTitle.UseMnemonic = false;

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(18, 36);
        lblHeaderSub.Text = "Chọn ngăn lưu trữ còn chỗ trống từ kho lạnh • Tự động chuyển trạng thái Mới tiếp nhận → Đang lưu giữ";
        lblHeaderSub.UseMnemonic = false;

        // pnlInfo
        pnlInfo.BackColor = System.Drawing.Color.White;
        pnlInfo.Controls.Add(lblBodyTitle);
        pnlInfo.Controls.Add(lblBodyStatus);
        pnlInfo.Controls.Add(lblCurrentSlot);
        pnlInfo.Controls.Add(lblHint);
        pnlInfo.Dock = System.Windows.Forms.DockStyle.Top;
        pnlInfo.Location = new System.Drawing.Point(0, 64);
        pnlInfo.Name = "pnlInfo";
        pnlInfo.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        pnlInfo.Size = new System.Drawing.Size(844, 96);
        pnlInfo.TabIndex = 1;

        lblBodyTitle.AutoSize = true;
        lblBodyTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        lblBodyTitle.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblBodyTitle.Location = new System.Drawing.Point(16, 12);
        lblBodyTitle.Name = "lblBodyTitle";

        lblBodyStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        lblBodyStatus.Location = new System.Drawing.Point(250, 10);
        lblBodyStatus.Name = "lblBodyStatus";
        lblBodyStatus.Size = new System.Drawing.Size(160, 26);
        lblBodyStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        lblCurrentSlot.AutoSize = true;
        lblCurrentSlot.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblCurrentSlot.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblCurrentSlot.Location = new System.Drawing.Point(16, 42);
        lblCurrentSlot.Name = "lblCurrentSlot";

        lblHint.AutoSize = true;
        lblHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblHint.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
        lblHint.Location = new System.Drawing.Point(16, 68);
        lblHint.Name = "lblHint";

        // pnlFilter
        pnlFilter.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        pnlFilter.Controls.Add(lblKhu);
        pnlFilter.Controls.Add(cboKhu);
        pnlFilter.Controls.Add(lblTu);
        pnlFilter.Controls.Add(cboTu);
        pnlFilter.Controls.Add(btnLamMoi);
        pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        pnlFilter.Location = new System.Drawing.Point(0, 160);
        pnlFilter.Name = "pnlFilter";
        pnlFilter.Padding = new System.Windows.Forms.Padding(14, 9, 14, 6);
        pnlFilter.Size = new System.Drawing.Size(844, 48);
        pnlFilter.TabIndex = 2;
        pnlFilter.WrapContents = false;

        lblKhu.AutoSize = true;
        lblKhu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblKhu.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblKhu.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
        lblKhu.Text = "Khu vực:";

        cboKhu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboKhu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboKhu.Name = "cboKhu";
        cboKhu.Size = new System.Drawing.Size(160, 24);

        lblTu.AutoSize = true;
        lblTu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTu.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblTu.Margin = new System.Windows.Forms.Padding(12, 6, 4, 0);
        lblTu.Text = "Tủ lưu trữ:";

        cboTu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboTu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cboTu.Name = "cboTu";
        cboTu.Size = new System.Drawing.Size(150, 24);

        btnLamMoi.AutoSize = true;
        btnLamMoi.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.MinimumSize = new System.Drawing.Size(105, 30);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        btnLamMoi.Text = "🔄 Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;

        // pnlGrid
        pnlGrid.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlGrid.Controls.Add(dgvSlots);
        pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGrid.Location = new System.Drawing.Point(0, 208);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
        pnlGrid.Size = new System.Drawing.Size(844, 283);
        pnlGrid.TabIndex = 3;

        dgvSlots.AllowUserToAddRows = false;
        dgvSlots.AllowUserToDeleteRows = false;
        dgvSlots.AutoGenerateColumns = false;
        dgvSlots.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvSlots.BackgroundColor = System.Drawing.Color.White;
        dgvSlots.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        dgvSlots.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSlots.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvSlots.EnableHeadersVisualStyles = false;
        dgvSlots.MultiSelect = false;
        dgvSlots.Name = "dgvSlots";
        dgvSlots.ReadOnly = true;
        dgvSlots.RowHeadersVisible = false;
        dgvSlots.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // pnlFooter
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(lblSelectedSlot);
        pnlFooter.Controls.Add(lblMessage);
        pnlFooter.Controls.Add(pnlButtons);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 491);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(16, 8, 16, 10);
        pnlFooter.Size = new System.Drawing.Size(844, 110);
        pnlFooter.TabIndex = 4;

        lblSelectedSlot.AutoSize = true;
        lblSelectedSlot.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSelectedSlot.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblSelectedSlot.Location = new System.Drawing.Point(16, 10);
        lblSelectedSlot.Name = "lblSelectedSlot";

        lblMessage.AutoSize = true;
        lblMessage.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblMessage.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblMessage.Location = new System.Drawing.Point(16, 34);
        lblMessage.Name = "lblMessage";

        pnlButtons.BackColor = System.Drawing.Color.White;
        pnlButtons.Controls.Add(btnXacNhan);
        pnlButtons.Controls.Add(btnHuy);
        pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        pnlButtons.Height = 52;
        pnlButtons.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);

        btnXacNhan.AutoSize = true;
        btnXacNhan.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXacNhan.FlatAppearance.BorderSize = 0;
        btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnXacNhan.ForeColor = System.Drawing.Color.White;
        btnXacNhan.MinimumSize = new System.Drawing.Size(195, 36);
        btnXacNhan.Name = "btnXacNhan";
        btnXacNhan.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
        btnXacNhan.Text = "✓ XÁC NHẬN PHÂN VỊ TRÍ";
        btnXacNhan.UseVisualStyleBackColor = false;

        btnHuy.AutoSize = true;
        btnHuy.BackColor = System.Drawing.Color.White;
        btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnHuy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnHuy.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        btnHuy.MinimumSize = new System.Drawing.Size(95, 36);
        btnHuy.Name = "btnHuy";
        btnHuy.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
        btnHuy.Text = "Hủy bỏ";
        btnHuy.UseVisualStyleBackColor = false;

        // FrmPhanViTriThiThe
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        CancelButton = btnHuy;
        ClientSize = new System.Drawing.Size(844, 581);
        Controls.Add(pnlGrid);
        Controls.Add(pnlFooter);
        Controls.Add(pnlFilter);
        Controls.Add(pnlInfo);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new System.Drawing.Size(740, 520);
        Name = "FrmPhanViTriThiThe";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Phân vị trí ngăn lưu trữ";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlInfo.ResumeLayout(false);
        pnlInfo.PerformLayout();
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(dgvSlots)).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        pnlButtons.ResumeLayout(false);
        pnlButtons.PerformLayout();
        ResumeLayout(false);
    }
}
