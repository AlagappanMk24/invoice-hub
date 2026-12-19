using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed record OAuthProviderSettings(string ClientId, string ClientSecret, string? TenantId);

public sealed record OAuthProviderIdentity(string Subject, string Email, string Name, bool EmailVerified);

public sealed partial class OAuthProviderGateway(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration)
{
    public string GetRedirectUri() =>
        configuration["Authentication:OAuth:RedirectUri"] ?? "http://localhost:4200/auth/callback";

    public OAuthProviderSettings? GetSettings(string provider)
    {
        var section = configuration.GetSection($"Authentication:OAuth:{provider}");
        var clientId = section["ClientId"];
        var clientSecret = section["ClientSecret"];
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            return null;

        var tenant = section["TenantId"] ?? "common";
        if (provider == "microsoft" && !TenantPattern().IsMatch(tenant))
            return null;

        return new(clientId, clientSecret, provider == "microsoft" ? tenant : null);
    }

    public async Task<OAuthProviderIdentity?> ExchangeCodeAsync(
        string provider,
        OAuthProviderSettings settings,
        string code,
        string verifier,
        CancellationToken ct)
    {
        var client = httpClientFactory.CreateClient("oauth");
        var tokenParams = new Dictionary<string, string>
        {
            ["client_id"] = settings.ClientId,
            ["client_secret"] = settings.ClientSecret,
            ["code"] = code,
            ["redirect_uri"] = GetRedirectUri(),
            ["grant_type"] = "authorization_code",
            ["code_verifier"] = verifier
        };

        if (provider == "microsoft")
        {
            tokenParams["scope"] = GetScopes("microsoft"); // "openid email profile User.Read"
        }

        using var tokenReq = new HttpRequestMessage(HttpMethod.Post, GetTokenEndpoint(provider, settings))
        {
            Content = new FormUrlEncodedContent(tokenParams)
        };

        if (provider == "github")
        {
            tokenReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        using var tokenRes = await client.SendAsync(tokenReq, ct);
        if (!tokenRes.IsSuccessStatusCode)
        {
            var errorBody = await tokenRes.Content.ReadAsStringAsync(ct);
            // Log errorBody (e.g., invalid_client, invalid_grant, AADSTS...)
            return null;
        }

        await using var tokenStream = await tokenRes.Content.ReadAsStreamAsync(ct);
        using var tokenDoc = await JsonDocument.ParseAsync(tokenStream, cancellationToken: ct);
        var accessToken = tokenDoc.RootElement.TryGetProperty("access_token", out var at) ? at.GetString() : null;
        if (string.IsNullOrWhiteSpace(accessToken)) return null;

        return provider switch
        {
            "google" => await GetGoogleIdentityAsync(client, accessToken, ct),
            "microsoft" => await GetMicrosoftIdentityAsync(client, accessToken, ct),
            "github" => await GetGitHubIdentityAsync(client, accessToken, ct),
            _ => null
        };
    }

    public static string NormalizeProvider(string provider)
    {
        var p = provider.Trim().ToLowerInvariant();
        return p is "google" or "microsoft" or "github" ? p : string.Empty;
    }

    public static string GetAuthorizeEndpoint(string provider, OAuthProviderSettings s) => provider switch
    {
        "google" => "https://accounts.google.com/o/oauth2/v2/auth",
        "microsoft" => $"https://login.microsoftonline.com/{Uri.EscapeDataString(s.TenantId!)}/oauth2/v2.0/authorize",
        "github" => "https://github.com/login/oauth/authorize",
        _ => throw new InvalidOperationException($"Unsupported provider '{provider}'.")
    };

    public static string GetScopes(string provider) => provider switch
    {
        "google" => "openid email profile",
        "microsoft" => "openid email profile User.Read",
        _ => "read:user user:email"
    };

    private static string GetTokenEndpoint(string provider, OAuthProviderSettings s) => provider switch
    {
        "google" => "https://oauth2.googleapis.com/token",
        "microsoft" => $"https://login.microsoftonline.com/{Uri.EscapeDataString(s.TenantId!)}/oauth2/v2.0/token",
        _ => "https://github.com/login/oauth/access_token"
    };

    private static async Task<OAuthProviderIdentity?> GetGoogleIdentityAsync(HttpClient client, string token, CancellationToken ct)
    {
        using var doc = await GetJsonAsync(client, "https://openidconnect.googleapis.com/v1/userinfo", token, ct);
        if (doc is null) return null;
        var root = doc.RootElement;
        return new(ReadStr(root, "sub"), ReadStr(root, "email"), ReadStr(root, "name"), ReadBool(root, "email_verified"));
    }

    private static async Task<OAuthProviderIdentity?> GetMicrosoftIdentityAsync(HttpClient client, string token, CancellationToken ct)
    {
        using var doc = await GetJsonAsync(client,
         "https://graph.microsoft.com/v1.0/me?$select=id,displayName,mail,userPrincipalName",
         token, ct);
        if (doc is null) return null;

        var root = doc.RootElement;
        var subject = ReadStr(root, "id");
        var displayName = ReadStr(root, "displayName");
        var mail = ReadStr(root, "mail");
        var upn = ReadStr(root, "userPrincipalName");

        var email = !string.IsNullOrWhiteSpace(mail)
        ? mail
        : IsRealEmail(upn)
            ? upn
            : string.Empty;

        if (string.IsNullOrWhiteSpace(email))
            return null;
        return new(subject, email, displayName, EmailVerified: true);
    }

    private static async Task<OAuthProviderIdentity?> GetGitHubIdentityAsync(HttpClient client, string token, CancellationToken ct)
    {
        using var userDoc = await GetJsonAsync(client, "https://api.github.com/user", token, ct);
        using var emailsDoc = await GetJsonAsync(client, "https://api.github.com/user/emails", token, ct);
        if (userDoc is null || emailsDoc is null) return null;

        var primaryVerified = emailsDoc.RootElement.EnumerateArray()
            .FirstOrDefault(e => ReadBool(e, "primary") && ReadBool(e, "verified"));
        if (primaryVerified.ValueKind == JsonValueKind.Undefined) return null;

        return new(ReadStr(userDoc.RootElement, "id"), ReadStr(primaryVerified, "email"), ReadStr(userDoc.RootElement, "name"), true);
    }

    private static async Task<JsonDocument?> GetJsonAsync(HttpClient client, string url, string token, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.UserAgent.ParseAdd("InvoiceHub/1.0");
        using var res = await client.SendAsync(req, ct);
        if (!res.IsSuccessStatusCode) return null;
        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        return await JsonDocument.ParseAsync(stream, cancellationToken: ct);
    }

    private static string ReadStr(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) ? (v.ValueKind == JsonValueKind.String ? v.GetString() ?? string.Empty : v.ToString()) : string.Empty;

    private static bool ReadBool(JsonElement el, string name) =>
        el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.True;

    [GeneratedRegex("^[A-Za-z0-9.-]{1,128}$", RegexOptions.CultureInvariant)]
    private static partial Regex TenantPattern();

    private static bool IsRealEmail(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        if (!value.Contains('@')) return false;

        // B2B guests: `alice_contoso.com#EXT#@tenant.onmicrosoft.com`
        if (value.Contains("#EXT#", StringComparison.OrdinalIgnoreCase)) return false;

        // Default tenant UPNs: `alice@contoso.onmicrosoft.com` — not a real deliverable
        // email unless the tenant explicitly uses it that way.
        if (value.EndsWith(".onmicrosoft.com", StringComparison.OrdinalIgnoreCase)) return false;

        // Basic structural check
        var parts = value.Split('@');
        if (parts.Length != 2) return false;
        if (parts[0].Length == 0 || parts[1].Length == 0) return false;

        return true;
    }
}