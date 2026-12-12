using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Ai;
using DeathManagement.API.Forms;
using DeathManagement.API.Security;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[CollectionDefinition("Epic9 matching", DisableParallelization = true)]
public class Epic9MatchingCollection { }

[Collection("Epic9 matching")]
public class Epic9MatchingTests
{
    private static void SetUser(string userId, string role, string perm)
    {
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim("sub", userId),
                new Claim("role", role),
                new Claim("perm", perm)
            }, "test"));
    }

    [Fact]
    public void ParseCriteriaScores_KeyValueFormat_ParsesAllCriteria()
    {
        var dict = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
        FrmDoiSanhXacMinh.ParseCriteriaScores("CoBan=88.5, DiaDiem=72.0, ThoiGian=95, HinhAnh=81.25", dict);

        Assert.Equal(88.5m, dict["CoBan"]);
        Assert.Equal(72.0m, dict["DiaDiem"]);
        Assert.Equal(95m, dict["ThoiGian"]);
        Assert.Equal(81.25m, dict["HinhAnh"]);
    }

    [Fact]
    public void ParseCriteriaScores_JsonFormat_ParsesAllCriteria()
    {
        var dict = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
        FrmDoiSanhXacMinh.ParseCriteriaScores("{\"CoBan\":91.2,\"DiaDiem\":65,\"ThoiGian\":80.5,\"HinhAnh\":77.8}", dict);

        Assert.Equal(91.2m, dict["CoBan"]);
        Assert.Equal(65m, dict["DiaDiem"]);
        Assert.Equal(80.5m, dict["ThoiGian"]);
        Assert.Equal(77.8m, dict["HinhAnh"]);
    }

    [Fact]
    public void ParseCriteriaScores_NullOrEmpty_LeavesDictionaryEmpty()
    {
        var dict = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
        FrmDoiSanhXacMinh.ParseCriteriaScores(null, dict);
        FrmDoiSanhXacMinh.ParseCriteriaScores("   ", dict);
        Assert.Empty(dict);
    }

    [Fact]
    public async Task CompareImages_WithoutPermission_ThrowsForbidden()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("99", "NGUOI_DAN", "MISSING_PERSON:VIEW:OWN");
        try
        {
            var ctrl = new IdentificationController();
            await Assert.ThrowsAsync<ForbiddenException>(() =>
                ctrl.CompareImages(new CompareProfileImagesRequest { MaHoSoThiThe = 1, MaHoSoMatTich = 2 }));
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public async Task CompareImages_InvalidIds_ReturnsBadRequest()
    {
        var prev = AccessControl.PrincipalProvider;
        SetUser("1", "CONG_AN", "MATCHING:VIEW:ALL");
        try
        {
            var ctrl = new IdentificationController();
            var res = await ctrl.CompareImages(new CompareProfileImagesRequest { MaHoSoThiThe = 0, MaHoSoMatTich = 2 });
            Assert.IsType<BadRequestObjectResult>(res.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public void FaceDtos_DefaultProperties_AreSafe()
    {
        var emb = new FaceEmbeddingDto();
        var cmp = new FaceCompareResultDto();
        Assert.Equal("", emb.EmbeddingBase64);
        Assert.Equal("Thap", cmp.MatchLevel);
    }
}
