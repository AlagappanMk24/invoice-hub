namespace InvoiceHub.Application.Models.Authentication
{
    public sealed record AuthSession(
        string AccessToken, DateTime AccessTokenExpiresAtUtc, string RefreshToken, DateTime RefreshTokenExpiresAtUtc, AuthUserInfo User);
}