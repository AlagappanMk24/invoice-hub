using InvoiceHub.Application.Common.Events;

namespace InvoiceHub.Application.Common.Events
{
    /// <summary>
    /// Interface for invoice notification handlers (implemented in Infrastructure)
    /// </summary>
    public interface IInvoiceNotificationHandler
    {
        Task HandleInvoiceCreated(InvoiceCreatedEvent @event);
    }
}