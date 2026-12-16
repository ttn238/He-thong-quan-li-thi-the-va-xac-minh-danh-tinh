namespace DeathManagement.API.DTOs.Report;

/// <summary>
/// Tham số lọc báo cáo thống kê chuyên đề theo thời gian và địa bàn (Task 11.3 / QLTT-113).
/// </summary>
public sealed class ThematicStatisticsFilterRequest
{
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public string? DiaBan { get; set; }
}

public sealed class CountBreakdownItemDto
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Percentage { get; set; }
    public string ColorHex { get; set; } = "#2563eb";
}

public sealed class AreaStatisticsRowDto
{
    public string DiaBan { get; set; } = string.Empty;
    public int SoTinBao { get; set; }
    public int ThiTheChuaXacDinh { get; set; }
    public int ThiTheDaXacDinh { get; set; }
    public int NguoiMatTichDangTim { get; set; }
    public int NguoiMatTichDaTimThay { get; set; }
}

public sealed class UnidentifiedBodySummaryDto
{
    public long MaHoSoThiThe { get; set; }
    public DateTime ThoiGianPhatHien { get; set; }
    public string DiaDiem { get; set; } = string.Empty;
    public string GioiTinh { get; set; } = string.Empty;
    public short? TuoiUocLuong { get; set; }
    public string TrangThai { get; set; } = string.Empty;
}

/// <summary>
/// Báo cáo thống kê chuyên đề toàn diện cho Task 11.3:
/// Tin báo, Thi thể (Đã xác định vs Chưa xác định), Người mất tích, Tỷ lệ đối sánh &amp; xác minh.
/// </summary>
public sealed class ThematicStatisticsDto
{
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    public string? DiaBan { get; set; }
    public DateTime ThoiGianTaoBaoCao { get; set; } = DateTime.Now;

    // 1. Tin báo
    public int TongTinBao { get; set; }
    public List<CountBreakdownItemDto> TinBaoTheoTrangThai { get; set; } = [];
    public List<CountBreakdownItemDto> TinBaoTheoMucDoUuTien { get; set; } = [];

    // 2. Thi thể: Đã xác định danh tính vs Chưa xác định danh tính
    public int TongThiThe { get; set; }
    public int ThiTheDaXacDinh { get; set; }
    public int ThiTheChuaXacDinh { get; set; }
    public decimal TyLeXacDinhDanhTinh => TongThiThe == 0 ? 0m : Math.Round(ThiTheDaXacDinh * 100m / TongThiThe, 1);
    public List<CountBreakdownItemDto> ThiTheTheoTrangThai { get; set; } = [];

    // 3. Người mất tích: Đã tìm thấy vs Đang tìm kiếm
    public int TongNguoiMatTich { get; set; }
    public int MatTichDaTimThay { get; set; }
    public int MatTichDangTimKiem { get; set; }
    public int MatTichCoHoSoNghiVan { get; set; }
    public int MatTichDaDong { get; set; }
    public decimal TyLeTimThay => TongNguoiMatTich == 0 ? 0m : Math.Round(MatTichDaTimThay * 100m / TongNguoiMatTich, 1);
    public List<CountBreakdownItemDto> MatTichTheoTrangThai { get; set; } = [];

    // 4. Tỷ lệ Đối sánh và Xác minh thành công
    public int TongCapDoiSanh { get; set; }
    public int CapDoiSanhChuyenXacMinh { get; set; }
    public int CapDoiSanhLoaiBo { get; set; }
    public decimal TyLeDoiSanhThanhCong => TongCapDoiSanh == 0 ? 0m : Math.Round(CapDoiSanhChuyenXacMinh * 100m / TongCapDoiSanh, 1);

    public int TongPhienXacMinh { get; set; }
    public int XacMinhKhop { get; set; }
    public int XacMinhKhongKhop { get; set; }
    public int XacMinhChoKetLuan { get; set; }
    public int XacMinhDaDuyet { get; set; }
    public decimal TyLeXacMinhThanhCong => TongPhienXacMinh == 0 ? 0m : Math.Round(XacMinhKhop * 100m / TongPhienXacMinh, 1);

    // 5. Thống kê theo Địa bàn & Danh sách thi thể chưa xác định
    public List<AreaStatisticsRowDto> ThongKeTheoDiaBan { get; set; } = [];
    public List<UnidentifiedBodySummaryDto> ThiTheChuaXacDinhGanDay { get; set; } = [];
}
