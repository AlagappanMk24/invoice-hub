//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.RecurringInvoices.Commands;
//using InvoiceHub.Application.Features.RecurringInvoices.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/recurring-schedules")]
//public sealed class RecurringInvoicesController(ISender sender) : ApiControllerBase
//{
//    [HttpPost("schedules")]
//    public async Task<ActionResult<FeatureRecordDto>> CreateSchedule(RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreateRecurringScheduleCommand(request.Data), token);
//        return CreatedAtAction(nameof(Get), new { id = result!.Id }, result);
//    }

//    [HttpPatch("{id}/status")]
//    public async Task<ActionResult<FeatureRecordDto>> ToggleStatus(string id, WorkflowDataRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new ToggleRecurringScheduleStatusCommand(id, request.Data), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost("{id}/trigger")]
//    public async Task<ActionResult<FeatureRecordDto>> TriggerCycle(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new TriggerRecurringCycleCommand(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost("process-due")]
//    public Task<int> ProcessDue(CancellationToken token) => sender.Send(new ProcessDueRecurringSchedulesCommand(), token);
//    [HttpGet]
//    public Task<IReadOnlyList<FeatureRecordDto>> List([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new ListRecurringInvoicesQuery(search), token);

//    [HttpGet("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Get(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new GetRecurringInvoiceQuery(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost]
//    public async Task<ActionResult<FeatureRecordDto>> Create(RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreateRecurringInvoiceCommand(ToInput(request)), token);
//        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
//    }

//    [HttpPut("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Update(string id, RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateRecurringInvoiceCommand(id, ToInput(request)), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(string id, CancellationToken token) =>
//        await sender.Send(new DeleteRecurringInvoiceCommand(id), token) ? NoContent() : NotFound();
//}