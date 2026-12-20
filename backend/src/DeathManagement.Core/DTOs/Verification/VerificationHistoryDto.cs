namespace DeathManagement.API.DTOs.Verification;

/// <summary>
/// Kết quả tra cứu tổng hợp lịch sử xác minh danh tính (Task 9.10 — Lưu lịch sử xác minh).
/// Tổng hợp dữ liệu từ XacMinh, PheDuyet, DoiSanh và NhatKyHeThong.
/// </summary>
public class VerificationHistoryDto
{
    public long? MaHoSoThiThe { get; set; }
    public long? MaHoSoMatTich { get; set; }
    public int TongSoPhien => PhienXacMinh.Count;
    public int SoPhienDaDuyet => PhienXacMinh.Count(x => string.Equals(x.TrangThaiXacMinh, "DaDuyet", StringComparison.OrdinalIgnoreCase));
    public int SoPhienChoDuyet => PhienXacMinh.Count(x => string.Equals(x.TrangThaiXacMinh, "ChoDuyet", StringComparison.OrdinalIgnoreCase));
    public int SoPhienTuChoi => PhienXacMinh.Count(x =>
        string.Equals(x.TrangThaiXacMinh, "TuChoiDuyet", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(x.TrangThaiXacMinh, "KhongPhuHop", StringComparison.OrdinalIgnoreCase));

    /// <summary>Danh sách các phiên thẩm tra, kết luận và phê duyệt.</summary>
    public List<VerificationHistoryItemDto> PhienXacMinh { get; set; } = new();

    /// <summary>Dòng thời gian nhật ký hệ thống (NhatKyHeThong) liên quan đến các phiên xác minh/phê duyệt.</summary>
    public List<VerificationAuditEntryDto> NhatKyLienQuan { get; set; } = new();
}

/// <summary>
/// Chi tiết một phiên xác minh kèm thông tin đối sánh và phê duyệt (XacMinh + DoiSanh + PheDuyet).
/// </summary>
public class VerificationHistoryItemDto
{
    // Thông tin phiên xác minh (XacMinh)
    public long MaXacMinh { get; set; }
    public string? PhuongPhap { get; set; }
    public DateTime ThoiGianXacMinh { get; set; }
    public string TrangThaiXacMinh { get; set; } = string.Empty;
    public string? KetQua { get; set; }
    public string? NhanXet { get; set; }
    public decimal? MucDoChacChan { get; set; }
    public string? BangChung { get; set; }
    public long MaTaiKhoanThucHien { get; set; }
    public string NguoiThucHien { get; set; } = string.Empty;

    // Thông tin cặp đối sánh (DoiSanh + HoSoNguoiMatTich)
    public long MaDoiSanh { get; set; }
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string HoTenNguoiMatTich { get; set; } = string.Empty;
    public decimal? DiemDoiSanh { get; set; }
    public string? MucDoPhuHop { get; set; }
    public string TrangThaiDoiSanh { get; set; } = string.Empty;
    public string? TieuChiDoiSanh { get; set; }
    public DateTime ThoiGianDoiSanh { get; set; }
    public string? NguoiYeuCauDoiSanh { get; set; }

    // Thông tin phê duyệt (PheDuyet — LEFT JOIN)
    public long? MaPheDuyet { get; set; }
    public DateTime? ThoiGianPheDuyet { get; set; }
    public string? TrangThaiPheDuyet { get; set; }
    public string? YKienPheDuyet { get; set; }
    public long? MaNguoiDuyet { get; set; }
    public string? NguoiDuyet { get; set; }

    public string DiemDoiSanhHienThi => DiemDoiSanh.HasValue ? $"{DiemDoiSanh.Value:0.##}%" : "—";
    public string MucDoChacChanHienThi => MucDoChacChan.HasValue ? $"{MucDoChacChan.Value:0.##}%" : "—";

    public string NhanTrangThaiXacMinh => TrangThaiXacMinh switch
    {
        "DangXacMinh" => "Đang xác minh",
        "ChoDuyet"    => "Chờ phê duyệt",
        "DaDuyet"     => "Đã phê duyệt",
        "TuChoiDuyet" => "Từ chối duyệt",
        "KhongPhuHop" => "Không phù hợp",
        _             => TrangThaiXacMinh
    };

    public string NhanKetQua => KetQua switch
    {
        "Khop"      => "Khớp danh tính",
        "KhongKhop" => "Không khớp",
        null or ""  => "Chưa kết luận",
        _           => KetQua
    };

    public string NhanTrangThaiPheDuyet => TrangThaiPheDuyet switch
    {
        "ChoDuyet" => "Chờ duyệt",
        "DaDuyet"  => "Đã duyệt",
        "TuChoi"   => "Từ chối",
        null or "" => "Chưa trình duyệt",
        _          => TrangThaiPheDuyet
    };
}

/// <summary>
/// Một bản ghi nhật ký hệ thống (NhatKyHeThong) liên quan đến quy trình xác minh / phê duyệt.
/// </summary>
public class VerificationAuditEntryDto
{
    public long MaNhatKy { get; set; }
    public DateTime ThoiGian { get; set; }
    public string HanhDong { get; set; } = string.Empty;
    public string DoiTuongTacDong { get; set; } = string.Empty;
    public long? MaTaiKhoan { get; set; }
    public string NguoiThaoTac { get; set; } = "Hệ thống";

    public string LoaiSuKien =>
        DoiTuongTacDong.StartsWith("PheDuyet#", StringComparison.OrdinalIgnoreCase) ? "Phê duyệt" :
        DoiTuongTacDong.StartsWith("XacMinh#", StringComparison.OrdinalIgnoreCase) ? "Thẩm tra / Xác minh" :
        DoiTuongTacDong.StartsWith("DoiSanh#", StringComparison.OrdinalIgnoreCase) ? "Đối sánh" :
        "Hệ thống";
}
