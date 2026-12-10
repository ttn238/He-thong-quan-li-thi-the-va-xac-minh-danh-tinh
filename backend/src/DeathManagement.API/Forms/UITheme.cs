namespace DeathManagement.API.Forms;

/// <summary>
/// Bảng màu & Typography phong cách Bureau Daylight (lấy cảm hứng Control / The Magnus Archives / Deus Ex):
/// Nền giấy hồ sơ ngà (#F4EFE6), mực đen sắc cạnh (#14171C) cùng 3 tông nhấn Đỏ Control, Lục Magnus, Vàng Deus.
/// </summary>
public static class UITheme
{
    // 3 tông màu nhấn Bureau + nền Daylight
    public static readonly Color ControlRed = ColorTranslator.FromHtml("#C92A2A");
    public static readonly Color MagnusGreen = ColorTranslator.FromHtml("#1E8E5A");
    public static readonly Color DeusGold = ColorTranslator.FromHtml("#D4AF37");

    public static readonly Color Navy = ColorTranslator.FromHtml("#14171C");       // Mực đen / Header Noir sắc cạnh
    public static readonly Color Blue = ColorTranslator.FromHtml("#1E8E5A");       // Nhấn hành động chính (Magnus Green)
    public static readonly Color BlueHover = ColorTranslator.FromHtml("#166E45");
    public static readonly Color Muted = ColorTranslator.FromHtml("#6B655B");      // Chữ phụ kiểu mực xám cũ
    public static readonly Color Line = ColorTranslator.FromHtml("#CFC6B4");       // Đường kẻ giấy hồ sơ
    public static readonly Color Bg = ColorTranslator.FromHtml("#F4EFE6");         // Nền giấy hồ sơ ngà (Daylight)
    public static readonly Color Soft = ColorTranslator.FromHtml("#EAE2D2");       // Nền thẻ phụ / bề mặt hồ sơ
    public static readonly Color PaperCard = ColorTranslator.FromHtml("#FAF7F0");  // Tờ hồ sơ sáng
    public static readonly Color Red = ColorTranslator.FromHtml("#C92A2A");        // Đỏ Control
    public static readonly Color Green = ColorTranslator.FromHtml("#1E8E5A");      // Xanh lục Magnus
    public static readonly Color Gold = ColorTranslator.FromHtml("#D4AF37");       // Vàng kim Deus
    public static readonly Color DarkText = ColorTranslator.FromHtml("#1A1917");   // Mực in đậm

    public static Font FontMono(float size = 9.5f, FontStyle style = FontStyle.Regular) => new("Consolas", size, style);
    public static Font FontRegular(float size = 9.5f) => new("Segoe UI", size, FontStyle.Regular);
    public static Font FontBold(float size = 9.5f) => new("Consolas", size, FontStyle.Bold);
    public static Font FontSemiBold(float size = 9.5f) => new("Consolas", size, FontStyle.Bold);
    public static Font FontHeading(float size = 14f) => new("Consolas", size, FontStyle.Bold);
}
