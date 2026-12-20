using DeathManagement.API.DTOs.Storage;

namespace DeathManagement.API.Forms;

/// <summary>
/// Thanh thẻ KPI hiển thị tổng quan công suất kho lưu trữ (Khu, Tủ, Ngăn, Đang dùng, Còn trống, Tỷ lệ lấp đầy).
/// Dùng chung cho FrmDashboard và FrmQuanLyViTriLuuTru.
/// </summary>
public sealed class MortuaryKpiStrip : Panel
{
    private readonly Label _lblZonesCabinets = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Navy, Text = "..." };
    private readonly Label _lblZonesCabinetsSub = new() { AutoSize = true, Font = UITheme.FontRegular(8f), ForeColor = UITheme.Muted, Text = "Khu vực / Tủ lưu trữ" };

    private readonly Label _lblTotalSlots = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Blue, Text = "..." };
    private readonly Label _lblTotalSlotsSub = new() { AutoSize = true, Font = UITheme.FontRegular(8f), ForeColor = UITheme.Muted, Text = "Tổng sức chứa: ..." };

    private readonly Label _lblUsedSlots = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = ColorTranslator.FromHtml("#d97706"), Text = "..." };
    private readonly Label _lblUsedSlotsSub = new() { AutoSize = true, Font = UITheme.FontRegular(8f), ForeColor = UITheme.Muted, Text = "Đang lưu giữ: ... thi thể" };

    private readonly Label _lblFreeSlots = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Green, Text = "..." };
    private readonly Label _lblFreeSlotsSub = new() { AutoSize = true, Font = UITheme.FontRegular(8f), ForeColor = UITheme.Muted, Text = "Chỗ khả dụng: ..." };

    private readonly Label _lblOccupancy = new() { AutoSize = true, Font = UITheme.FontHeading(14), ForeColor = UITheme.Green, Text = "..." };
    private readonly Label _lblOccupancySub = new() { AutoSize = true, Font = UITheme.FontRegular(8f), ForeColor = UITheme.Muted, Text = "Công suất kho" };
    private readonly Panel _pnlBarTrack = new() { Height = 6, BackColor = ColorTranslator.FromHtml("#e2e8f0") };
    private Panel? _occupancyCard;
    private double _occupancyRate;
    private Color _occupancyAccent = UITheme.Green;

    public MortuaryKpiStrip()
    {
        Height = 92;
        BackColor = Color.Transparent;

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        for (int i = 0; i < 5; i++)
        {
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        }
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        grid.Controls.Add(CreateCard("KHU VỰC & TỦ LƯU TRỮ", _lblZonesCabinets, _lblZonesCabinetsSub, UITheme.Navy, new Padding(0, 0, 8, 0)), 0, 0);
        grid.Controls.Add(CreateCard("TỔNG SỐ NGĂN", _lblTotalSlots, _lblTotalSlotsSub, UITheme.Blue, new Padding(4, 0, 8, 0)), 1, 0);
        grid.Controls.Add(CreateCard("NGĂN ĐANG DÙNG", _lblUsedSlots, _lblUsedSlotsSub, ColorTranslator.FromHtml("#d97706"), new Padding(4, 0, 8, 0)), 2, 0);
        grid.Controls.Add(CreateCard("NGĂN CÒN TRỐNG", _lblFreeSlots, _lblFreeSlotsSub, UITheme.Green, new Padding(4, 0, 8, 0)), 3, 0);
        grid.Controls.Add(CreateOccupancyCard(), 4, 0);

        Controls.Add(grid);
    }

    public void Bind(MortuarySummaryDto summary)
    {
        _lblZonesCabinets.Text = $"{summary.TongSoKhuVuc} khu / {summary.TongSoTu} tủ";
        _lblZonesCabinetsSub.Text = "Phân cấp khu vực & tủ lạnh";

        _lblTotalSlots.Text = summary.TongSoNgan.ToString();
        _lblTotalSlotsSub.Text = $"Tổng sức chứa: {summary.TongSucChua} chỗ";

        _lblUsedSlots.Text = summary.SoNganDangDung.ToString();
        _lblUsedSlotsSub.Text = $"Đang lưu giữ: {summary.SoLuongThiTheDangLuuGiu} thi thể";

        _lblFreeSlots.Text = summary.SoNganConTrong.ToString();
        _lblFreeSlotsSub.Text = $"Còn {summary.SoChoConTrong} chỗ trống";

        _occupancyRate = Math.Clamp(summary.TiLeLapDay, 0, 100);
        _occupancyAccent = ColorTranslator.FromHtml(summary.MauCanhBao);

        _lblOccupancy.Text = $"{summary.TiLeLapDay:0.#}%";
        _lblOccupancy.ForeColor = _occupancyAccent;
        _lblOccupancySub.Text = summary.DaDay
            ? "⛔ Đã đầy 100% công suất"
            : summary.TiLeLapDay >= 80
                ? "⚠️ Sắp đạt ngưỡng đầy"
                : "✅ Công suất ổn định";
        _lblOccupancySub.ForeColor = summary.DaDay || summary.TiLeLapDay >= 80 ? _occupancyAccent : UITheme.Muted;

        _occupancyCard?.Invalidate();
        _pnlBarTrack.Invalidate();
    }

    public void SetError(string message = "Không thể tải")
    {
        _lblZonesCabinets.Text = "!";
        _lblTotalSlots.Text = "!";
        _lblUsedSlots.Text = "!";
        _lblFreeSlots.Text = "!";
        _lblOccupancy.Text = "!";
        _lblOccupancySub.Text = message;
    }

    private static Panel CreateCard(string title, Label lblValue, Label lblSub, Color accentColor, Padding margin)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UITheme.PaperCard,
            Margin = margin
        };

        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            using var brush = new SolidBrush(accentColor);
            e.Graphics.FillRectangle(brush, 0, 0, 4, card.Height);
        };
        card.Resize += (_, _) => card.Invalidate();

        var lblTitle = new Label
        {
            Text = title,
            UseMnemonic = false,
            Font = UITheme.FontBold(7.5f),
            ForeColor = UITheme.Muted,
            Location = new Point(12, 10),
            AutoSize = true
        };

        lblValue.UseMnemonic = false;
        lblSub.UseMnemonic = false;
        lblValue.Location = new Point(11, 30);
        lblSub.Location = new Point(12, 64);

        card.Controls.AddRange(new Control[] { lblTitle, lblValue, lblSub });
        return card;
    }

    private Panel CreateOccupancyCard()
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UITheme.PaperCard,
            Margin = new Padding(4, 0, 0, 0)
        };

        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Line);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            using var brush = new SolidBrush(_occupancyAccent);
            e.Graphics.FillRectangle(brush, 0, 0, 4, card.Height);
        };
        card.Resize += (_, _) => card.Invalidate();

        var lblTitle = new Label
        {
            Text = "TỶ LỆ LẤP ĐẦY",
            Font = UITheme.FontBold(7.5f),
            ForeColor = UITheme.Muted,
            Location = new Point(12, 10),
            AutoSize = true
        };

        _lblOccupancy.Location = new Point(11, 27);
        _pnlBarTrack.Location = new Point(13, 56);
        _pnlBarTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _pnlBarTrack.Width = Math.Max(60, card.Width - 26);

        _pnlBarTrack.Paint += (_, e) =>
        {
            var fillWidth = (int)Math.Round(_pnlBarTrack.Width * (_occupancyRate / 100.0));
            if (fillWidth > 0)
            {
                using var fillBrush = new SolidBrush(_occupancyAccent);
                e.Graphics.FillRectangle(fillBrush, 0, 0, fillWidth, _pnlBarTrack.Height);
            }
        };

        card.Resize += (_, _) => _pnlBarTrack.Width = Math.Max(60, card.Width - 26);

        _lblOccupancySub.Location = new Point(12, 66);

        card.Controls.AddRange(new Control[] { lblTitle, _lblOccupancy, _pnlBarTrack, _lblOccupancySub });
        _occupancyCard = card;
        return card;
    }
}
