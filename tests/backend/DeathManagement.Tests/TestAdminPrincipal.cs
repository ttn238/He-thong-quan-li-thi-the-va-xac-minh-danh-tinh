using System.Security.Claims;
using DeathManagement.API.Security;
using DeathManagement.API.Services;

[assembly: Xunit.CollectionBehavior(DisableTestParallelization = true)]

namespace DeathManagement.Tests;

/// <summary>Thiết lập principal Admin cho các test service đã có kiểm tra RBAC (AccessControl là static).</summary>
internal static class TestAdminPrincipal
{
    public static void Apply()
    {
        AccessControl.PrincipalProvider = () =>
        {
            var claims = new List<Claim>
            {
                new(JwtTokenService.ClaimSub, "1"),
                new(JwtTokenService.ClaimRole, AuthorizationPolicies.RoleAdmin)
            };
            foreach (var perm in AuthorizationPolicies.BuildPermissionClaims(AuthorizationPolicies.RoleAdmin))
                claims.Add(new Claim(JwtTokenService.ClaimPerm, perm));
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        };
    }
}
