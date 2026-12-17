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

    public bool TryQueuePasswordReset(string email, string resetUrl) => channel.Writer.TryWrite(new PasswordResetEmailMessage(email, resetUrl));

    public IAsyncEnumerable<PasswordResetEmailMessage> ReadAllAsync(CancellationToken cancellationToken) => channel.Reader.ReadAllAsync(cancellationToken);
}