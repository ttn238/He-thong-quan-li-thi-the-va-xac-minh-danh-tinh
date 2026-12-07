using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DeathManagement.API.Security;

/// <summary>
/// Authentication handler cho Body API: xác thực Bearer JWT bằng cùng khóa/kỳ hạn với ứng dụng desktop.
/// Nhờ vậy [Authorize] hoạt động đúng và trả 401 thay vì lỗi "No authenticationScheme was specified".
/// </summary>
public sealed class BodyJwtHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());

        var principal = JwtTokenService.Validate(header[7..].Trim());
        if (principal?.Identity?.IsAuthenticated != true)
            return Task.FromResult(AuthenticateResult.Fail("Token không hợp lệ hoặc đã hết hạn."));

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, Scheme.Name)));
    }
}
