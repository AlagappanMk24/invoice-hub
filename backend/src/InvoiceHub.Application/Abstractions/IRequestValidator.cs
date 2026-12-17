namespace InvoiceHub.Application.Abstractions
{
    public interface IRequestValidator<in TRequest>
    {
        Task<IReadOnlyList<string>> ValidateAsync(TRequest request, CancellationToken cancellationToken = default);
    }
}