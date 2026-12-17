//using InvoiceHub.Application.Common;
//using Microsoft.AspNetCore.SignalR;

//namespace InvoiceHub.Infrastructure.Realtime;

//public sealed class SignalRInvoiceHubNotifier(IHubContext<InvoiceHubHub> hub) : IInvoiceHubNotifier
//{
//    public Task PublishAsync(string feature, string action, Guid recordId, CancellationToken cancellationToken) =>
//        hub.Clients.All.SendAsync("featureChanged", new
//        {
//            feature,
//            action,
//            recordId,
//            timestamp = DateTime.UtcNow,
//        }, cancellationToken);
//}
