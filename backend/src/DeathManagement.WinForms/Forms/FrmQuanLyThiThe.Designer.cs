#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmQuanLyThiThe
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlHeader = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.FlowLayoutPanel filters = null!;
    private System.Windows.Forms.TextBox keyword = null!;
    private System.Windows.Forms.ComboBox status = null!;
    private System.Windows.Forms.ComboBox gender = null!;
    private System.Windows.Forms.Label lblFromDate = null!;
    private System.Windows.Forms.DateTimePicker from = null!;
    private System.Windows.Forms.Label lblToDate = null!;
    private System.Windows.Forms.DateTimePicker to = null!;
    private System.Windows.Forms.Button search = null!;
    private System.Windows.Forms.Button detailBtn = null!;
    private System.Windows.Forms.Button assignStorageBtn = null!;
    private System.Windows.Forms.Button create = null!;
    private System.Windows.Forms.DataGridView grid = null!;
    private System.Windows.Forms.FlowLayoutPanel footer = null!;
    private System.Windows.Forms.Button previous = null!;
    private System.Windows.Forms.Button next = null!;
    private System.Windows.Forms.Label message = null!;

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
        filters = new System.Windows.Forms.FlowLayoutPanel();
        keyword = new System.Windows.Forms.TextBox();
        status = new System.Windows.Forms.ComboBox();
        gender = new System.Windows.Forms.ComboBox();
        lblFromDate = new System.Windows.Forms.Label();
        from = new System.Windows.Forms.DateTimePicker();
        lblToDate = new System.Windows.Forms.Label();
        to = new System.Windows.Forms.DateTimePicker();
        search = new System.Windows.Forms.Button();
        detailBtn = new System.Windows.Forms.Button();
        assignStorageBtn = new System.Windows.Forms.Button();
        create = new System.Windows.Forms.Button();
        grid = new System.Windows.Forms.DataGridView();
        footer = new System.Windows.Forms.FlowLayoutPanel();
        previous = new System.Windows.Forms.Button();
        next = new System.Windows.Forms.Button();
        message = new System.Windows.Forms.Label();
        pnlHeader.SuspendLayout();
        filters.SuspendLayout();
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
        pnlHeader.Size = new System.Drawing.Size(1240, 64);
        pnlHeader.TabIndex = 0;

        // lblHeaderTitle
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new System.Drawing.Size(340, 21);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "QUẢN LÝ HỒ SƠ THI THỂ & TRẠNG THÁI";
        lblHeaderTitle.UseMnemonic = false;

        // lblHeaderSub
        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(18, 36);
        lblHeaderSub.Name = "lblHeaderSub";
        lblHeaderSub.Size = new System.Drawing.Size(420, 15);
        lblHeaderSub.TabIndex = 1;
        lblHeaderSub.Text = "Tra cứu, lọc theo trạng thái/giới tính/ngày, phân vị trí lưu trữ và cập nhật hồ sơ";
        lblHeaderSub.UseMnemonic = false;

        // filters
        filters.AutoSize = true;
        filters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        filters.WrapContents = true;
        filters.SetFlowBreak(to, true);
        filters.BackColor = System.Drawing.Color.White;
        filters.Controls.Add(keyword);
        filters.Controls.Add(status);
        filters.Controls.Add(gender);
        filters.Controls.Add(lblFromDate);
        filters.Controls.Add(from);
        filters.Controls.Add(lblToDate);
        filters.Controls.Add(to);
        filters.Controls.Add(search);
        filters.Controls.Add(detailBtn);
        filters.Controls.Add(assignStorageBtn);
        filters.Controls.Add(create);
        filters.Dock = System.Windows.Forms.DockStyle.Top;
        filters.Location = new System.Drawing.Point(0, 64);
        filters.Name = "filters";
        filters.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
        filters.Size = new System.Drawing.Size(1240, 48);
        filters.TabIndex = 1;

        // keyword
        keyword.MaxLength = 255;
        keyword.Name = "keyword";
        keyword.PlaceholderText = "Mã hồ sơ / địa điểm / đặc điểm";
        keyword.Size = new System.Drawing.Size(210, 24);
        keyword.TabIndex = 0;

        // status
        status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        status.Name = "status";
        status.Size = new System.Drawing.Size(175, 24);
        status.TabIndex = 1;

        // gender
        gender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        gender.Name = "gender";
        gender.Size = new System.Drawing.Size(135, 24);
        gender.TabIndex = 2;

        // lblFromDate
        lblFromDate.AutoSize = true;
        lblFromDate.Margin = new System.Windows.Forms.Padding(6, 6, 2, 0);
        lblFromDate.Name = "lblFromDate";
        lblFromDate.Size = new System.Drawing.Size(55, 17);
        lblFromDate.TabIndex = 3;
        lblFromDate.Text = "Từ ngày:";

        // from
        from.Checked = false;
        from.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        from.Name = "from";
        from.ShowCheckBox = true;
        from.Size = new System.Drawing.Size(115, 24);
        from.TabIndex = 4;

        // lblToDate
        lblToDate.AutoSize = true;
        lblToDate.Margin = new System.Windows.Forms.Padding(6, 6, 2, 0);
        lblToDate.Name = "lblToDate";
        lblToDate.Size = new System.Drawing.Size(60, 17);
        lblToDate.TabIndex = 5;
        lblToDate.Text = "Đến ngày:";

        // to
        to.Checked = false;
        to.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        to.Name = "to";
        to.ShowCheckBox = true;
        to.Size = new System.Drawing.Size(115, 24);
        to.TabIndex = 6;

        // search
        search.AutoSize = true;
        search.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        search.Cursor = System.Windows.Forms.Cursors.Hand;
        search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        search.ForeColor = System.Drawing.Color.White;
        search.Name = "search";
        search.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        search.TabIndex = 7;
        search.Text = "🔍 Tìm kiếm";
        search.UseVisualStyleBackColor = false;

        // detailBtn
        detailBtn.AutoSize = true;
        detailBtn.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
        detailBtn.Cursor = System.Windows.Forms.Cursors.Hand;
        detailBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        detailBtn.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        detailBtn.Name = "detailBtn";
        detailBtn.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        detailBtn.TabIndex = 8;
        detailBtn.Text = "👁 Chi tiết && Trạng thái";
        detailBtn.UseVisualStyleBackColor = false;

        // assignStorageBtn
        assignStorageBtn.AutoSize = true;
        assignStorageBtn.BackColor = System.Drawing.Color.FromArgb(250, 204, 21);
        assignStorageBtn.Cursor = System.Windows.Forms.Cursors.Hand;
        assignStorageBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        assignStorageBtn.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        assignStorageBtn.Name = "assignStorageBtn";
        assignStorageBtn.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        assignStorageBtn.TabIndex = 9;
        assignStorageBtn.Text = "📦 Phân vị trí";
        assignStorageBtn.UseVisualStyleBackColor = false;

        // create
        create.AutoSize = true;
        create.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        create.Cursor = System.Windows.Forms.Cursors.Hand;
        create.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        create.ForeColor = System.Drawing.Color.White;
        create.Name = "create";
        create.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
        create.TabIndex = 10;
        create.Text = "+ Lập hồ sơ mới";
        create.UseVisualStyleBackColor = false;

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
        grid.Location = new System.Drawing.Point(0, 112);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new System.Drawing.Size(1240, 560);
        grid.TabIndex = 2;

        // footer
        footer.BackColor = System.Drawing.Color.White;
        footer.Controls.Add(previous);
        footer.Controls.Add(next);
        footer.Controls.Add(message);
        footer.Dock = System.Windows.Forms.DockStyle.Bottom;
        footer.Location = new System.Drawing.Point(0, 672);
        footer.Name = "footer";
        footer.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
        footer.Size = new System.Drawing.Size(1240, 48);
        footer.TabIndex = 3;

        // previous
        previous.AutoSize = true;
        previous.Name = "previous";
        previous.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        previous.TabIndex = 0;
        previous.Text = "◀ Trang trước";
        previous.UseVisualStyleBackColor = true;

        // next
        next.AutoSize = true;
        next.Name = "next";
        next.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        next.TabIndex = 1;
        next.Text = "Trang sau ▶";
        next.UseVisualStyleBackColor = true;

        // message
        message.AutoSize = true;
        message.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        message.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        message.Name = "message";
        message.Padding = new System.Windows.Forms.Padding(8, 8, 8, 0);
        message.TabIndex = 2;

        // FrmQuanLyThiThe
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1240, 720);
        Controls.Add(grid);
        Controls.Add(footer);
        Controls.Add(filters);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(960, 540);
        Name = "FrmQuanLyThiThe";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Danh sách hồ sơ thi thể & Quản lý trạng thái";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        filters.ResumeLayout(false);
        filters.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(grid)).EndInit();
        footer.ResumeLayout(false);
        footer.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
