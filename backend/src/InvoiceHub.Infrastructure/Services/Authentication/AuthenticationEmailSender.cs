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
        SendAsync(
            email,
            "Your InvoiceHub sign-in code",
            $"<p>Your verification code is <strong>{WebUtility.HtmlEncode(code)}</strong>.</p>" +
            "<p>It expires shortly. If you did not request it, you can ignore this email.</p>",
            cancellationToken);
    public Task SendPasswordResetAsync(string email, string resetUrl, CancellationToken cancellationToken) =>
          SendAsync(
              email,
              "Reset your InvoiceHub password",
              $"<p>Use the link below to reset your password. This link expires in 30 minutes.</p>" +
              $"<p><a href=\"{WebUtility.HtmlEncode(resetUrl)}\">Reset password</a></p>",
              cancellationToken);
    private async Task SendAsync(string recipient, string subject, string html, CancellationToken cancellationToken)
    {
        var section = configuration.GetSection("Email:Smtp");
        var host = section["Host"] ?? throw new InvalidOperationException("Email:Smtp:Host is required.");
        var from = section["From"] ?? throw new InvalidOperationException("Email:Smtp:From is required.");
        var password = section["Password"] ?? throw new InvalidOperationException("Email:Smtp:Password is required.");

        if (!MailboxAddress.TryParse(from, out var fromAddress))
            throw new InvalidOperationException("Email:Smtp:From is not a valid email address.");

        if (!MailboxAddress.TryParse(recipient, out var toAddress))
            throw new ArgumentException("Recipient email address is not valid.", nameof(recipient));

        var message = new MimeMessage
        {
            Subject = subject,
            Body = new BodyBuilder { HtmlBody = html }.ToMessageBody()
        };
        message.From.Add(fromAddress);
        message.To.Add(toAddress);

        var port = int.TryParse(section["Port"], out var p) ? p : 587;
        var userName = section["Username"] ?? from;

        using var smtp = new SmtpClient { Timeout = DefaultTimeoutMilliseconds };

        try
        {
            smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;

            await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls, cancellationToken);
            await smtp.AuthenticateAsync(userName, password, cancellationToken);
            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Authentication email delivery failed for {Recipient} via {Host}:{Port}", recipient, host, port);
            throw;
        }
    }
}