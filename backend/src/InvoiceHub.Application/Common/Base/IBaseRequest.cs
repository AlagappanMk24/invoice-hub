using InvoiceHub.Application.Common.Models;
using InvoiceHub.Application.Common.Results;
using MediatR;

namespace InvoiceHub.Application.Common.Base;

/// <summary>
/// Base interface for all application requests (Commands & Queries)
/// </summary>
public interface IBaseRequest<TResponse> : IRequest<OperationResult<TResponse>>
{
    OperationContext Context { get; set; }
}