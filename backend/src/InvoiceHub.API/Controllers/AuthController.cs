using System.Security.Claims;
using InvoiceHub.API.Authentication;
using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.DTOs.Authentication.Requests;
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

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterAuthRequest request, CancellationToken cancellationToken)
    {
        var registrationResult = await authenticationService.RegisterAsync(request, cancellationToken);
        return StatusCode(registrationResult.StatusCode, new { message = registrationResult.Message });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await authenticationService.LoginAsync(request, ClientIpAddress, cancellationToken));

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

    [HttpPost("login/resend-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendOtp(ResendOtpRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await otpVerificationService.ResendAsync(request, cancellationToken));

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await passwordRecoveryService.ForgotPasswordAsync(request, cancellationToken));

    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(ResetPasswordAuthRequest request, CancellationToken cancellationToken) =>
        ToActionResult(await passwordRecoveryService.ResetPasswordAsync(request, cancellationToken));

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[RefreshTokenCookieName] ?? string.Empty;
        var refreshResult = await authenticationService.RefreshAsync(
            refreshToken,
            ClientIpAddress,
            UserAgent,
            cancellationToken);

        return CompleteAuthenticationSession(refreshResult);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[RefreshTokenCookieName];
        await authenticationService.LogoutAsync(refreshToken, BearerToken, cancellationToken);
        authCookieService.ClearRefreshToken(Response, Request.IsHttps);
        return NoContent();
    }

    [HttpPost("oauth/{provider}/begin")]
    [AllowAnonymous]
    public async Task<IActionResult> BeginOAuth(string provider, CancellationToken cancellationToken) =>
        ToActionResult(await oauthAuthenticationService.BeginOAuthAsync(provider, cancellationToken));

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

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var userName = User.Identity?.Name ?? string.Empty;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "User";

        return Ok(new AuthUserInfo(userId, email, userName, role));
    }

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