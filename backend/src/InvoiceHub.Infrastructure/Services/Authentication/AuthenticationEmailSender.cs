using InvoiceHub.Application.Abstractions.Services.Authentication;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using System.Net;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class AuthenticationEmailSender(IConfiguration configuration, ILogger<AuthenticationEmailSender> logger) : IAuthenticationEmailSender
{
    private const int DefaultTimeoutMilliseconds = 15_000;
    public Task SendOtpAsync(string email, string code, CancellationToken cancellationToken) =>
        // 1: Build the email subject + HTML body (code is HTML-encoded for safety).
        // 2: Delegate to SendAsync which handles SMTP.
        SendAsync(
            email,
            "Your InvoiceHub sign-in code",
            $"<p>Your verification code is <strong>{WebUtility.HtmlEncode(code)}</strong>.</p>" +
            "<p>It expires shortly. If you did not request it, you can ignore this email.</p>",
            cancellationToken);
    public Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken) =>
          // 1: Build the reset email body (URL is HTML-encoded).
          // 2: Delegate to SendAsync (same SMTP flow as OTP).
          SendAsync(
              email,
              "Reset your InvoiceHub password",
              $"<p>Use the link below to reset your password. This link expires in 30 minutes.</p>" +
              $"<p><a href=\"{WebUtility.HtmlEncode(resetUrl)}\">Reset password</a></p>",
              cancellationToken);
    private async Task SendAsync(string recipient, string subject, string html, CancellationToken ct)
    {
        // 1: Read SMTP config section.
        var section = configuration.GetSection("Email:Smtp");

        // 2: Read required values — throw if missing (fail fast).
        var host = section["Host"] ?? throw new InvalidOperationException("Email:Smtp:Host is required.");
        var from = section["From"] ?? throw new InvalidOperationException("Email:Smtp:From is required.");
        var password = section["Password"] ?? throw new InvalidOperationException("Email:Smtp:Password is required.");

        // 3: Validate the "from" address format.
        if (!MailboxAddress.TryParse(from, out var fromAddress))
            throw new InvalidOperationException("Email:Smtp:From is not a valid email address.");

        // 4: Validate the recipient address format.
        if (!MailboxAddress.TryParse(recipient, out var toAddress))
            throw new ArgumentException("Recipient email address is not valid.", nameof(recipient));

        // 5: Build the MIME message (subject + HTML body).
        var message = new MimeMessage
        {
            Subject = subject,
            Body = new BodyBuilder { HtmlBody = html }.ToMessageBody()
        };
        message.From.Add(fromAddress);
        message.To.Add(toAddress);

        // 6: Read port (default 587) and username (default = from address).
        var port = int.TryParse(section["Port"], out var p) ? p : 587;
        var userName = section["Username"] ?? from;

        // 7: Create the SMTP client with a 15-second timeout.
        using var smtp = new SmtpClient { Timeout = DefaultTimeoutMilliseconds };

        try
        {
            // 8: Accept any TLS certificate (dev convenience — should be tightened in prod).
            smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

            // 9: Connect using STARTTLS (upgrade to encrypted).
            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls, ct);

            // 10: Authenticate with username + password.
            await smtp.AuthenticateAsync(userName, password, ct);

            // 11: Send the message.
            await smtp.SendAsync(message, ct);

            // 12: Disconnect cleanly (true = send QUIT).
            await smtp.DisconnectAsync(true, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // 13: Log the failure and rethrow so the caller can handle it.
            logger.LogError(ex, "Authentication email delivery failed for {Recipient} via {Host}:{Port}", recipient, host, port);
            throw;
        }
    }
}