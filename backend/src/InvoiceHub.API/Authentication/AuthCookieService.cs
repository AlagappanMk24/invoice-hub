using Microsoft.Extensions.Options;

namespace InvoiceHub.API.Authentication
{
    public sealed class AuthCookieService(
       IOptions<AuthCookieOptions> cookieOptions,
       IWebHostEnvironment environment) : IAuthCookieService
    {
        private readonly AuthCookieOptions _options = cookieOptions.Value;

        public void SetRefreshToken(HttpResponse response, bool isHttpsRequest, string refreshToken, DateTime expiresAtUtc)
        {
            response.Cookies.Append(
                _options.RefreshTokenCookieName,
                refreshToken,
                BuildCookieOptions(isHttpsRequest, expiresAtUtc));
        }

        public void ClearRefreshToken(HttpResponse response, bool isHttpsRequest)
        {
            response.Cookies.Delete(
                _options.RefreshTokenCookieName,
                BuildCookieOptions(isHttpsRequest, expiresAtUtc: null));
        }

        private CookieOptions BuildCookieOptions(bool isHttpsRequest, DateTime? expiresAtUtc)
        {
            var sameSiteMode = ResolveSameSiteMode();
            var useSecureCookie =
                isHttpsRequest ||
                !environment.IsDevelopment() ||
                sameSiteMode == SameSiteMode.None;

            return new CookieOptions
            {
                HttpOnly = true,
                Secure = useSecureCookie,
                SameSite = sameSiteMode,
                Path = _options.RefreshTokenCookiePath,
                Expires = expiresAtUtc.HasValue ? new DateTimeOffset(expiresAtUtc.Value) : null,
                IsEssential = true
            };
        }
        private SameSiteMode ResolveSameSiteMode() =>
            _options.SameSite ?? SameSiteMode.Strict;
    }
}