#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmKetQuaAI
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.Panel pnlNav = null!;
    private System.Windows.Forms.Label lblNavTitle = null!;
    private System.Windows.Forms.Label lblKetNoi = null!;
    private System.Windows.Forms.Panel pnlHead = null!;
    private System.Windows.Forms.Label lblCrumb = null!;
    private System.Windows.Forms.FlowLayoutPanel flowBtn = null!;
    private System.Windows.Forms.Button btnDong = null!;
    private System.Windows.Forms.Button btnIn = null!;
    private System.Windows.Forms.Button btnLamMoi = null!;
    private System.Windows.Forms.Button btnLichSuAi = null!;
    private System.Windows.Forms.Button btnApDungHoSo = null!;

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
        pnlNav = new System.Windows.Forms.Panel();
        lblNavTitle = new System.Windows.Forms.Label();
        lblKetNoi = new System.Windows.Forms.Label();
        pnlHead = new System.Windows.Forms.Panel();
        lblCrumb = new System.Windows.Forms.Label();
        flowBtn = new System.Windows.Forms.FlowLayoutPanel();
        btnDong = new System.Windows.Forms.Button();
        btnIn = new System.Windows.Forms.Button();
        btnLamMoi = new System.Windows.Forms.Button();
        btnLichSuAi = new System.Windows.Forms.Button();
        btnApDungHoSo = new System.Windows.Forms.Button();
        pnlNav.SuspendLayout();
        pnlHead.SuspendLayout();
        flowBtn.SuspendLayout();
        SuspendLayout();

        // pnlNav
        pnlNav.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        pnlNav.Controls.Add(lblKetNoi);
        pnlNav.Controls.Add(lblNavTitle);
        pnlNav.Dock = System.Windows.Forms.DockStyle.Top;
        pnlNav.Height = 44;

        lblNavTitle.AutoSize = true;
        lblNavTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        lblNavTitle.ForeColor = System.Drawing.Color.White;
        lblNavTitle.Location = new System.Drawing.Point(16, 12);
        lblNavTitle.Text = "QLHC & PHÁP Y QUỐC GIA   |   PHÂN TÍCH AI & ĐỐI CHIẾU";
        lblNavTitle.UseMnemonic = false;

        lblKetNoi.AutoSize = true;
        lblKetNoi.Cursor = System.Windows.Forms.Cursors.Hand;
        lblKetNoi.Dock = System.Windows.Forms.DockStyle.Right;
        lblKetNoi.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        lblKetNoi.ForeColor = System.Drawing.Color.Gold;
        lblKetNoi.Padding = new System.Windows.Forms.Padding(0, 15, 16, 0);
        lblKetNoi.Text = "● AI-SERVICE: ĐANG KIỂM TRA...";
        lblKetNoi.UseMnemonic = false;

        // pnlHead
        pnlHead.BackColor = System.Drawing.Color.White;
        pnlHead.Controls.Add(flowBtn);
        pnlHead.Controls.Add(lblCrumb);
        pnlHead.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHead.Height = 62;

        lblCrumb.AutoSize = true;
        lblCrumb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCrumb.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblCrumb.Location = new System.Drawing.Point(16, 21);
        lblCrumb.UseMnemonic = false;

        flowBtn.AutoSize = true;
        flowBtn.BackColor = System.Drawing.Color.Transparent;
        flowBtn.Controls.Add(btnDong);
        flowBtn.Controls.Add(btnIn);
        flowBtn.Controls.Add(btnLamMoi);
        flowBtn.Controls.Add(btnLichSuAi);
        flowBtn.Controls.Add(btnApDungHoSo);
        flowBtn.Dock = System.Windows.Forms.DockStyle.Right;
        flowBtn.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        flowBtn.Padding = new System.Windows.Forms.Padding(0, 14, 16, 0);
        flowBtn.WrapContents = false;

        btnDong.BackColor = System.Drawing.Color.White;
        btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDong.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnDong.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnDong.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        btnDong.Size = new System.Drawing.Size(85, 34);
        btnDong.Text = "Đóng";
        btnDong.UseVisualStyleBackColor = false;

        btnIn.BackColor = System.Drawing.Color.White;
        btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
        btnIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnIn.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnIn.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnIn.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        btnIn.Size = new System.Drawing.Size(110, 34);
        btnIn.Text = "In kết quả";
        btnIn.UseVisualStyleBackColor = false;
        btnIn.Visible = false;

        btnLamMoi.BackColor = System.Drawing.Color.White;
        btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLamMoi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        btnLamMoi.Size = new System.Drawing.Size(120, 34);
        btnLamMoi.Text = "Làm mới (F5)";
        btnLamMoi.UseVisualStyleBackColor = false;

        btnLichSuAi.BackColor = System.Drawing.Color.White;
        btnLichSuAi.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLichSuAi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnLichSuAi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLichSuAi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnLichSuAi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnLichSuAi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        btnLichSuAi.Size = new System.Drawing.Size(118, 34);
        btnLichSuAi.Text = "🕒 Lịch sử AI";
        btnLichSuAi.UseVisualStyleBackColor = false;

        btnApDungHoSo.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnApDungHoSo.Cursor = System.Windows.Forms.Cursors.Hand;
        btnApDungHoSo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnApDungHoSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnApDungHoSo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnApDungHoSo.ForeColor = System.Drawing.Color.White;
        btnApDungHoSo.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
        btnApDungHoSo.Size = new System.Drawing.Size(160, 34);
        btnApDungHoSo.Text = "↓ Bước 2: Áp dụng";
        btnApDungHoSo.UseVisualStyleBackColor = false;

        // FrmKetQuaAI
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1280, 820);
        Controls.Add(pnlHead);
        Controls.Add(pnlNav);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        KeyPreview = true;
        MinimumSize = new System.Drawing.Size(1020, 660);
        Name = "FrmKetQuaAI";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Phân tích AI & Đối chiếu - Hiển thị kết quả AI";
        pnlNav.ResumeLayout(false);
        pnlNav.PerformLayout();
        pnlHead.ResumeLayout(false);
        pnlHead.PerformLayout();
        flowBtn.ResumeLayout(false);
        ResumeLayout(false);
    }
}
