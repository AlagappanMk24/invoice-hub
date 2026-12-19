namespace InvoiceHub.API.Authentication;

public sealed class AuthCookieOptions
{
    public const string SectionName = "Authentication:Cookie";
    public string RefreshTokenCookieName { get; set; } = "invoicehub.refresh";
    public string RefreshTokenCookiePath { get; set; } = "/api/v1/auth/refresh";
    public SameSiteMode? SameSite { get; set; }
}