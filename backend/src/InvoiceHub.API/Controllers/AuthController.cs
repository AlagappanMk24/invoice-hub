using System.Security.Claims;
using InvoiceHub.API.Authentication;
using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
using InvoiceHub.Application.Models.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace InvoiceHub.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController(
    IAuthenticationService authenticationService,
    IOtpVerificationService otpVerificationService,
    IPasswordRecoveryService passwordRecoveryService,
    IOAuthAuthenticationService oauthAuthenticationService,
    IAuthCookieService authCookieService) : ControllerBase
{
    private const string RefreshTokenCookieName = "invoicehub.refresh";
    private const string BearerPrefix = "Bearer ";

    // Creates a new user account and returns a generic message (anti-enumeration).
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterAuthRequest request, CancellationToken cancellationToken)
    {
        var registrationResult = await authenticationService.RegisterAsync(request, cancellationToken);
        return StatusCode(registrationResult.StatusCode, new { message = registrationResult.Message });
    }

    // Step 1 of sign-in: checks email + password and sends a login OTP challenge if valid.
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await authenticationService.LoginAsync(request, ClientIpAddress, cancellationToken));

    // Step 2 of sign-in: verifies the 6-digit OTP code, sets the refresh cookie, and returns an access token.
    [HttpPost("login/verify-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request, CancellationToken cancellationToken)
    {
        var verificationResult = await otpVerificationService.VerifyAsync(
            request,
            ClientIpAddress,
            UserAgent,
            cancellationToken);

        return CompleteAuthenticationSession(verificationResult);
    }

    // Sends a new OTP code for an active login challenge (subject to cooldown and resend limits).
    [HttpPost("login/resend-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendOtp(ResendOtpRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await otpVerificationService.ResendAsync(request, cancellationToken));

    // Starts the password reset flow by sending a reset link if the account exists (generic response).
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await passwordRecoveryService.ForgotPasswordAsync(request, cancellationToken));

    // Completes password reset using the email, reset token, and new password.
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await passwordRecoveryService.ResetPasswordAsync(request, cancellationToken));

    // Exchanges the HttpOnly refresh cookie for a new access token and rotated refresh cookie.
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        // Read refresh token from the cookie; empty string lets the service return a clean 401 if missing.
        var refreshToken = Request.Cookies[RefreshTokenCookieName] ?? string.Empty;

        var refreshResult = await authenticationService.RefreshAsync(
            refreshToken,
            ClientIpAddress,
            UserAgent,
            cancellationToken);

        return CompleteAuthenticationSession(refreshResult);
    }

    // Revokes the active session in the DB and clears the refresh cookie in the browser.
    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[RefreshTokenCookieName];

        // Revoke session(s) matching either the refresh cookie or the current Bearer access token.
        await authenticationService.LogoutAsync(refreshToken, BearerToken, cancellationToken);

        // Remove the refresh cookie using the same options used when setting it.
        authCookieService.ClearRefreshToken(Response, Request.IsHttps);

        return NoContent();
    }

    // Step 1 of OAuth sign-in: builds the authorization URL (with state/PKCE) for the chosen provider.
    [HttpPost("oauth/{provider}/begin")]
    [AllowAnonymous]
    public async Task<IActionResult> BeginOAuth(string provider, CancellationToken cancellationToken) =>
        ToActionResult(await oauthAuthenticationService.BeginOAuthAsync(provider, cancellationToken));

    // Step 2 of OAuth sign-in: exchanges the provider's auth code + state and starts an app session.
    [HttpPost("oauth/{provider}/complete")]
    [AllowAnonymous]
    public async Task<IActionResult> CompleteOAuth(
        string provider,
        OAuthExchangeRequest request,
        CancellationToken cancellationToken)
    {
        var oauthResult = await oauthAuthenticationService.CompleteOAuthAsync(
            provider,
            request,
            ClientIpAddress,
            UserAgent,
            cancellationToken);

        return CompleteAuthenticationSession(oauthResult);
    }

    // Returns the currently authenticated user's profile from validated JWT claims.
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var userName = User.Identity?.Name ?? string.Empty;

        var roles = User.FindAll(ClaimTypes.Role)
                .Select(c => c.Value)
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

        if (roles.Length == 0)
            roles = ["User"];

        var primaryRole = roles[0];

        return Ok(new AuthUserInfo(userId, email, userName, primaryRole, roles));
    }

    // Shared helper for login OTP, refresh, and OAuth completion:
    // puts the refresh token in an HttpOnly cookie and returns the access token + user in JSON.
    private IActionResult CompleteAuthenticationSession(AuthOperation<AuthSession> sessionResult)
    {
        if (!sessionResult.Succeeded || sessionResult.Value is null)
        {
            return ToActionResult(sessionResult);
        }

        AuthSession authSession = sessionResult.Value;

        authCookieService.SetRefreshToken(
            Response,
            Request.IsHttps,
            authSession.RefreshToken,
            authSession.RefreshTokenExpiresAtUtc);

        return Ok(new AuthTokenResponse(
            authSession.AccessToken,
            authSession.AccessTokenExpiresAtUtc,
            authSession.User));
    }

    // Converts a service AuthOperation<T> result into a consistent HTTP response or ProblemDetails error.
    private IActionResult ToActionResult<T>(AuthOperation<T> operationResult)
    {
        if (!operationResult.Succeeded)
        {
            return StatusCode(
                operationResult.StatusCode,
                new ProblemDetails
                {
                    Status = operationResult.StatusCode,
                    Title = operationResult.Message
                });
        }

        object? payload = operationResult.Value is bool
            ? new { message = operationResult.Message }
            : operationResult.Value;

        return StatusCode(operationResult.StatusCode, payload);
    }

    private string? ClientIpAddress => HttpContext.Connection.RemoteIpAddress?.ToString();

    private string UserAgent => Request.Headers.UserAgent.ToString();

    // Extracts "<token>" from an "Authorization: Bearer <token>" header, if present.
    private string? BearerToken
    {
        get
        {
            var authorizationHeader = Request.Headers.Authorization.ToString();
            return authorizationHeader.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
                ? authorizationHeader[BearerPrefix.Length..]
                : null;
        }
    }
}