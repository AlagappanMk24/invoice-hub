using System.Threading.Channels;
using InvoiceHub.Application.Abstractions.Services.Authentication;

namespace InvoiceHub.Infrastructure.Services.Authentication;

public sealed class AuthenticationEmailQueue : IAuthenticationEmailQueue
{
    private readonly Channel<PasswordResetEmailMessage> channel = Channel.CreateBounded<PasswordResetEmailMessage>(new BoundedChannelOptions(1000)
    {
        FullMode = BoundedChannelFullMode.Wait,
        SingleReader = true,
        SingleWriter = false,
    });

    public bool TryQueuePasswordReset(string email, string resetUrl) =>
        // 1: Try to write a new message into the bounded channel.
        //         Returns TRUE if written, FALSE if the queue is full (1000 items).
        //         Non-blocking — the HTTP request never waits.
        channel.Writer.TryWrite(new PasswordResetEmailMessage(email, resetUrl));

    public IAsyncEnumerable<PasswordResetEmailMessage> ReadAllAsync(CancellationToken cancellationToken) =>
        // 1: Expose the channel reader as an IAsyncEnumerable.
        // 2: The background worker awaits items one at a time.
        // 3: When the worker calls emailSender.SendPasswordResetAsync, the SMTP call happens off the request thread.
        channel.Reader.ReadAllAsync(cancellationToken);
}