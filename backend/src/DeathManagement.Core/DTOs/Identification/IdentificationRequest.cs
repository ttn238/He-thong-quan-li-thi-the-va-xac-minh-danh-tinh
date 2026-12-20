namespace DeathManagement.API.DTOs.Identification;

public sealed class IdentificationMatchRequest
{
    public long MaHoSoThiThe { get; set; }
    public decimal DiemToiThieu { get; set; } = 50;
}

public sealed class CreateVerificationFromMatchRequest
{
    public string? PhuongPhap { get; set; } = "Đối chiếu hồ sơ và hình ảnh";
}
