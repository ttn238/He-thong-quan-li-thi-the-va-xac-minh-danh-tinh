using System.Drawing.Drawing2D;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn hình chào / khởi động hệ thống theo mẫu giao diện chuẩn (Màn hình 1).
/// </summary>
public sealed class FrmWelcome : Form
{
    private static readonly Color NavyDark = ColorTranslator.FromHtml("#0a2342");
    private static readonly Color NavyMid  = ColorTranslator.FromHtml("#123663");
    private static readonly Color Gold     = ColorTranslator.FromHtml("#f2c94c");

    private readonly Panel pnlCanvas = new() { Dock = DockStyle.Fill, BackColor = Color.White };
    private readonly Panel pnlLogo = new() { Size = new Size(76, 76), BackColor = Color.Transparent };
    private readonly Label lblTitle = new()
    {
        Text = "HỆ THỐNG QUẢN LÝ THI THỂ\nVÀ XÁC MINH DANH TÍNH",
        Font = UITheme.FontHeading(20f),
        ForeColor = Color.White,
        BackColor = Color.Transparent,
        AutoSize = true
    };
    private readonly Label lblSub = new()
    {
        Text = "Hỗ trợ công tác điều tra – Bảo vệ công lý – Vì nhân dân phục vụ",
        Font = UITheme.FontRegular(10.5f),
        ForeColor = ColorTranslator.FromHtml("#dbeafe"),
        BackColor = Color.Transparent,
        AutoSize = true,
        Padding = new Padding(0, 2, 0, 4)
    };
    private readonly FlowLayoutPanel flowFeatures = new()
    {
        BackColor = Color.Transparent,
        FlowDirection = FlowDirection.LeftToRight,
        WrapContents = true
    };
    private readonly Label lblFooterLeft = new()
    {
        Text = "🛡️  Bộ Công an - Cục Cảnh sát hình sự",
        Font = UITheme.FontBold(9.5f),
        ForeColor = ColorTranslator.FromHtml("#cbd5e1"),
        BackColor = Color.Transparent,
        AutoSize = true
    };
    private readonly Label lblQuote = new()
    {
        Text = "“Ứng dụng công nghệ hiện đại\nđể hỗ trợ công tác xác minh danh tính,\nphục vụ công lý và gia đình nạn nhân.”",
        Font = new Font("Segoe UI", 11.5f, FontStyle.Italic),
        ForeColor = UITheme.DarkText,
        BackColor = Color.Transparent,
        TextAlign = ContentAlignment.MiddleCenter
    };
    private readonly Button btnLogin = new()
    {
        Text = "🔐  ĐĂNG NHẬP HỆ THỐNG",
        Size = new Size(270, 48),
        FlatStyle = FlatStyle.Flat,
        BackColor = UITheme.Navy,
        ForeColor = Color.White,
        Font = UITheme.FontBold(10.5f),
        Cursor = Cursors.Hand
    };
    private readonly Button btnThoat = new()
    {
        Text = "Thoát ứng dụng",
        Size = new Size(150, 32),
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.Transparent,
        ForeColor = UITheme.Muted,
        Font = UITheme.FontRegular(9f),
        Cursor = Cursors.Hand
    };

    public FrmWelcome()
    {
        Text = "Hệ thống Quản lý Thi thể & Xác minh Danh tính";
        ClientSize = new Size(1080, 650);
        MinimumSize = new Size(920, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        DoubleBuffered = true;

        BuildUI();
    }

    private void BuildUI()
    {
        pnlCanvas.Paint += PaintBackground;
        pnlLogo.Paint += DrawEmblem;

        flowFeatures.Controls.Add(CreateFeatureCard("🗂️", "Quản lý hồ sơ\nthi thể"));
        flowFeatures.Controls.Add(CreateFeatureCard("📢", "Tiếp nhận &\nquản lý tin báo"));
        flowFeatures.Controls.Add(CreateFeatureCard("🤖", "Phân tích &\nXác minh AI"));
        flowFeatures.Controls.Add(CreateFeatureCard("🧊", "Lưu trữ &\nKho hình ảnh"));

        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.MouseEnter += (_, _) => btnLogin.BackColor = UITheme.Blue;
        btnLogin.MouseLeave += (_, _) => btnLogin.BackColor = UITheme.Navy;
        btnLogin.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };

        btnThoat.FlatAppearance.BorderSize = 0;
        btnThoat.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        AcceptButton = btnLogin;

        pnlCanvas.Controls.AddRange(new Control[]
        {
            pnlLogo, lblTitle, lblSub, flowFeatures, lblFooterLeft,
            lblQuote, btnLogin, btnThoat
        });
        Controls.Add(pnlCanvas);

        pnlCanvas.Resize += (_, _) => LayoutElements();
        Load += (_, _) => LayoutElements();
        Shown += (_, _) => LayoutElements();
    }

    private void LayoutElements()
    {
        var w = pnlCanvas.ClientSize.Width;
        var h = pnlCanvas.ClientSize.Height;
        if (w <= 0 || h <= 0) return;

        // Cột trái (Navy)
        pnlLogo.Location = new Point(48, 36);
        lblTitle.Location = new Point(48, 128);
        lblSub.Location = new Point(48, lblTitle.Bottom + 10);

        flowFeatures.Location = new Point(48, lblSub.Bottom + 36);
        flowFeatures.Size = new Size(Math.Min(580, (int)(w * 0.54)), 170);

        lblFooterLeft.Location = new Point(48, h - 46);

        // Cột phải (Trắng): luôn căn giữa vùng trắng bên phải đường chéo
        var rightStart = (int)(w * 0.63);
        var rightWidth = w - rightStart;
        var centerX = rightStart + rightWidth / 2;

        lblQuote.Size = new Size(Math.Max(260, rightWidth - 36), 100);
        lblQuote.Location = new Point(centerX - lblQuote.Width / 2, Math.Max(120, h / 2 - 115));

        btnLogin.Location = new Point(centerX - btnLogin.Width / 2, lblQuote.Bottom + 24);
        btnThoat.Location = new Point(centerX - btnThoat.Width / 2, btnLogin.Bottom + 14);
        btnLogin.BringToFront();
        btnThoat.BringToFront();

        pnlCanvas.Invalidate();
    }

    private static Panel CreateFeatureCard(string icon, string text)
    {
        var card = new Panel
        {
            Size = new Size(132, 132),
            Margin = new Padding(0, 0, 12, 12),
            BackColor = Color.FromArgb(24, 58, 104)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(65, 110, 168));
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var lblIcon = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI Emoji", 20f),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(10, 18, 112, 42)
        };
        var lblText = new Label
        {
            Text = text,
            Font = UITheme.FontBold(8.5f),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(6, 66, 120, 50)
        };
        card.Controls.AddRange([lblIcon, lblText]);
        return card;
    }

    private void PaintBackground(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var w = pnlCanvas.ClientSize.Width;
        var h = pnlCanvas.ClientSize.Height;
        if (w <= 0 || h <= 0) return;

        var splitTop = (int)(w * 0.64);
        var splitBottom = (int)(w * 0.55);

        using var brush = new LinearGradientBrush(
            new Rectangle(0, 0, Math.Max(1, splitTop), h),
            NavyDark, NavyMid, LinearGradientMode.ForwardDiagonal);

        var poly = new[]
        {
            new Point(0, 0),
            new Point(splitTop, 0),
            new Point(splitBottom, h),
            new Point(0, h)
        };
        g.FillPolygon(brush, poly);

        using var accentPen = new Pen(Color.FromArgb(215, 227, 244), 4f);
        g.DrawLine(accentPen, splitTop, 0, splitBottom, h);
    }

    private static void DrawEmblem(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(76f / 64f, 76f / 64f);

        using var red = new SolidBrush(ColorTranslator.FromHtml("#c0392b"));
        using var gold = new SolidBrush(Gold);
        using var goldPen = new Pen(Gold, 2.2f);

        g.FillEllipse(red, 8, 8, 48, 48);
        g.DrawEllipse(goldPen, 8, 8, 48, 48);

        var star = Enumerable.Range(0, 10).Select(i =>
        {
            double a = -Math.PI / 2 + i * Math.PI / 5;
            double r = i % 2 == 0 ? 15 : 6;
            return new PointF((float)(32 + r * Math.Cos(a)), (float)(32 + r * Math.Sin(a)));
        }).ToArray();
        g.FillPolygon(gold, star);
    }
}
