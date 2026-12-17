using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DeathManagement.API.Security;

/// <summary>
/// Attribute kiểm tra quyền Lớp 1 tại API Controller / Action (QLTT-131).
/// Kết hợp với Lớp 2 tại Service/Interceptor để đảm bảo không lọt quyền ở cả tầng HTTP lẫn gọi nội bộ.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute : Attribute, IAuthorizationFilter
{
    public string Resource { get; }
    public string Action { get; }

    public RequirePermissionAttribute(string resource, string action)
    {
        Resource = resource;
        Action = action;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = ResolveUser(context);
        if (user?.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                message = "Bạn chưa đăng nhập hoặc phiên làm việc đã hết hạn."
            });
            return;
        }

        if (!HasPermission(user, Resource, Action))
        {
            context.Result = new ObjectResult(new
            {
                message = $"Bạn không có quyền thực hiện thao tác ({Resource}:{Action}).",
                resource = Resource,
                action = Action
            })
            {
                StatusCode = 403
            };
        }
    }

    internal static ClaimsPrincipal? ResolveUser(AuthorizationFilterContext context)
    {
        var httpUser = context.HttpContext?.User;
        if (httpUser?.Identity?.IsAuthenticated == true)
            return httpUser;
        return AccessControl.Principal;
    }

    internal static bool HasPermission(ClaimsPrincipal user, string resource, string action)
    {
        var prefix = $"{resource}:{action}:";
        foreach (var c in user.FindAll(JwtTokenService.ClaimPerm))
        {
            if (c.Value.StartsWith(prefix, StringComparison.Ordinal))
                return true;
        }
        return false;
    }
}

/// <summary>
/// Yêu cầu thỏa ít nhất MỘT trong các quyền dạng "RESOURCE:ACTION".
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequireAnyPermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly (string Resource, string Action)[] _options;

    public RequireAnyPermissionAttribute(params string[] resourceActions)
    {
        _options = resourceActions
            .Select(x => x.Split(':', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(parts => parts.Length >= 2)
            .Select(parts => (parts[0], parts[1]))
            .ToArray();
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = RequirePermissionAttribute.ResolveUser(context);
        if (user?.Identity?.IsAuthenticated != true)
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                message = "Bạn chưa đăng nhập hoặc phiên làm việc đã hết hạn."
            });
            return;
        }

        var allowed = _options.Any(o => RequirePermissionAttribute.HasPermission(user, o.Resource, o.Action));
        if (!allowed)
        {
            var requiredText = string.Join(" hoặc ", _options.Select(o => $"{o.Resource}:{o.Action}"));
            context.Result = new ObjectResult(new
            {
                message = $"Bạn không có quyền thực hiện thao tác (yêu cầu {requiredText})."
            })
            {
                StatusCode = 403
            };
        }
    }
}
