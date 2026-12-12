namespace DeathManagement.API.DTOs.Identification;

/// <summary>
/// Tham số trọng số và ngưỡng đối sánh đọc động từ bảng ThamSoHeThong.
/// </summary>
public sealed class MatchingParametersDto
{
    public decimal WeightBasic { get; set; } = 50m;
    public decimal WeightLocation { get; set; } = 30m;
    public decimal WeightTime { get; set; } = 20m;

    public decimal ThresholdPriority { get; set; } = 90m;
    public decimal ThresholdVerify { get; set; } = 75m;
    public decimal ThresholdPossible { get; set; } = 50m;
}

/// <summary>
/// Phân rã chi tiết điểm thành phần, trọng số hiệu lực sau chuẩn hóa NULL và mức độ phù hợp (Task 9.2).
/// </summary>
public sealed class SimilarityBreakdownDto
{
    public decimal? DiemCoBan { get; set; }
    public decimal? DiemDiaDiem { get; set; }
    public decimal? DiemThoiGian { get; set; }

    public decimal TrongSoCoBanGoc { get; set; }
    public decimal TrongSoDiaDiemGoc { get; set; }
    public decimal TrongSoThoiGianGoc { get; set; }

    /// <summary>Trọng số thực tế (%) sau khi tự động chuẩn hóa lại mẫu số khi có tiêu chí NULL.</summary>
    public decimal TrongSoCoBanHieuLuc { get; set; }
    public decimal TrongSoDiaDiemHieuLuc { get; set; }
    public decimal TrongSoThoiGianHieuLuc { get; set; }

    public decimal TongMauSoHieuLuc { get; set; }
    public List<string> TieuChiBiKhuyet { get; set; } = [];

    public decimal? TongDiem { get; set; }
    public string? MucDoPhuHop { get; set; }

    public string NhanMucDoPhuHop => MucDoPhuHop switch
    {
        "UuTien" => "Ưu tiên xác minh",
        "CanXacMinh" => "Cần xác minh",
        "CoKhaNang" => "Có khả năng",
        "Thap" => "Độ phù hợp thấp",
        _ => "Chưa có điểm"
    };
}

public sealed class SimilarityScoreRequest
{
    public decimal? DiemCoBan { get; set; }
    public decimal? DiemDiaDiem { get; set; }
    public decimal? DiemThoiGian { get; set; }
}

/// <summary>
/// Yêu cầu tính điểm kết hợp dữ liệu SQL + hình ảnh AI theo tỷ trọng chuẩn dự án (Task 9.7):
/// Thông tin cá nhân 30%, Hình ảnh 25%, Đặc điểm nhận dạng 20%, Địa điểm 15%, Thời gian 10%.
/// </summary>
public sealed class CombinedMatchScoreRequest
{
    public long? MaDoiSanh { get; set; }
    public long? MaHoSoThiThe { get; set; }
    public long? MaHoSoMatTich { get; set; }

    public decimal? DiemThongTinCaNhan { get; set; }
    public decimal? DiemHinhAnh { get; set; }
    public decimal? DiemDacDiemNhanDang { get; set; }
    public decimal? DiemDiaDiem { get; set; }
    public decimal? DiemThoiGian { get; set; }
    public bool CapNhatDb { get; set; } = true;
}

public sealed class CombinedMatchScoreDto
{
    public long? MaDoiSanh { get; set; }
    public long? MaHoSoThiThe { get; set; }
    public long? MaHoSoMatTich { get; set; }

    public decimal? DiemThongTinCaNhan { get; set; }
    public decimal? DiemHinhAnh { get; set; }
    public decimal? DiemDacDiemNhanDang { get; set; }
    public decimal? DiemDiaDiem { get; set; }
    public decimal? DiemThoiGian { get; set; }

    // Tỷ trọng chuẩn dự án: 30% / 25% / 20% / 15% / 10%
    public decimal TyTrongThongTinCaNhan { get; set; } = 30m;
    public decimal TyTrongHinhAnh { get; set; } = 25m;
    public decimal TyTrongDacDiemNhanDang { get; set; } = 20m;
    public decimal TyTrongDiaDiem { get; set; } = 15m;
    public decimal TyTrongThoiGian { get; set; } = 10m;

    public decimal TongMauSoHieuLuc { get; set; }
    public decimal? DiemDoiSanh { get; set; }
    public string? MucDoPhuHop { get; set; }
    public string TieuChi { get; set; } = string.Empty;
    public bool DaCapNhatDoiSanh { get; set; }

    public string NhanMucDoPhuHop => MucDoPhuHop switch
    {
        "UuTien" => "Ưu tiên xác minh",
        "CanXacMinh" => "Cần xác minh",
        "CoKhaNang" => "Có khả năng",
        "Thap" => "Độ phù hợp thấp",
        _ => "Chưa có điểm"
    };
}

public sealed class IdentificationMatchResultDto
{
    public long MaHoSoThiThe { get; set; }
    public int TongUngVien { get; set; }
    public decimal DiemToiThieu { get; set; }
    public DateTime ThoiGianChay { get; set; }
    public MatchingParametersDto? ThamSoApDung { get; set; }
    public List<IdentificationCandidateDto> UngVien { get; set; } = [];
}

public sealed class IdentificationCandidateDto
{
    public long MaDoiSanh { get; set; }
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public decimal? DiemDoiSanh { get; set; }
    public string? MucDoPhuHop { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? TieuChi { get; set; }
    public SimilarityBreakdownDto? PhanRaDiem { get; set; }

    public string NhanMucDoPhuHop => MucDoPhuHop switch
    {
        "UuTien" => "Ưu tiên xác minh",
        "CanXacMinh" => "Cần xác minh",
        "CoKhaNang" => "Có khả năng",
        "Thap" => "Độ phù hợp thấp",
        _ => "Chưa có điểm"
    };
}

public sealed class CreateVerificationResultDto
{
    public long MaXacMinh { get; set; }
    public long MaDoiSanh { get; set; }
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string Message { get; set; } = string.Empty;
}

public sealed class MatchProcedureRow
{
    public long MaDoiSanh { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public decimal? DiemDoiSanh { get; set; }
    public string? MucDoPhuHop { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public string? TieuChi { get; set; }
}

public sealed class MatchLinkRow
{
    public long MaHoSoThiThe { get; set; }
    public long MaHoSoMatTich { get; set; }
    public string TrangThai { get; set; } = string.Empty;
}
