using Microsoft.AspNetCore.SignalR;

namespace InvoiceHub.Infrastructure.Realtime;

public sealed class InvoiceHubHub : Hub
{
    public Task JoinGroup(string group) => Groups.AddToGroupAsync(Context.ConnectionId, group);
    public Task LeaveGroup(string group) => Groups.RemoveFromGroupAsync(Context.ConnectionId, group);
}
