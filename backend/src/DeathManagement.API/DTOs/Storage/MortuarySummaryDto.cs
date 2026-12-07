namespace DeathManagement.API.DTOs.Storage;

/// <summary>
/// DTO báo cáo tổng quan thông tin nhà tang lễ / đơn vị lưu trữ và công suất kho chứa.
/// Số liệu được tổng hợp theo thời gian thực từ view v_TinhTrangViTri.
/// </summary>
public class MortuarySummaryDto
{
    /// <summary>Tổng số khu vực lưu trữ (Khu A, Khu B...)</summary>
    public int TongSoKhuVuc { get; set; }

    /// <summary>Tổng số tủ lưu trữ trên toàn kho</summary>
    public int TongSoTu { get; set; }

    /// <summary>Tổng số ngăn chứa trong kho</summary>
    public int TongSoNgan { get; set; }

    /// <summary>Tổng sức chứa tối đa của toàn kho</summary>
    public int TongSucChua { get; set; }

    /// <summary>Số lượng thi thể hiện đang lưu giữ trong kho</summary>
    public int SoLuongThiTheDangLuuGiu { get; set; }

    /// <summary>Số ngăn đang dùng / đã lấp đầy (TrangThaiViTri = DangLuuGiu)</summary>
    public int SoNganDangDung { get; set; }

    /// <summary>Số ngăn còn trống / sẵn sàng tiếp nhận (TrangThaiViTri = Trong)</summary>
    public int SoNganConTrong { get; set; }

    /// <summary>Số chỗ còn trống theo sức chứa (TongSucChua - SoLuongThiTheDangLuuGiu)</summary>
    public int SoChoConTrong => Math.Max(0, TongSucChua - SoLuongThiTheDangLuuGiu);

    /// <summary>Tỷ lệ lấp đầy kho theo phần trăm (0 - 100%), tính theo thời gian thực</summary>
    public double TiLeLapDay => TongSucChua > 0
        ? Math.Round((double)SoLuongThiTheDangLuuGiu / TongSucChua * 100, 1)
        : 0;

    /// <summary>Cờ đánh dấu toàn kho đã đầy 100%</summary>
    public bool DaDay => TongSucChua > 0 && SoLuongThiTheDangLuuGiu >= TongSucChua;

    /// <summary>Mức độ cảnh báo công suất: BinhThuong (&lt; 80%), CanhBao (80% - &lt; 100%), DaDay (&gt;= 100%)</summary>
    public string MucDoCanhBao
    {
        get
        {
            if (DaDay) return "DaDay";
            if (TiLeLapDay >= 80) return "CanhBao";
            return "BinhThuong";
        }
    }

    /// <summary>Mã màu hex cảnh báo công suất: Đỏ (#c0392b), Vàng (#d97706), Xanh (#1fa971)</summary>
    public string MauCanhBao
    {
        get
        {
            if (DaDay) return "#c0392b";
            if (TiLeLapDay >= 80) return "#d97706";
            return "#1fa971";
        }
    }

    /// <summary>Thời điểm tổng hợp số liệu</summary>
    public DateTime ThoiGianCapNhat { get; set; } = DateTime.Now;

    /// <summary>Chi tiết công suất phân theo từng khu vực</summary>
    public List<StorageZoneDto> ChiTietTheoKhu { get; set; } = new();
}
