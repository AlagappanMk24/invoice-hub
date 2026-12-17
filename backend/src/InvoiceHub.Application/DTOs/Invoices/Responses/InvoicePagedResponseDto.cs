using InvoiceHub.Application.DTOs.Invoice.Response;

namespace InvoiceHub.Application.DTOs.Invoices.Responses
{
    public class InvoicePagedResponseDto
    {
        public List<InvoiceListDto> Items { get; set; } = [];

        public PaginationDto Pagination { get; set; } = new();

        public InvoiceStatsDto Stats { get; set; } = new();
    }
    public class PaginationDto
    {
        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }

        public bool HasPreviousPage { get; set; }

        public bool HasNextPage { get; set; }
    }
}