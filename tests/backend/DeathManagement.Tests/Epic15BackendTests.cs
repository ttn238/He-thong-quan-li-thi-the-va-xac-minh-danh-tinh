using System.Reflection;
using System.Text.Json;
using DeathManagement.API.Controllers;
using DeathManagement.API.Entities;
using DeathManagement.API.Helpers;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeathManagement.Tests;

public class Epic15BackendTests
{
    [Fact]
    public void GeoDistanceHelper_Haversine_ComputesExpectedDistanceBetweenHcmcAndHanoi()
    {
        // Quận 1 TP.HCM (10.776889, 106.700806) -> Hoàn Kiếm Hà Nội (21.024500, 105.841170) ~ 1143 km
        var km = GeoDistanceHelper.CalculateHaversineKm(10.776889, 106.700806, 21.024500, 105.841170);
        Assert.InRange(km, 1130.0, 1160.0);
    }

    [Fact]
    public void GeoDistanceHelper_SamePoint_ReturnsZero_AndInvalidThrows()
    {
        Assert.Equal(0.0, GeoDistanceHelper.CalculateHaversineKm(10.776889, 106.700806, 10.776889, 106.700806));
        Assert.False(GeoDistanceHelper.IsValidCoordinate(95.0, 106.7));
        Assert.False(GeoDistanceHelper.IsValidCoordinate(10.7, 190.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => GeoDistanceHelper.CalculateHaversineKm(95.0, 106.7, 10.7, 106.7));
    }

    [Fact]
    public void IncidentController_SubmitEmergency_HasAllowAnonymousAndHttpPostEmergency()
    {
        var method = typeof(IncidentController).GetMethod(nameof(IncidentController.SubmitEmergency));
        Assert.NotNull(method);
        Assert.NotNull(method!.GetCustomAttribute<AllowAnonymousAttribute>());
        var postAttr = method.GetCustomAttribute<HttpPostAttribute>();
        Assert.NotNull(postAttr);
        Assert.Equal("emergency", postAttr!.Template);
    }

    [Fact]
    public void BodyController_ExposesReopenAndDviEndpoints()
    {
        var reopen = typeof(BodyController).GetMethod(nameof(BodyController.Reopen));
        var getDvi = typeof(BodyController).GetMethod(nameof(BodyController.GetDvi));
        var upsertDvi = typeof(BodyController).GetMethod(nameof(BodyController.UpsertDvi));

        Assert.NotNull(reopen);
        Assert.NotNull(getDvi);
        Assert.NotNull(upsertDvi);
        Assert.Equal("{id:long}/reopen", reopen!.GetCustomAttribute<HttpPostAttribute>()?.Template);
        Assert.Equal("{id:long}/dvi", getDvi!.GetCustomAttribute<HttpGetAttribute>()?.Template);
        Assert.Equal("{id:long}/dvi", upsertDvi!.GetCustomAttribute<HttpPutAttribute>()?.Template);
    }

    [Fact]
    public void DviRecord_ValidLevels_ContainsG1AndG2Standards()
    {
        Assert.Contains(DviRecord.LevelChuaThuThap, DviRecord.ValidLevels);
        Assert.Contains(DviRecord.LevelMotPhan, DviRecord.ValidLevels);
        Assert.Contains(DviRecord.LevelDayDuG1, DviRecord.ValidLevels);
        Assert.Contains(DviRecord.LevelDayDuG2, DviRecord.ValidLevels);
    }

    [Fact]
    public void RepoTrackedConfigs_ContainNoHardcodedJwtOrSaSecrets()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
        var imageAppSettings = Path.Combine(root, "backend", "src", "DeathManagement.ImageApi", "appsettings.json");
        var apiAppSettings = Path.Combine(root, "backend", "src", "DeathManagement.API", "appsettings.json");
        var composeFile = Path.Combine(root, "docker-compose.yml");

        Assert.True(File.Exists(imageAppSettings));
        Assert.True(File.Exists(apiAppSettings));
        Assert.True(File.Exists(composeFile));

        using var imgDoc = JsonDocument.Parse(File.ReadAllText(imageAppSettings));
        var imgJwtKey = imgDoc.RootElement.GetProperty("Jwt").GetProperty("Key").GetString();
        Assert.True(string.IsNullOrEmpty(imgJwtKey));

        using var apiDoc = JsonDocument.Parse(File.ReadAllText(apiAppSettings));
        var apiJwtKey = apiDoc.RootElement.GetProperty("Jwt").GetProperty("Key").GetString();
        Assert.True(string.IsNullOrEmpty(apiJwtKey));

        var composeText = File.ReadAllText(composeFile);
        Assert.DoesNotContain("YourStrongPassword123!", composeText);
        Assert.Contains("${MSSQL_SA_PASSWORD", composeText);
    }
}
