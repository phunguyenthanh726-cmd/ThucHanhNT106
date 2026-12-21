using System.Security.Claims;
using System.Text.Encodings.Web;
using Bai7.Server.Models;
using Bai7.Server.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Bai7.Server.Security;

public sealed class BearerJwtAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName = "Bearer";
    private const string AuthErrorItemKey = "Bai7.AuthErrorDetail";

    private readonly JwtTokenService _jwtTokenService;
    private readonly DataStore _dataStore;

    public BearerJwtAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        JwtTokenService jwtTokenService,
        DataStore dataStore)
        : base(options, logger, encoder)
    {
        _jwtTokenService = jwtTokenService;
        _dataStore = dataStore;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authHeaders) ||
            authHeaders.Count == 0)
        {
            Context.Items[AuthErrorItemKey] = "Not authenticated";
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        string? header = authHeaders.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(header) ||
            !header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            Context.Items[AuthErrorItemKey] = "Could not validate credentials";
            return Task.FromResult(AuthenticateResult.Fail("Authorization header must use Bearer scheme."));
        }

        string token = header["Bearer ".Length..].Trim();
        if (string.IsNullOrEmpty(token))
        {
            Context.Items[AuthErrorItemKey] = "Could not validate credentials";
            return Task.FromResult(AuthenticateResult.Fail("Bearer token is empty."));
        }

        ClaimsPrincipal? principal = _jwtTokenService.ValidateToken(token);
        if (principal is null)
        {
            Context.Items[AuthErrorItemKey] = "Could not validate credentials";
            return Task.FromResult(AuthenticateResult.Fail("Invalid or expired JWT token."));
        }

        string? sub = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(sub, out int userId))
        {
            Context.Items[AuthErrorItemKey] = "Could not validate credentials";
            return Task.FromResult(AuthenticateResult.Fail("Invalid token subject claim."));
        }

        UserEntity? user = _dataStore.FindUserById(userId);
        if (user is null || !user.IsActive)
        {
            Context.Items[AuthErrorItemKey] = "Could not validate credentials";
            return Task.FromResult(AuthenticateResult.Fail("User no longer exists or is inactive."));
        }

        var ticket = new AuthenticationTicket(principal, SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.WWWAuthenticate = "Bearer";
        Response.ContentType = "application/json; charset=utf-8";

        string detail = Context.Items.TryGetValue(AuthErrorItemKey, out object? value) && value is string s
            ? s
            : "Not authenticated";

        await Response.WriteAsJsonAsync(new ErrorResponse(detail));
    }

    protected override async Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        Response.ContentType = "application/json; charset=utf-8";
        await Response.WriteAsJsonAsync(new ErrorResponse("Not enough permissions"));
    }
}
