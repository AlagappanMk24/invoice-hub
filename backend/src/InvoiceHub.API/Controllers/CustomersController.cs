//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.Customers.Commands;
//using InvoiceHub.Application.Features.Customers.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/customers")]
//public sealed class CustomersController(ISender sender) : ApiControllerBase
//{
//    [HttpGet("{id}/statement")]
//    public Task<WorkflowQueryResult> Statement(string id, CancellationToken token) => sender.Send(new GetCustomerAccountStatementQuery(id), token);

//    [HttpPost("{id}/recalculate-balances")]
//    public async Task<ActionResult<FeatureRecordDto>> RecalculateBalances(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new RecalculateCustomerBalancesCommand(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpGet("export.csv")]
//    public async Task<IActionResult> ExportCsv([FromQuery] string? search, CancellationToken token)
//    {
//        var result = await sender.Send(new ExportCustomersCsvQuery(search), token);
//        return File(System.Text.Encoding.UTF8.GetBytes(result.Csv ?? string.Empty), "text/csv", "customers.csv");
//    }
//    [HttpGet]
//    public Task<IReadOnlyList<FeatureRecordDto>> List([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new ListCustomersQuery(search), token);

//    [HttpGet("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Get(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new GetCustomerQuery(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost]
//    public async Task<ActionResult<FeatureRecordDto>> Create(RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreateCustomerCommand(ToInput(request)), token);
//        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
//    }

//    [HttpPut("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Update(string id, RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateCustomerCommand(id, ToInput(request)), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpDelete("{id}")]
//    public async Task<IActionResult> Delete(string id, CancellationToken token) =>
//        await sender.Send(new DeleteCustomerCommand(id), token) ? NoContent() : NotFound();
//}
