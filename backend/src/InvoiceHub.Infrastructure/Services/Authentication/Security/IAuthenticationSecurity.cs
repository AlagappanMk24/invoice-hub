namespace InvoiceHub.Infrastructure.Services.Authentication.Security;

public interface IAuthenticationSecurity
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
    string CreateOpaqueToken(int bytes = 32);
    string HashToken(string token);
    bool FixedTimeEquals(string left, string right);
    string NormalizeEmail(string email);
    string MaskEmail(string email);
    string Base64Url(byte[] value);
}
