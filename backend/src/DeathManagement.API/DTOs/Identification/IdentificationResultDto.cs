namespace DeathManagement.API.DTOs.Identification;

public sealed class IdentificationMatchResultDto
{
    public long MaHoSoThiThe { get; set; }
    public int TongUngVien { get; set; }
    public decimal DiemToiThieu { get; set; }
    public DateTime ThoiGianChay { get; set; }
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

