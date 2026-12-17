using InvoiceHub.Application.Common.Models;

namespace InvoiceHub.Application.Abstractions.Services.Authentication
{
    public interface ICurrentUserService
    {
        OperationContext GetCurrentContext();
    }
}