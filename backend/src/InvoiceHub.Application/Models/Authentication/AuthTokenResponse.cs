public sealed record AuthTokenResponse(
    string AccessToken, DateTime AccessTokenExpiresAtUtc, AuthUserInfo User);