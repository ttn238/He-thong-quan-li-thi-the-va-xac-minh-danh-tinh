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

public sealed class IncidentAttachmentDto
{
    public long? MaHinhAnh { get; set; }
    public int? MaTep { get; set; }
    public string TenFile { get; set; } = string.Empty;
    public string DuongDan { get; set; } = string.Empty;
    public string LoaiTep { get; set; } = "IMAGE";
    public long? KichThuoc { get; set; }
    public string? MoTa { get; set; }
    public DateTime ThoiGianTaiLen { get; set; }
    public bool LaHinhAnh => string.Equals(LoaiTep, "IMAGE", StringComparison.OrdinalIgnoreCase)
                             || TenFile.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                             || TenFile.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                             || TenFile.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                             || TenFile.EndsWith(".webp", StringComparison.OrdinalIgnoreCase)
                             || TenFile.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase);
}

public sealed class IncidentDetailDto
{
    public int MaTinBao { get; set; }
    public string MaTin { get; set; } = string.Empty;
    public int MaLoaiTinBao { get; set; }
    public string TenLoaiTinBao { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public DateTime ThoiGianXayRa { get; set; }
    public string DiaDiem { get; set; } = string.Empty;
    public string NguonTin { get; set; } = string.Empty;
    public string? HoTenNguoiBao { get; set; }
    public string? SoDienThoaiNguoiBao { get; set; }
    public string? EmailNguoiBao { get; set; }
    public long? MaTaiKhoanTiepNhan { get; set; }
    public string MucDoUuTien { get; set; } = string.Empty;
    public string TrangThai { get; set; } = string.Empty;
    public string? GhiChuXuLy { get; set; }
    public string? PhanHoiNguoiBao { get; set; }
    public DateTime NgayTiepNhan { get; set; }
    public DateTime NgayCapNhat { get; set; }
    public List<IncidentAttachmentDto> TepDinhKem { get; set; } = [];
    public List<IncidentTrackingHistoryDto> LichSu { get; set; } = [];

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
