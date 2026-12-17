namespace InvoiceHub.Infrastructure.Seed
{
    public interface IDbInitializer
    {
        Task InitializeAsync(CancellationToken cancellationToken);
    }
}