using System.Security.Cryptography;
using System.Text;

namespace InvoiceHub.Infrastructure.Services.Authentication.Security;

public sealed class AuthenticationSecurity : IAuthenticationSecurity
{
    public string HashPassword(string password)
    {
        // 1: Define PBKDF2 parameters — 600,000 iterations (slow on purpose to resist brute force).
        const int iterations = 600_000;

        // 2: Generate a random 16-byte salt (unique per password).
        var salt = RandomNumberGenerator.GetBytes(16);

        // 3: Derive a 32-byte hash using PBKDF2-HMAC-SHA256.
        var hash = Rfc2898DeriveBytes.Pbkdf2(
             Encoding.UTF8.GetBytes(password),
             salt,
             iterations,
             HashAlgorithmName.SHA256,
             32);

        // 4: Encode everything into one string: algorithm$iterations$salt$hash.
        //         This lets VerifyPassword later re-derive using the same parameters.
        return $"pbkdf2-sha256${iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string password, string encoded)
    {
        // 1: Split the stored string by '$'.
        //         Expected format: ["pbkdf2-sha256", "600000", "<base64-salt>", "<base64-hash>"]
        var parts = encoded.Split('$');

        // 2: Validate the format and iteration count.
        //         Reject malformed strings or absurd iteration counts.
        if (parts.Length != 4 ||
            parts[0] != "pbkdf2-sha256" ||
            !int.TryParse(parts[1], out var iterations) ||
            iterations is < 100_000 or > 1_000_000)
            return false;
        
        try
        {
            // 3: Decode the salt and expected hash from Base64.
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);

            // 4: Re-derive the hash using the SAME salt + iterations + password.
            var actual = Rfc2898DeriveBytes.Pbkdf2(
                 Encoding.UTF8.GetBytes(password),
                 salt,
                 iterations,
                 HashAlgorithmName.SHA256,
                 expected.Length);

            // 5: Compare in CONSTANT TIME to prevent timing attacks.
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            // 6: Invalid Base64 → treat as invalid password.
            return false;
        }
    }

    public string CreateOpaqueToken(int bytes = 32) => Base64Url(RandomNumberGenerator.GetBytes(bytes));
    public string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    public bool FixedTimeEquals(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);
        return leftBytes.Length == rightBytes.Length && CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
    }

    public string NormalizeEmail(string email) =>
        email
            .Trim()               // Removes leading and trailing spaces (e.g., " user@test.com " -> "user@test.com")
            .ToUpperInvariant();  // Converts all characters to culture-independent uppercase (e.g., "USER@TEST.COM")
    public string MaskEmail(string email)
    {
        var parts = email.Split('@', 2);
        if (parts.Length != 2 || parts[0].Length == 0) return "your email address";
        var visible = parts[0].Length == 1 ? parts[0] : parts[0][..2];
        return $"{visible}{new string('•', Math.Min(6, Math.Max(2, parts[0].Length - visible.Length)))}@{parts[1]}";
    }

    public string Base64Url(byte[] value) => Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
