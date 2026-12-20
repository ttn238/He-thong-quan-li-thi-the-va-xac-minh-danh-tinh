namespace DeathManagement.API.Entities;

public class CitizenProfile
{
    public long MaCongDan { get; set; }
    public string CCCD { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateTime? NgaySinh { get; set; }
    public string? GioiTinh { get; set; }
    public string? QueQuan { get; set; }
    public string? NoiThuongTru { get; set; }
    public decimal? ChieuCao { get; set; }
    public string? NhomMau { get; set; }
    public string? DacDiemNhanDang { get; set; }
    public string? SoDienThoai { get; set; }
    public string? NguoiLienHeKhanCap { get; set; }
    public string? SDTLienHeKhanCap { get; set; }
    public string? AnhChanDung { get; set; }
    public string TrangThai { get; set; } = "HoatDong";
    public DateTime NgayTao { get; set; } = DateTime.Now;
}

