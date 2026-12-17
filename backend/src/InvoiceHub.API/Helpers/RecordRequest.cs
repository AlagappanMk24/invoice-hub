using System.Text.Json;

namespace InvoiceHub.API.Helpers
{
    public sealed record RecordRequest(JsonElement Data);
}