namespace DeathManagement.API.DTOs.TinBao;

/// <summary>
/// Tham số lọc & tìm kiếm Danh sách tin báo cho cán bộ (Task 10.6).
/// </summary>
public sealed class IncidentFilterRequest
{
    public string? Keyword { get; set; }
    public int? MaLoaiTinBao { get; set; }
    public string? NguonTin { get; set; }
    public string? MucDoUuTien { get; set; }
    public string? TrangThai { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public sealed class IncidentListItemDto
{
    public int MaTinBao { get; set; }
    public string MaTin { get; set; } = string.Empty;
    public int MaLoaiTinBao { get; set; }
    public string TenLoaiTinBao { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string DiaDiem { get; set; } = string.Empty;
    public DateTime ThoiGianXayRa { get; set; }
    public string NguonTin { get; set; } = string.Empty;
    public string? HoTenNguoiBao { get; set; }
    public string? SoDienThoaiNguoiBao { get; set; }
    public string MucDoUuTien { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public DateTime NgayTiepNhan { get; set; }
    public DateTime NgayCapNhat { get; set; }

    public string NhanNguonTin => NguonTin switch
    {
        "NguoiDan" => "Người dân",
        "CanBo"    => "Cán bộ",
        _          => NguonTin
    };

    public string NhanMucDoUuTien => MucDoUuTien switch
    {
        "KhanCap"    => "Khẩn cấp",
        "Cao"        => "Cao",
        "BinhThuong" => "Bình thường",
        "Thap"       => "Thấp",
        _            => MucDoUuTien
    };

    public string NhanTrangThai => TrangThai switch
    {
        "MoiTiepNhan"  => "Mới tiếp nhận",
        "DaTiepNhan"   => "Đã tiếp nhận",
        "YeuCauBoSung" => "Yêu cầu bổ sung",
        "TuChoi"       => "Từ chối",
        "DangXacMinh"  => "Đang xác minh",
        "DaXuLy"       => "Đã xử lý",
        _              => TrangThai
    };
}

public sealed class IncidentPagedResultDto
{
    public List<IncidentListItemDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
