#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmXemChiTietAnh
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Panel pnlToolbar = null!;
    private Panel pnlInfo = null!;
    private Panel pnlViewport = null!;
    private PictureBox picPreview = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        pnlToolbar = new Panel();
        pnlInfo = new Panel();
        pnlViewport = new Panel();
        picPreview = new PictureBox();

        pnlViewport.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
        SuspendLayout();

        pnlHeader.BackColor = Color.FromArgb(13, 39, 77);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 56;

        pnlToolbar.BackColor = Color.White;
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Height = 42;

        pnlInfo.BackColor = Color.White;
        pnlInfo.Dock = DockStyle.Right;
        pnlInfo.Padding = new Padding(16);
        pnlInfo.Width = 320;

        pnlViewport.BackColor = Color.FromArgb(17, 17, 17);
        pnlViewport.Dock = DockStyle.Fill;
        pnlViewport.Controls.Add(picPreview);

        picPreview.BackColor = Color.FromArgb(26, 26, 26);
        picPreview.Dock = DockStyle.Fill;
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;

        BackColor = Color.FromArgb(243, 246, 250);
        ClientSize = new Size(1100, 700);
        Font = new Font("Segoe UI", 9.5F);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Chi tiết hình ảnh";
        Controls.Add(pnlViewport);
        Controls.Add(pnlInfo);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);

        pnlViewport.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
        ResumeLayout(false);
    }
}
