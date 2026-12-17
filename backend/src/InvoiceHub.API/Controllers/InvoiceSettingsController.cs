//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.InvoiceSettings.Commands;
//using InvoiceHub.Application.Features.InvoiceSettings.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/settings/invoice")]
//public sealed class InvoiceSettingsController(ISender sender) : ApiControllerBase
//{
//    [HttpGet("preview-next-number")]
//    public Task<WorkflowQueryResult> PreviewNextNumber(CancellationToken token) => sender.Send(new PreviewNextInvoiceNumberQuery(), token);
//    [HttpGet]
//    public async Task<ActionResult<FeatureRecordDto>> Get(CancellationToken token)
//    {
//        var result = await sender.Send(new GetInvoiceSettingsQuery(), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPut]
//    public async Task<ActionResult<FeatureRecordDto>> Update(RecordRequest request, CancellationToken token)
//    {
//        return Ok(await sender.Send(new UpdateInvoiceSettingsCommand(ToInput(request)), token));
//    }
//}