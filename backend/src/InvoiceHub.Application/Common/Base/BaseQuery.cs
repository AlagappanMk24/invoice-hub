using InvoiceHub.Application.Common.Models;
using System.Text.Json.Serialization;

namespace InvoiceHub.Application.Common.Base;

/// <summary>
/// Abstract base class for all queries
/// </summary>
/// <typeparam name="TResponse">The response type</typeparam>
public abstract record BaseQuery<TResponse> : IBaseRequest<TResponse>
{
    [JsonIgnore]
    public OperationContext Context { get; set; } = null!;
}