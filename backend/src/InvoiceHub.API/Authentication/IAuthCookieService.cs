namespace InvoiceHub.API.Authentication
{
    public interface IAuthCookieService
    {
        void SetRefreshToken(HttpResponse response, bool isHttpsRequest, string refreshToken, DateTime expiresAtUtc);
        void ClearRefreshToken(HttpResponse response, bool isHttpsRequest);
    }
}