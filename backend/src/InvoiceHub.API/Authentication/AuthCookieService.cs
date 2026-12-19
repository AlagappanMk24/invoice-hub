using Microsoft.Extensions.Options;

namespace InvoiceHub.API.Authentication
{
    // Centralizes creation and deletion of the refresh-token cookie.
    // Handles secure/HttpOnly/SameSite/Path/Expiry so controllers stay clean.
    public sealed class AuthCookieService(
       IOptions<AuthCookieOptions> cookieOptions,
       IWebHostEnvironment environment) : IAuthCookieService
    {
        private readonly AuthCookieOptions _options = cookieOptions.Value;

        public void SetRefreshToken(HttpResponse response, bool isHttpsRequest, string refreshToken, DateTime expiresAtUtc)
        {
            // 1: Append the cookie to the HTTP response.
            // 2: Use BuildCookieOptions to compute secure/HttpOnly/SameSite/Path/Expiry.
            response.Cookies.Append(
                _options.RefreshTokenCookieName,
                refreshToken,
                BuildCookieOptions(isHttpsRequest, expiresAtUtc));
        }

        public void ClearRefreshToken(HttpResponse response, bool isHttpsRequest)
        {
            // 1: Delete the cookie using the SAME options as Set.
            //         The browser removes the cookie when it sees the same name + path.
            response.Cookies.Delete(
                _options.RefreshTokenCookieName,
                BuildCookieOptions(isHttpsRequest, expiresAtUtc: null));
        }

        private CookieOptions BuildCookieOptions(bool isHttpsRequest, DateTime? expiresAtUtc)
        {
            // 1: Resolve SameSite mode from config (default: Strict).
            var sameSiteMode = ResolveSameSiteMode();

            // 2: Decide the Secure flag:
            //         - HTTPS request → Secure
            //         - Non-dev environment → Secure
            //         - SameSite=None → Secure (browser requirement)
            var useSecureCookie =
                isHttpsRequest ||
                !environment.IsDevelopment() ||
                sameSiteMode == SameSiteMode.None;

            // 3: Return the fully-configured cookie options.
            return new CookieOptions
            {
                HttpOnly = true,  // JS cannot read it (XSS protection)
                Secure = useSecureCookie,  // only sent over HTTPS
                SameSite = sameSiteMode,  // CSRF protection
                Path = _options.RefreshTokenCookiePath,
                Expires = expiresAtUtc.HasValue ? new DateTimeOffset(expiresAtUtc.Value) : null,
                IsEssential = true    // skip cookie consent banners
            };
        }
        private SameSiteMode ResolveSameSiteMode() =>
            _options.SameSite ?? SameSiteMode.Strict;
    }
}