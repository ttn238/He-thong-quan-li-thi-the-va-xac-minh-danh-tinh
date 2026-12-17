using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.Helpers;
using DeathManagement.API.Security;
using Xunit;

namespace DeathManagement.Tests;

public class GpsAndWorkflowTests
{
    [Fact]
    public void GpsCoordinateValidation_WorksForValidInvalidAndVietnamBounds()
    {
        Assert.True(GpsLocationHelper.IsValidCoordinate(10.776889, 106.700806));
        Assert.True(GpsLocationHelper.IsInVietnamBounds(10.776889, 106.700806)); // TP.HCM
        Assert.True(GpsLocationHelper.IsInVietnamBounds(21.028511, 105.804817)); // Hà Nội

        Assert.False(GpsLocationHelper.IsValidCoordinate(0, 0));
        Assert.False(GpsLocationHelper.IsValidCoordinate(95, 106));
        Assert.False(GpsLocationHelper.IsValidCoordinate(10, 185));
        Assert.False(GpsLocationHelper.IsInVietnamBounds(35.6762, 139.6503)); // Tokyo
    }

    [Fact]
    public void AppendAndExtractGpsTag_RoundTripsAndRespectsMaxLength()
    {
        var updated = GpsLocationHelper.AppendOrReplaceGpsTag("10 Trần Hưng Đạo, Q1", 10.776889, 106.700806, 255);
        Assert.Contains("[GPS: 10.776889, 106.700806]", updated);
        Assert.True(GpsLocationHelper.TryExtractGpsTag(updated, out var lat, out var lon));
        Assert.Equal(10.776889, lat, 5);
        Assert.Equal(106.700806, lon, 5);

        // Thay thế tag cũ khi chọn vị trí mới
        var replaced = GpsLocationHelper.AppendOrReplaceGpsTag(updated, 21.028511, 105.804817, 255);
        Assert.DoesNotContain("10.776889", replaced);
        Assert.Contains("[GPS: 21.028511, 105.804817]", replaced);
    }

    [Fact]
    public async Task NotificationController_WithoutAuth_ThrowsUnauthenticated()
    {
        var prev = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => null;
        try
        {
            var ctrl = new NotificationController();
            await Assert.ThrowsAsync<UnauthenticatedException>(() => ctrl.GetMyNotifications());
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }
}
