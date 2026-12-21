using DeathManagement.API.Data;
using DeathManagement.API.Repositories;
using DeathManagement.API.Repositories.Interfaces;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace DeathManagement.API;

internal static class BodyApiHost
{
    public static void Run(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddAuthentication("DesktopJwt")
            .AddScheme<AuthenticationSchemeOptions, DesktopAuthenticationHandler>("DesktopJwt", _ => { })
            .AddScheme<AuthenticationSchemeOptions, BodyJwtHandler>("Bearer", _ => { });
        builder.Services.AddAuthorization();
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });
        builder.Services.AddScoped<ApplicationDbContext>(_ => AppRuntime.NewDb());
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IRoleRepository, RoleRepository>();
        builder.Services.AddScoped<IRoleService, RoleService>();
        builder.Services.AddScoped<IBodyRepository, BodyRepository>();
        builder.Services.AddScoped<IBodyService, BodyService>();
        builder.Services.AddScoped<IObjectRepository, ObjectRepository>();
        builder.Services.AddScoped<IObjectService, ObjectService>();
        builder.Services.AddScoped<IMissingPersonRepository, MissingPersonRepository>();
        builder.Services.AddScoped<IMissingPersonService, MissingPersonService>();
        builder.Services.AddScoped<ICitizenService, CitizenService>();
        builder.Services.AddScoped<IImageService, ImageService>();
        builder.Services.AddScoped<IStorageRepository, StorageRepository>();
        builder.Services.AddScoped<IStorageService, StorageService>();
        builder.Services.AddScoped<IMortuaryService, MortuaryService>();
        builder.Services.AddScoped<IHandoverRepository, HandoverRepository>();
        builder.Services.AddScoped<IHandoverService, HandoverService>();
        builder.Services.AddScoped<IIdentificationRepository, IdentificationRepository>();
        builder.Services.AddScoped<IIdentificationService, IdentificationService>();
        builder.Services.AddScoped<IVerificationRepository, VerificationRepository>();
        builder.Services.AddScoped<IVerificationService, VerificationService>();
        builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        builder.Services.AddScoped<IAuditLogService, AuditLogService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IDviService, DviService>();
        builder.Services.AddScoped<IReportService, ReportService>();
        builder.Services.AddControllers().AddJsonOptions(options =>
            options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull);
        var app = builder.Build();
        var accessor = app.Services.GetRequiredService<IHttpContextAccessor>();
        AccessControl.PrincipalProvider = () => accessor.HttpContext?.User.Identity?.IsAuthenticated == true
            ? accessor.HttpContext.User : null;
        app.Use(async (context, next) =>
        {
            try { await next(context); }
            catch (Exception ex) when (ex is UnauthenticatedException or ForbiddenException or KeyNotFoundException or ArgumentException or InvalidOperationException)
            {
                context.Response.StatusCode = ex switch
                {
                    UnauthenticatedException => 401,
                    ForbiddenException => 403,
                    KeyNotFoundException => 404,
                    _ => 400
                };
                await context.Response.WriteAsJsonAsync(new { message = ex.Message });
            }
        });
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}

internal sealed class DesktopAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var header = Request.Headers.Authorization.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(AuthenticateResult.NoResult());
        var principal = JwtTokenService.Validate(header[7..]);
        return Task.FromResult(principal == null ? AuthenticateResult.Fail("Invalid token")
            : AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }
}
