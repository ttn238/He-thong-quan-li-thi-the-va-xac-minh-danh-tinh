namespace DeathManagement.API.DTOs.Report;

/// <summary>
/// Dữ liệu tổng hợp cho 3 biểu đồ Dashboard lãnh đạo (Task 10.14):
/// (1) Cột/Đường theo 12 tháng, (2) Tròn tỷ lệ trạng thái thi thể, (3) Thanh ngang tỷ lệ lấp đầy kho theo Khu.
/// </summary>
public class DashboardChartsDto
{
    public int Nam { get; set; }
    public int TongTinBaoNam => ThongKeTheoThang.Sum(x => x.SoTinBao);
    public int TongThiTheNam => ThongKeTheoThang.Sum(x => x.SoThiTheTiepNhan);
    public int TongXacMinhThanhCongNam => ThongKeTheoThang.Sum(x => x.SoXacMinhThanhCong);
    public int TongHoSoThiThe => PhanBoTrangThaiThiThe.Sum(x => x.SoLuong);

    /// <summary>Biểu đồ 1: Số lượng tin báo, thi thể tiếp nhận và ca xác minh thành công theo 12 tháng.</summary>
    public List<MonthlyTrendPointDto> ThongKeTheoThang { get; set; } = new();

    /// <summary>Biểu đồ 2: Tỷ lệ phân bổ trạng thái hồ sơ thi thể.</summary>
    public List<BodyStatusSliceDto> PhanBoTrangThaiThiThe { get; set; } = new();

    /// <summary>Biểu đồ 3: Tỷ lệ lấp đầy công suất kho lưu trữ theo từng Khu vực.</summary>
    public List<ZoneOccupancyBarDto> CongSuatTheoKhu { get; set; } = new();
}

public class MonthlyTrendPointDto
{
    public int Thang { get; set; }
    public string NhanThang => $"T{Thang}";
    public int SoTinBao { get; set; }
    public int SoThiTheTiepNhan { get; set; }
    public int SoXacMinhThanhCong { get; set; }
}

public class BodyStatusSliceDto
{
    public string TrangThai { get; set; } = string.Empty;
    public string NhanTrangThai { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal TyLePhanTram { get; set; }
    public string MauHex { get; set; } = "#64748b";
}

public class ZoneOccupancyBarDto
{
    public string Khu { get; set; } = string.Empty;
    public int TongSucChua { get; set; }
    public int DangChua { get; set; }
    public int ConTrong { get; set; }
    public decimal TyLeLapDay { get; set; }
}
