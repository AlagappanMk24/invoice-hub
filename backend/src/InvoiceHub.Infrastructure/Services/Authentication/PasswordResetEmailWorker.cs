using InvoiceHub.Application.Abstractions.Services.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class PasswordResetEmailWorker(
    AuthenticationEmailQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<PasswordResetEmailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var message in queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var sender = scope.ServiceProvider.GetRequiredService<IAuthenticationEmailSender>();
                    await sender.SendPasswordResetAsync(message.Email, message.ResetUrl, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Password recovery email delivery failed");
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown while waiting for the next queued email.
        }
    }
}
