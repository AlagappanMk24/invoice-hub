//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.Payments.Queries;
//using InvoiceHub.Application.Features.Payments.Commands;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/payments")]
//public sealed class PaymentsController(ISender sender) : ApiControllerBase
//{
//    [HttpPost("{id}/refund")]
//    public async Task<ActionResult<FeatureRecordDto>> Refund(string id, WorkflowDataRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new RefundPaymentCommand(id, request.Data), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpGet("export.csv")]
//    public async Task<IActionResult> ExportCsv([FromQuery] string? search, CancellationToken token)
//    {
//        var result = await sender.Send(new ExportPaymentsCsvQuery(search), token);
//        return File(System.Text.Encoding.UTF8.GetBytes(result.Csv ?? string.Empty), "text/csv", "payments.csv");
//    }
//    [HttpPost("for-invoice/{invoiceId:guid}")]
//    public async Task<ActionResult<FeatureRecordDto>> RecordPayment(Guid invoiceId, PaymentRecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new RecordInvoicePaymentCommand(invoiceId, request.Amount, request.Method, request.PaidAt), token);
//        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
//    }

//    [HttpGet]
//    public Task<IReadOnlyList<FeatureRecordDto>> List([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new ListPaymentsQuery(search), token);

//    [HttpGet("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Get(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new GetPaymentQuery(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost]
//    public async Task<ActionResult<FeatureRecordDto>> Create(RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreatePaymentCommand(ToInput(request)), token);
//        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
//    }

//    [HttpPut("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Update(string id, RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdatePaymentCommand(id, ToInput(request)), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(string id, CancellationToken token) =>
//        await sender.Send(new DeletePaymentCommand(id), token) ? NoContent() : NotFound();
//}
