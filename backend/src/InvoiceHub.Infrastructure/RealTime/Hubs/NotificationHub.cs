using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace InvoiceHub.Infrastructure.RealTime.Hubs
{
    //[Authorize(Policy = "Customer")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class NotificationHub(ILogger<NotificationHub> logger) : Hub
    {
        private readonly ILogger<NotificationHub> _logger = logger;
        public override async Task OnConnectedAsync()
        {
            try
            {
                var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userEmail = Context.User?.FindFirst(ClaimTypes.Email)?.Value;
                var customerId = Context.User?.FindFirst("customerId")?.Value;
                var roles = Context.User?.FindAll(ClaimTypes.Role)?.Select(r => r.Value).ToList() ?? new List<string>();

                _logger.LogInformation("SignalR Connection: UserId={UserId}, Email={UserEmail}, CustomerId={CustomerId}, Roles={Roles}, ConnectionId={ConnectionId}",
              userId, userEmail, customerId, string.Join(", ", roles), Context.ConnectionId);

                // Add to customer-specific group
                if (!string.IsNullOrEmpty(customerId) && int.TryParse(customerId, out var parsedCustomerId))
                {
                    _logger.LogInformation("Client connected to NotificationHub with ConnectionId {ConnectionId} and CustomerId {CustomerId}", Context.ConnectionId, customerId);
                    await Groups.AddToGroupAsync(Context.ConnectionId, parsedCustomerId.ToString());

                    // Also add to a general "customers" group for broadcast messages
                    //await Groups.AddToGroupAsync(Context.ConnectionId, "customers");
                }
                // Add to admin group if user has admin role
                if (roles.Contains("Admin") || roles.Contains("SuperAdmin"))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
                    _logger.LogInformation("Added to admin group");
                }

                // Add to general users group
                await Groups.AddToGroupAsync(Context.ConnectionId, "all_users");

                await base.OnConnectedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnConnectedAsync for ConnectionId {ConnectionId}", Context.ConnectionId);
            }
            //await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            try
            {
                var customerId = Context.User?.FindFirst("customerId")?.Value;
                if (!string.IsNullOrEmpty(customerId) && int.TryParse(customerId, out var parsedCustomerId))
                {
                    _logger.LogInformation("Client disconnected from NotificationHub with ConnectionId {ConnectionId} and CustomerId {CustomerId}", Context.ConnectionId, customerId);
                    await Groups.RemoveFromGroupAsync(Context.ConnectionId, parsedCustomerId.ToString());
                    await Groups.RemoveFromGroupAsync(Context.ConnectionId, "customers");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnDisconnectedAsync for ConnectionId {ConnectionId}", Context.ConnectionId);
            }
            await base.OnDisconnectedAsync(exception);
        }

        // Method for clients to test connection
        public async Task Ping()
        {
            await Clients.Caller.SendAsync("Pong", new
            {
                Message = "Pong from server!",
                Timestamp = DateTime.UtcNow,
                UserId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            });
        }
    }
}