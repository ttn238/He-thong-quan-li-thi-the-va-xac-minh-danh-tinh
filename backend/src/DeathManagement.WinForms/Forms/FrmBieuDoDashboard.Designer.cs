#nullable enable
namespace DeathManagement.API.Forms;

public partial class FrmBieuDoDashboard
{
    private System.ComponentModel.IContainer? components = null;

    private System.Windows.Forms.FlowLayoutPanel pnlTop = null!;
    private System.Windows.Forms.Label lblNam = null!;
    private System.Windows.Forms.NumericUpDown nudNam = null!;
    private System.Windows.Forms.Button btnTaiLai = null!;
    private System.Windows.Forms.ComboBox cboDataset = null!;
    private System.Windows.Forms.Button btnXuatBaoCao = null!;
    private System.Windows.Forms.Label lblKpi = null!;
    private System.Windows.Forms.TableLayoutPanel layout = null!;
    private System.Windows.Forms.Panel cardMonthly = null!;
    private System.Windows.Forms.Label lblCardMonthly = null!;
    private MonthlyTrendChartControl _monthlyChart = null!;
    private System.Windows.Forms.Panel cardPie = null!;
    private System.Windows.Forms.Label lblCardPie = null!;
    private StatusPieChartControl _pieChart = null!;
    private System.Windows.Forms.Panel cardZone = null!;
    private System.Windows.Forms.Label lblCardZone = null!;
    private ZoneBarChartControl _zoneChart = null!;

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
        lblNam = new System.Windows.Forms.Label();
        nudNam = new System.Windows.Forms.NumericUpDown();
        btnTaiLai = new System.Windows.Forms.Button();
        cboDataset = new System.Windows.Forms.ComboBox();
        btnXuatBaoCao = new System.Windows.Forms.Button();
        lblKpi = new System.Windows.Forms.Label();
        layout = new System.Windows.Forms.TableLayoutPanel();
        cardMonthly = new System.Windows.Forms.Panel();
        lblCardMonthly = new System.Windows.Forms.Label();
        _monthlyChart = new MonthlyTrendChartControl();
        cardPie = new System.Windows.Forms.Panel();
        lblCardPie = new System.Windows.Forms.Label();
        _pieChart = new StatusPieChartControl();
        cardZone = new System.Windows.Forms.Panel();
        lblCardZone = new System.Windows.Forms.Label();
        _zoneChart = new ZoneBarChartControl();
        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(nudNam)).BeginInit();
        layout.SuspendLayout();
        cardMonthly.SuspendLayout();
        cardPie.SuspendLayout();
        cardZone.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.AutoSize = true;
        pnlTop.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlTop.BackColor = System.Drawing.Color.White;
        pnlTop.Controls.Add(lblNam);
        pnlTop.Controls.Add(nudNam);
        pnlTop.Controls.Add(btnTaiLai);
        pnlTop.Controls.Add(cboDataset);
        pnlTop.Controls.Add(btnXuatBaoCao);
        pnlTop.Controls.Add(lblKpi);
        pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTop.Location = new System.Drawing.Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
        pnlTop.Size = new System.Drawing.Size(1204, 46);
        pnlTop.TabIndex = 0;
        pnlTop.WrapContents = true;

        lblNam.AutoSize = true;
        lblNam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblNam.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
        lblNam.Text = "Năm thống kê:";

        nudNam.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        nudNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        nudNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
        nudNam.Name = "nudNam";
        nudNam.Size = new System.Drawing.Size(78, 24);
        nudNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });

        btnTaiLai.AutoSize = true;
        btnTaiLai.BackColor = System.Drawing.Color.FromArgb(15, 39, 68);
        btnTaiLai.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTaiLai.FlatAppearance.BorderSize = 0;
        btnTaiLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnTaiLai.ForeColor = System.Drawing.Color.White;
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.UseVisualStyleBackColor = false;

        cboDataset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboDataset.Font = new System.Drawing.Font("Segoe UI", 8.8F);
        cboDataset.Margin = new System.Windows.Forms.Padding(10, 2, 4, 0);
        cboDataset.Name = "cboDataset";
        cboDataset.Size = new System.Drawing.Size(175, 23);

        btnXuatBaoCao.AutoSize = true;
        btnXuatBaoCao.BackColor = System.Drawing.Color.FromArgb(16, 124, 65);
        btnXuatBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXuatBaoCao.FlatAppearance.BorderSize = 0;
        btnXuatBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXuatBaoCao.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        btnXuatBaoCao.ForeColor = System.Drawing.Color.White;
        btnXuatBaoCao.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
        btnXuatBaoCao.Name = "btnXuatBaoCao";
        btnXuatBaoCao.Padding = new System.Windows.Forms.Padding(12, 2, 12, 2);
        btnXuatBaoCao.Text = "Xuất báo cáo";
        btnXuatBaoCao.UseVisualStyleBackColor = false;

        lblKpi.AutoSize = true;
        lblKpi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblKpi.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblKpi.Margin = new System.Windows.Forms.Padding(16, 6, 0, 0);
        lblKpi.Name = "lblKpi";

        // layout
        layout.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        layout.Controls.Add(cardMonthly, 0, 0);
        layout.Controls.Add(cardPie, 0, 1);
        layout.Controls.Add(cardZone, 1, 1);
        layout.SetColumnSpan(cardMonthly, 2);
        layout.Dock = System.Windows.Forms.DockStyle.Fill;
        layout.Location = new System.Drawing.Point(0, 46);
        layout.Name = "layout";
        layout.Padding = new System.Windows.Forms.Padding(10);
        layout.RowCount = 2;
        layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
        layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
        layout.Size = new System.Drawing.Size(1204, 675);
        layout.TabIndex = 1;

        // cardMonthly
        cardMonthly.BackColor = System.Drawing.Color.White;
        cardMonthly.Controls.Add(_monthlyChart);
        cardMonthly.Controls.Add(lblCardMonthly);
        cardMonthly.Dock = System.Windows.Forms.DockStyle.Fill;
        cardMonthly.Margin = new System.Windows.Forms.Padding(6);
        cardMonthly.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);

        lblCardMonthly.Dock = System.Windows.Forms.DockStyle.Top;
        lblCardMonthly.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCardMonthly.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblCardMonthly.Height = 28;
        lblCardMonthly.Text = "Biểu đồ 1: Tin báo, Thi thể tiếp nhận & Xác minh thành công theo từng tháng";
        lblCardMonthly.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblCardMonthly.UseMnemonic = false;

        _monthlyChart.Dock = System.Windows.Forms.DockStyle.Fill;
        _monthlyChart.Name = "_monthlyChart";

        // cardPie
        cardPie.BackColor = System.Drawing.Color.White;
        cardPie.Controls.Add(_pieChart);
        cardPie.Controls.Add(lblCardPie);
        cardPie.Dock = System.Windows.Forms.DockStyle.Fill;
        cardPie.Margin = new System.Windows.Forms.Padding(6);
        cardPie.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);

        lblCardPie.Dock = System.Windows.Forms.DockStyle.Top;
        lblCardPie.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCardPie.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblCardPie.Height = 28;
        lblCardPie.Text = "Biểu đồ 2: Tỷ lệ phân bổ trạng thái hồ sơ thi thể";
        lblCardPie.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblCardPie.UseMnemonic = false;

        _pieChart.Dock = System.Windows.Forms.DockStyle.Fill;
        _pieChart.Name = "_pieChart";

        // cardZone
        cardZone.BackColor = System.Drawing.Color.White;
        cardZone.Controls.Add(_zoneChart);
        cardZone.Controls.Add(lblCardZone);
        cardZone.Dock = System.Windows.Forms.DockStyle.Fill;
        cardZone.Margin = new System.Windows.Forms.Padding(6);
        cardZone.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);

        lblCardZone.Dock = System.Windows.Forms.DockStyle.Top;
        lblCardZone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCardZone.ForeColor = System.Drawing.Color.FromArgb(15, 39, 68);
        lblCardZone.Height = 28;
        lblCardZone.Text = "Biểu đồ 3: Tỷ lệ lấp đầy công suất kho lưu trữ theo từng Khu vực";
        lblCardZone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblCardZone.UseMnemonic = false;

        _zoneChart.Dock = System.Windows.Forms.DockStyle.Fill;
        _zoneChart.Name = "_zoneChart";

        // FrmBieuDoDashboard
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(1204, 721);
        Controls.Add(layout);
        Controls.Add(pnlTop);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        MinimumSize = new System.Drawing.Size(960, 620);
        Name = "FrmBieuDoDashboard";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Dashboard Biểu đồ Thống kê Lãnh đạo";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(nudNam)).EndInit();
        layout.ResumeLayout(false);
        cardMonthly.ResumeLayout(false);
        cardPie.ResumeLayout(false);
        cardZone.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}
