//using InvoiceHub.Application.Common;
//using InvoiceHub.Application.Features.AuditLogs.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/audit-logs")]
//public sealed class AuditLogsController(ISender sender) : ControllerBase
//{
//    [HttpGet("export.csv")]
//    public async Task<IActionResult> ExportCsv([FromQuery] string? search, CancellationToken token)
//    {
//        var result = await sender.Send(new ExportAuditLogsCsvQuery(search), token);
//        return File(System.Text.Encoding.UTF8.GetBytes(result.Csv ?? string.Empty), "text/csv", "audit-logs.csv");
//    }

//    [HttpGet]
//    public Task<IReadOnlyList<FeatureRecordDto>> List([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new ListAuditLogsQuery(search), token);

//    [HttpGet("{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> Get(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new GetAuditLogQuery(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }
//}