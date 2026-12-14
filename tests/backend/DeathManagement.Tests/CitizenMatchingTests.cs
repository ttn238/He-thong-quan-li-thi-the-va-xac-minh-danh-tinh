using DeathManagement.API.Entities;
using DeathManagement.API.Services;

namespace DeathManagement.Tests;

public class CitizenMatchingTests
{
    [Fact]
    public void ScoreCandidate_HighMatchOnGenderAgeHeightLocationAndTrait_ReturnsHighScore()
    {
        var body = new Body
        {
            MaHoSoThiThe = 1,
            ThoiGianPhatHien = new DateTime(2026, 10, 20),
            DiaDiem = "Quận 1, TP.HCM",
            GioiTinh = "Nam",
            TuoiUocLuong = 28,
            ChieuCao = 172m,
            DacDiemCoThe = "Tóc ngắn đen, có vết sẹo nhỏ ở cổ tay phải"
        };

        var citizen = new CitizenProfile
        {
            MaCongDan = 1,
            CCCD = "079098001001",
            HoTen = "Nguyễn Hoàng Nam",
            NgaySinh = new DateTime(1998, 3, 15),
            GioiTinh = "Nam",
            NoiThuongTru = "Bình Thạnh, TP.HCM",
            ChieuCao = 172m,
            DacDiemNhanDang = "Tóc ngắn đen, có sẹo nhỏ 2cm ở cổ tay phải"
        };

        var result = CitizenService.ScoreCandidate(body, citizen);

        Assert.True(result.DiemPhuHop >= 75m);
        Assert.Equal("UuTien", result.MucDoPhuHop);
        Assert.Contains("Khớp giới tính", result.LyDoKhop);
        Assert.Contains("sẹo", result.LyDoKhop);
    }

    [Fact]
    public void ScoreCandidate_MismatchGenderAndTraits_ReturnsLowScore()
    {
        var body = new Body
        {
            MaHoSoThiThe = 2,
            ThoiGianPhatHien = new DateTime(2026, 10, 20),
            DiaDiem = "Hà Nội",
            GioiTinh = "Nu",
            TuoiUocLuong = 22,
            ChieuCao = 155m,
            DacDiemCoThe = "Tóc dài"
        };

        var citizen = new CitizenProfile
        {
            MaCongDan = 5,
            CCCD = "048071001005",
            HoTen = "Võ Văn Thành",
            NgaySinh = new DateTime(1971, 9, 9),
            GioiTinh = "Nam",
            NoiThuongTru = "Đà Nẵng",
            ChieuCao = 175m,
            DacDiemNhanDang = "Nốt ruồi má trái"
        };

        var result = CitizenService.ScoreCandidate(body, citizen);

        Assert.Equal(0m, result.DiemPhuHop);
        Assert.Equal("Thap", result.MucDoPhuHop);
    }
}

