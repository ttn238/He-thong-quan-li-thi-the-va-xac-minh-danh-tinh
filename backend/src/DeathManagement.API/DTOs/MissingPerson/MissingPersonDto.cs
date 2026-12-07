using MissingPersonEntity = DeathManagement.API.Entities.MissingPerson;

namespace DeathManagement.API.DTOs.MissingPerson;

public class RelativeDto
{
    public long MaNguoiThan { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string? QuanHe { get; set; }
    public string? SoDienThoai { get; set; }
    public string? DiaChi { get; set; }
    public long MaHoSoMatTich { get; set; }
}

public class MissingPersonDto
{
    public long MaHoSoMatTich { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public DateTime? NgaySinh { get; set; }
    public int? TuoiUocTinh => NgaySinh.HasValue
        ? Math.Max(0, DateTime.Today.Year - NgaySinh.Value.Year
            - (DateTime.Today < NgaySinh.Value.AddYears(DateTime.Today.Year - NgaySinh.Value.Year) ? 1 : 0))
        : null;
    public string? GioiTinh { get; set; }
    public DateTime? ThoiGianMatTich { get; set; }
    public string? NoiMatTich { get; set; }
    public string TrangThai { get; set; } = "DangTimKiem";
    public decimal? ChieuCao { get; set; }
    public string? DacDiemNhanDang { get; set; }
    public MissingPersonCharacteristicsDto DacDiemChiTiet { get; set; } = new();
    public long? MaNguoiTao { get; set; }

    public string NhanTrangThai => MissingPersonEntity.GetStatusLabel(TrangThai);
    public string MauTrangThai => MissingPersonEntity.GetStatusColorHex(TrangThai);

    public List<RelativeDto> NguoiThans { get; set; } = new();
}
