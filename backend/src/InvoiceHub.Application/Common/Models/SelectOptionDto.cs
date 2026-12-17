namespace InvoiceHub.Application.Common.Models;
public sealed record SelectOptionDto(string Value, string Label, bool Disabled = false);