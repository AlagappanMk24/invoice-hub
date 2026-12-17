//using InvoiceHub.Application.Features.Invoices.Commands.ApplyInvoiceLateFee;
//using InvoiceHub.Application.Features.Invoices.Commands.CreateInvoice;
//using InvoiceHub.Application.Features.Invoices.Commands.DeleteInvoiceDraft;
//using InvoiceHub.Application.Features.Invoices.Commands.DuplicateInvoice;
//using InvoiceHub.Application.Features.Invoices.Commands.MarkInvoiceViewed;
//using InvoiceHub.Application.Features.Invoices.Commands.SendInvoice;
//using InvoiceHub.Application.Features.Invoices.Commands.SendInvoicePaymentReminder;
//using InvoiceHub.Application.Features.Invoices.Commands.UpdateInvoiceDraft;
//using InvoiceHub.Application.Features.Invoices.Commands.VoidInvoice;
//using InvoiceHub.Application.Features.Invoices.Models;
//using InvoiceHub.Application.Features.Invoices.Queries.CalculateInvoiceTotals;
//using InvoiceHub.Application.Features.Invoices.Queries.ExportInvoicesCsv;
//using InvoiceHub.Application.Features.Invoices.Queries.GetInvoice;
//using InvoiceHub.Application.Features.Invoices.Queries.GetInvoiceMetrics;
//using InvoiceHub.Application.Features.Invoices.Queries.GetInvoices;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;
//using InvoiceHub.API.Helpers;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/invoices")]
//public sealed class InvoicesController(ISender sender) : ControllerBase
//{
//    [HttpPost("drafts")]
//    [HttpPost]
//    public async Task<ActionResult<InvoiceListItem>> Create(CreateInvoiceRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreateInvoiceCommand(request), token);
//        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
//    }

//    [HttpPut("{id:guid}/draft")]
//    [HttpPut("{id:guid}")]
//    public async Task<ActionResult<InvoiceListItem>> UpdateDraft(Guid id, UpdateInvoiceDraftRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateInvoiceDraftCommand(id, request), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost("{id:guid}/send")]
//    public async Task<ActionResult<InvoiceListItem>> Send(Guid id, SendInvoiceRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new SendInvoiceCommand(id, request.RecipientEmail), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost("{id:guid}/view")]
//    public async Task<ActionResult<InvoiceListItem>> MarkViewed(Guid id, CancellationToken token) =>
//        (await sender.Send(new MarkInvoiceViewedCommand(id), token)) is { } result ? Ok(result) : NotFound();

//    [HttpPost("{id:guid}/void")]
//    public async Task<ActionResult<InvoiceListItem>> Void(Guid id, CancellationToken token) =>
//        (await sender.Send(new VoidInvoiceCommand(id), token)) is { } result ? Ok(result) : NotFound();

//    [HttpPost("{id:guid}/duplicate")]
//    public async Task<ActionResult<InvoiceListItem>> Duplicate(Guid id, DuplicateInvoiceRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new DuplicateInvoiceCommand(id, request.NewInvoiceNumber), token);
//        return result is null ? NotFound() : CreatedAtAction(nameof(Get), new { id = result.Id }, result);
//    }

//    [HttpPost("{id:guid}/late-fee")]
//    public async Task<ActionResult<InvoiceListItem>> ApplyLateFee(Guid id, LateFeeRequest request, CancellationToken token) =>
//        (await sender.Send(new ApplyInvoiceLateFeeCommand(id, request.Rate), token)) is { } result ? Ok(result) : NotFound();

//    [HttpPost("{id:guid}/reminders")]
//    public async Task<ActionResult<InvoiceListItem>> SendReminder(Guid id, CancellationToken token) =>
//        (await sender.Send(new SendInvoicePaymentReminderCommand(id), token)) is { } result ? Ok(result) : NotFound();

//    [HttpGet("totals")]
//    public Task<IReadOnlyList<InvoiceCalculation>> CalculateTotals([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new CalculateInvoiceTotalsQuery(search), token);

//    [HttpGet("dashboard/metrics")]
//    public Task<InvoiceMetrics> DashboardMetrics(CancellationToken token) => sender.Send(new GetInvoiceMetricsQuery(), token);

//    [HttpGet("export.csv")]
//    public async Task<IActionResult> ExportCsv([FromQuery] string? search, CancellationToken token) =>
//        File(System.Text.Encoding.UTF8.GetBytes(await sender.Send(new ExportInvoicesCsvQuery(search), token)), "text/csv", "invoices.csv");

//    [HttpGet]
//    public Task<IReadOnlyList<InvoiceListItem>> List([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new GetInvoicesQuery(search), token);

//    [HttpGet("{id:guid}")]
//    public async Task<ActionResult<InvoiceDetail>> Get(Guid id, CancellationToken token)
//    {
//        var invoice = await sender.Send(new GetInvoiceQuery(id), token);
//        return invoice is null ? NotFound() : Ok(invoice);
//    }

//    [HttpDelete("{id:guid}")]
//    public async Task<IActionResult> DeleteDraft(Guid id, CancellationToken token) =>
//        await sender.Send(new DeleteInvoiceDraftCommand(id), token) ? NoContent() : NotFound();
//}