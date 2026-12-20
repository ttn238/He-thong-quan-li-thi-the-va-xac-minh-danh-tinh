namespace DeathManagement.API.Forms;

/// <summary>
/// Bảng màu & Typography hiện đại phong cách Công an - Sinh trắc học (Civic-Biometric Blue):
/// Nền sáng thanh lịch (#F3F6FA), Navy chủ đạo (#0D274D), nhấn Xanh dương (#1D63DC) cùng font Segoe UI sắc nét.
/// </summary>
public static class UITheme
{
    // 3 tông màu nhấn + nền Civic-Biometric Blue
    public static readonly Color ControlRed = ColorTranslator.FromHtml("#DC2626");
    public static readonly Color MagnusGreen = ColorTranslator.FromHtml("#059669");
    public static readonly Color DeusGold = ColorTranslator.FromHtml("#D97706");

    public static readonly Color Navy = ColorTranslator.FromHtml("#0D274D");       // Xanh Navy Công an chủ đạo
    public static readonly Color Blue = ColorTranslator.FromHtml("#1D63DC");       // Xanh dương hành động chính
    public static readonly Color BlueHover = ColorTranslator.FromHtml("#164EC2");
    public static readonly Color Muted = ColorTranslator.FromHtml("#64748B");      // Chữ phụ xám xanh
    public static readonly Color Line = ColorTranslator.FromHtml("#DCE4F0");       // Viền thẻ thanh mảnh
    public static readonly Color Bg = ColorTranslator.FromHtml("#F3F6FA");         // Nền ứng dụng sáng mát
    public static readonly Color Soft = ColorTranslator.FromHtml("#E9EFF7");       // Nền nút/thẻ phụ
    public static readonly Color PaperCard = ColorTranslator.FromHtml("#FFFFFF");  // Thẻ nội dung trắng sạch
    public static readonly Color Red = ColorTranslator.FromHtml("#DC2626");
    public static readonly Color Green = ColorTranslator.FromHtml("#059669");
    public static readonly Color Gold = ColorTranslator.FromHtml("#F59E0B");
    public static readonly Color DarkText = ColorTranslator.FromHtml("#0F172A");

    public static Font FontMono(float size = 9.5f, FontStyle style = FontStyle.Regular) => new("Consolas", size, style);
    public static Font FontRegular(float size = 9.5f) => new("Segoe UI", size, FontStyle.Regular);
    public static Font FontBold(float size = 9.5f) => new("Segoe UI", size, FontStyle.Bold);
    public static Font FontSemiBold(float size = 9.5f) => new("Segoe UI Semibold", size, FontStyle.Regular);
    public static Font FontHeading(float size = 14f) => new("Segoe UI", size, FontStyle.Bold);
}
