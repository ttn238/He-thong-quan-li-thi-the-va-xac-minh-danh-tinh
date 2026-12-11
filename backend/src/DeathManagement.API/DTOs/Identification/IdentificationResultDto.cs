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
