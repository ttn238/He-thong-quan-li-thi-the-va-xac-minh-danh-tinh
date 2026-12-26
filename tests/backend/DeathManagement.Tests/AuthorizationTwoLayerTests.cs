using System.Reflection;
using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Xunit;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.Tests;

[CollectionDefinition("Auth two layer", DisableParallelization = true)]
public class AuthTwoLayerCollection { }

[Collection("Auth two layer")]
public class AuthorizationTwoLayerTests
{
    private static ClaimsPrincipal MakePrincipal(string userId, string roleCode)
    {
        var claims = new List<Claim>
        {
            new(JwtTokenService.ClaimSub, userId),
            new(JwtTokenService.ClaimRole, roleCode),
        };
        foreach (var perm in BuildPermissionClaims(roleCode))
            claims.Add(new Claim(JwtTokenService.ClaimPerm, perm));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }

    private static AuthorizationFilterContext CreateAuthContext(ClaimsPrincipal? user)
    {
        var httpContext = new DefaultHttpContext();
        if (user != null) httpContext.User = user;
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
        return new AuthorizationFilterContext(actionContext, new List<IFilterMetadata>());
    }

    [Fact]
    public void OnlyCongAnDuyet_HasVerificationApprovePermission()
    {
        Assert.False(IsAllowed(RoleAdmin, ResourceVerification, ActionApprove));
        Assert.False(IsAllowed(RoleOfficer, ResourceVerification, ActionApprove));
        Assert.False(IsAllowed(RoleMorgue, ResourceVerification, ActionApprove));
        Assert.False(IsAllowed(RoleCitizen, ResourceVerification, ActionApprove));
        Assert.True(IsAllowed(RoleApprover, ResourceVerification, ActionApprove));
    }

    [Fact]
    public void RequirePermissionAttribute_BlocksUnauthenticatedWith401_AndUnauthorizedWith403()
    {
        var attr = new RequirePermissionAttribute(ResourceVerification, ActionApprove);

        // 1. Chưa đăng nhập -> 401
        var unauthCtx = CreateAuthContext(null);
        var prev = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => null;
        try
        {
            attr.OnAuthorization(unauthCtx);
            Assert.IsType<UnauthorizedObjectResult>(unauthCtx.Result);

            // 2. CONG_AN gọi APPROVE -> 403
            var officerCtx = CreateAuthContext(MakePrincipal("2", RoleOfficer));
            attr.OnAuthorization(officerCtx);
            var forbidden = Assert.IsType<ObjectResult>(officerCtx.Result);
            Assert.Equal(403, forbidden.StatusCode);

            // 3. CONG_AN_DUYET gọi APPROVE -> Cho qua (Result == null)
            var approverCtx = CreateAuthContext(MakePrincipal("3", RoleApprover));
            attr.OnAuthorization(approverCtx);
            Assert.Null(approverCtx.Result);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public void VerticalEscalation_CitizenCannotCallAdminOrOfficerControllerAttributes()
    {
        var citizen = MakePrincipal("10", RoleCitizen);
        var bodyAttr = new RequirePermissionAttribute(ResourceBody, ActionCreate);
        var ctx1 = CreateAuthContext(citizen);
        bodyAttr.OnAuthorization(ctx1);
        Assert.Equal(403, Assert.IsType<ObjectResult>(ctx1.Result).StatusCode);

        var handoverAttr = new RequirePermissionAttribute(ResourceHandover, ActionConfirm);
        var ctx2 = CreateAuthContext(citizen);
        handoverAttr.OnAuthorization(ctx2);
        Assert.Equal(403, Assert.IsType<ObjectResult>(ctx2.Result).StatusCode);

        var reportAttr = new RequireAnyPermissionAttribute("REPORT:VIEW", "VERIFICATION:APPROVE");
        var ctx3 = CreateAuthContext(citizen);
        reportAttr.OnAuthorization(ctx3);
        Assert.Equal(403, Assert.IsType<ObjectResult>(ctx3.Result).StatusCode);
    }

    [Fact]
    public void HorizontalIdor_CitizenScopeOwnBlocksOtherOwner()
    {
        var prev = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => MakePrincipal("101", RoleCitizen);
        try
        {
            // Chính chủ (101) được phép trên Incident
            AccessControl.RequireOwnerOrAll(ResourceIncident, ActionUpdate, 101);

            // Người khác (202) bị chặn 403 ForbiddenException
            Assert.Throws<ForbiddenException>(() =>
                AccessControl.RequireOwnerOrAll(ResourceIncident, ActionUpdate, 202));

            // Công dân không được phép thêm/sửa trực tiếp hồ sơ người mất tích
            Assert.Throws<ForbiddenException>(() =>
                AccessControl.Require(ResourceMissingPerson, ActionCreate));
            Assert.Throws<ForbiddenException>(() =>
                AccessControl.Require(ResourceMissingPerson, ActionUpdate));
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    [Fact]
    public void AllTargetControllers_HaveAuthorizeAndPermissionAttributes()
    {
        var controllerTypes = new[]
        {
            typeof(BodyController),
            typeof(HandoverController),
            typeof(VerificationController),
            typeof(MissingPersonController),
            typeof(IdentificationController),
            typeof(ObjectController),
            typeof(ReportController),
            typeof(CaseHistoryController),
            typeof(NotificationController),
        };

        foreach (var t in controllerTypes)
        {
            Assert.NotNull(t.GetCustomAttribute<AuthorizeAttribute>());
        }

        // VerificationController.Approve phải khóa chặt VERIFICATION:APPROVE
        var approveMethod = typeof(VerificationController).GetMethod(nameof(VerificationController.Approve))!;
        var approveAttr = approveMethod.GetCustomAttribute<RequirePermissionAttribute>();
        Assert.NotNull(approveAttr);
        Assert.Equal(ResourceVerification, approveAttr!.Resource);
        Assert.Equal(ActionApprove, approveAttr.Action);
    }
}
