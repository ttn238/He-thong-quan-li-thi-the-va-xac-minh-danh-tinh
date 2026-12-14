using System.ComponentModel.DataAnnotations;
using DeathManagement.API.DTOs.Auth;
using DeathManagement.API.Security;
using DeathManagement.API.Services;

namespace DeathManagement.Tests;

public class AuthLoginTests
{
    [Fact]
    public void OfficerUnitCheck_WithMatchingUnit_ReturnsValid()
    {
        var (ok, msg) = AuthService.KiemTraDonViHopLe(
            AuthorizationPolicies.RoleOfficer, "Công an Quận 1", "Công an Quận 1");

        Assert.True(ok);
        Assert.Null(msg);
    }

    [Fact]
    public void OfficerUnitCheck_WithWrongUnit_ReturnsMismatchMessage()
    {
        var (ok, msg) = AuthService.KiemTraDonViHopLe(
            AuthorizationPolicies.RoleOfficer, "Công an Quận 1", "Công an TP. Thủ Đức");

        Assert.False(ok);
        Assert.Contains("không thuộc đơn vị", msg);
    }

    [Fact]
    public void CitizenUnitCheck_IgnoresSelectedUnit()
    {
        var (ok, msg) = AuthService.KiemTraDonViHopLe(
            AuthorizationPolicies.RoleCitizen, null, "Công an Quận 1");

        Assert.True(ok);
        Assert.Null(msg);
    }

    [Theory]
    [InlineData("079092000111", "Nguyễn Thị Lan", "0912345001", null, "123456", true)]
    [InlineData("07909200011", "Nguyễn Thị Lan", "0912345001", null, "123456", false)]
    [InlineData("07909200011A", "Nguyễn Thị Lan", "0912345001", null, "123456", false)]
    [InlineData("079092000111", "Nguyễn Thị Lan", "0912345001", null, "123", false)]
    public void RegisterCitizenRequest_Validation_ChecksCccdAndPassword(
        string cccd, string hoTen, string? sdt, string? email, string matKhau, bool expectedValid)
    {
        var req = new RegisterCitizenRequest(cccd, hoTen, sdt, email, matKhau);
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(req, new ValidationContext(req), results, validateAllProperties: true);

        Assert.Equal(expectedValid, valid);
    }
}
