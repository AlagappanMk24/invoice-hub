namespace InvoiceHub.Application.Models.Authentication
{
    public sealed record AuthTokenResponse(
        string AccessToken, DateTime AccessTokenExpiresAtUtc, AuthUserInfo User);
}