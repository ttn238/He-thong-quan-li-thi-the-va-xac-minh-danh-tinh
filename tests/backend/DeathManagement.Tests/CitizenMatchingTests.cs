using System.Security.Claims;
using DeathManagement.API.Data;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

[Collection("Epic9 matching")]
public class CitizenMatchingTests
{
    private static void SetUser(string userId, string role, params string[] perms)
    {
        var claims = new List<Claim>
        {
            new(JwtTokenService.ClaimSub, userId),
            new(JwtTokenService.ClaimRole, role)
        };
        foreach (var perm in perms)
            claims.Add(new(JwtTokenService.ClaimPerm, perm));
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private static ApplicationDbContext CreateDummyDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=Dummy;Trusted_Connection=True;")
            .Options;
        return new ApplicationDbContext(opts);
    }

    [Fact]
    public async Task CitizenService_CitizenRole_ThrowsForbidden()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("99", "NGUOI_DAN", "MISSING_PERSON:VIEW:OWN");
        try
        {
            await using var db = CreateDummyDb();
            var svc = new CitizenService(db);
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.GetAllAsync());
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.GetByIdAsync(1));
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.GetByCccdAsync("079098001001"));
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.MatchBodyWithCitizensAsync(1));
            await Assert.ThrowsAsync<ForbiddenException>(() => svc.UpdateStatusAsync(1, "MatTich"));
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task CitizenService_OfficerRole_InvalidStatus_ThrowsArgumentException()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("2", "CONG_AN", "MISSING_PERSON:VIEW:ALL", "MISSING_PERSON:UPDATE:ALL", "BODY:VIEW:ALL");
        try
        {
            await using var db = CreateDummyDb();
            var svc = new CitizenService(db);
            await Assert.ThrowsAsync<ArgumentException>(() => svc.UpdateStatusAsync(10, "InvalidStatus"));
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }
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

