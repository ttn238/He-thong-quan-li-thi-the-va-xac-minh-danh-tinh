using System.Security.Claims;
using DeathManagement.API.Security;

namespace DeathManagement.Tests;

[CollectionDefinition("Authenticated services", DisableParallelization = true)]
public sealed class AuthenticatedServicesCollection
{
}

public static class TestAuthorization
{
    public static void SetAdmin()
    {
        var claims = new List<Claim>
        {
            new(JwtTokenService.ClaimSub, "1"),
            new(JwtTokenService.ClaimRole, AuthorizationPolicies.RoleAdmin)
        };

        claims.AddRange(AuthorizationPolicies.BuildPermissionClaims(AuthorizationPolicies.RoleAdmin)
            .Select(permission => new Claim(JwtTokenService.ClaimPerm, permission)));

        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
    }
}
