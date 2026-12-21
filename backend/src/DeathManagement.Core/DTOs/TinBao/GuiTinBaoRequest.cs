using System.Text.RegularExpressions;

namespace DeathManagement.API.DTOs.TinBao;

public class GuiTinBaoRequest
{
    public static readonly IReadOnlyList<string> ValidPriorities = ["KhanCap", "Cao", "BinhThuong", "Thap"];

    public int MaLoaiTinBao { get; set; }
    public string TieuDe { get; set; } = "";
    public string NoiDung { get; set; } = "";
    public DateTime ThoiGianXayRa { get; set; }
    public string DiaDiem { get; set; } = "";
    public string? TinhThanh { get; set; }
    public string? QuanHuyen { get; set; }
    public string? XaPhuong { get; set; }
    public string? HoTenNguoiBao { get; set; }
    public string? SoDienThoaiNguoiBao { get; set; }
    public string MucDoUuTien { get; set; } = "BinhThuong";
    public bool AnDanh { get; set; }

    /// <summary>Ghép địa chỉ đầy đủ từ Địa chỉ cụ thể, Xã/Phường, Quận/Huyện, Tỉnh/Thành.</summary>
    public string BuildFullAddress()
    {
        var parts = new[] { DiaDiem, XaPhuong, QuanHuyen, TinhThanh }
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s!.Trim())
            .ToList();
        var full = string.Join(", ", parts);
        return full.Length > 500 ? full[..500] : full;
    }

    /// <summary>Kiểm tra đầy đủ các trường bắt buộc theo tiêu chí nghiệm thu Task 10.3.</summary>
    public List<string> Validate()
    {
        var errors = new List<string>();

        if (MaLoaiTinBao <= 0)
            errors.Add("Vui lòng chọn loại tin báo.");

        if (string.IsNullOrWhiteSpace(TieuDe))
            errors.Add("Tiêu đề tin báo không được để trống.");
        else if (TieuDe.Trim().Length > 200)
            errors.Add("Tiêu đề tin báo không được vượt quá 200 ký tự.");

        if (ThoiGianXayRa == default)
            errors.Add("Vui lòng nhập thời gian phát hiện sự việc.");
        else if (ThoiGianXayRa > DateTime.Now.AddMinutes(5))
            errors.Add("Thời gian phát hiện không được nằm ở tương lai.");

        if (string.IsNullOrWhiteSpace(BuildFullAddress()))
            errors.Add("Địa điểm sự việc không được để trống.");

        if (string.IsNullOrWhiteSpace(NoiDung))
            errors.Add("Nội dung mô tả sự việc không được để trống.");

        if (!ValidPriorities.Contains(MucDoUuTien, StringComparer.OrdinalIgnoreCase))
            errors.Add("Mức độ ưu tiên không hợp lệ (KhanCap, Cao, BinhThuong, Thap).");

        if (!AnDanh && !string.IsNullOrWhiteSpace(SoDienThoaiNguoiBao))
        {
            var sdt = SoDienThoaiNguoiBao.Trim();
            if (!Regex.IsMatch(sdt, @"^\+?\d{9,12}$"))
                errors.Add("Số điện thoại liên hệ phải gồm 9–12 chữ số.");
        }

        return errors;
    }

    public static string FormatMaTin(int maTinBao) => $"TB{maTinBao:D6}";
}

public class LoaiTinBaoDto
{
    public int MaLoaiTinBao { get; set; }
    public string TenLoaiTinBao { get; set; } = "";
}

public class GuiTinBaoResultDto
{
    public int MaTinBao { get; set; }
    public string MaTin { get; set; } = "";
    public string TieuDe { get; set; } = "";
    public string DiaDiem { get; set; } = "";
    public DateTime ThoiGianXayRa { get; set; }
    public string MucDoUuTien { get; set; } = "BinhThuong";
    public int SoAnhDaTaiLen { get; set; }
    public string ThongBao { get; set; } = "";
    public string? CoQuanGanNhat { get; set; }
    public double? KhoangCachKm { get; set; }
}
