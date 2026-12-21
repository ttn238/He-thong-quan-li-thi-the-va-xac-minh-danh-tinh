#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmDoiSanhXacMinh
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel header = null!;
    private System.Windows.Forms.Label lblHeaderTitle = null!;
    private System.Windows.Forms.Label lblHeaderSub = null!;
    private System.Windows.Forms.FlowLayoutPanel stepBar = null!;
    private System.Windows.Forms.Label lblStatus = null!;
    private System.Windows.Forms.TabControl tabs = null!;
    private System.Windows.Forms.TabPage p1 = null!;
    private System.Windows.Forms.TabPage p2 = null!;
    private System.Windows.Forms.TabPage p3 = null!;
    private System.Windows.Forms.TabPage p4 = null!;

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
        header = new System.Windows.Forms.Panel();
        lblHeaderTitle = new System.Windows.Forms.Label();
        lblHeaderSub = new System.Windows.Forms.Label();
        stepBar = new System.Windows.Forms.FlowLayoutPanel();
        lblStatus = new System.Windows.Forms.Label();
        tabs = new System.Windows.Forms.TabControl();
        p1 = new System.Windows.Forms.TabPage();
        p2 = new System.Windows.Forms.TabPage();
        p3 = new System.Windows.Forms.TabPage();
        p4 = new System.Windows.Forms.TabPage();
        header.SuspendLayout();
        stepBar.SuspendLayout();
        tabs.SuspendLayout();
        SuspendLayout();

        // header
        header.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        header.Controls.Add(lblHeaderTitle);
        header.Controls.Add(lblHeaderSub);
        header.Dock = System.Windows.Forms.DockStyle.Top;
        header.Location = new System.Drawing.Point(0, 0);
        header.Padding = new System.Windows.Forms.Padding(18, 10, 18, 8);
        header.Size = new System.Drawing.Size(1340, 72);
        header.TabIndex = 0;

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
        lblHeaderTitle.Text = "ĐỐI SÁNH · Kết quả chỉ là gợi ý, cần cán bộ xác minh danh tính";

        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(250, 204, 21);
        lblHeaderSub.Location = new System.Drawing.Point(20, 40);
        lblHeaderSub.Text = "Đang tải danh sách hồ sơ…";

        // stepBar
        stepBar.BackColor = System.Drawing.Color.White;
        stepBar.Controls.Add(lblStatus);
        stepBar.Dock = System.Windows.Forms.DockStyle.Top;
        stepBar.Height = 44;
        stepBar.Location = new System.Drawing.Point(0, 72);
        stepBar.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
        stepBar.TabIndex = 1;
        stepBar.WrapContents = false;

        lblStatus.AutoSize = true;
        lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);

        // tabs
        tabs.Appearance = System.Windows.Forms.TabAppearance.FlatButtons;
        tabs.Controls.Add(p1);
        tabs.Controls.Add(p2);
        tabs.Controls.Add(p3);
        tabs.Controls.Add(p4);
        tabs.Dock = System.Windows.Forms.DockStyle.Fill;
        tabs.ItemSize = new System.Drawing.Size(0, 1);
        tabs.Location = new System.Drawing.Point(0, 116);
        tabs.Size = new System.Drawing.Size(1340, 744);
        tabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
        tabs.TabIndex = 2;

        p1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        p1.Padding = new System.Windows.Forms.Padding(14);
        p1.Text = "1";

        p2.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        p2.Padding = new System.Windows.Forms.Padding(14);
        p2.Text = "2";

        p3.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        p3.Padding = new System.Windows.Forms.Padding(14);
        p3.Text = "3";

        p4.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        p4.Padding = new System.Windows.Forms.Padding(14);
        p4.Text = "4";

        // FrmDoiSanhXacMinh
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1340, 860);
        Controls.Add(tabs);
        Controls.Add(stepBar);
        Controls.Add(header);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(1060, 720);
        Name = "FrmDoiSanhXacMinh";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Tìm danh tính & Đối sánh hồ sơ";
        header.ResumeLayout(false);
        header.PerformLayout();
        stepBar.ResumeLayout(false);
        stepBar.PerformLayout();
        tabs.ResumeLayout(false);
        ResumeLayout(false);
    }
}
