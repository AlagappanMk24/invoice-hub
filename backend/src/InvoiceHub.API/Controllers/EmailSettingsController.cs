//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.EmailSettings.Commands;
//using InvoiceHub.Application.Features.EmailSettings.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/settings/email")]
//public sealed class EmailSettingsController(ISender sender) : ApiControllerBase
//{
//    [HttpPost("test-smtp")]
//    public Task<bool> TestSmtp(CancellationToken token) => sender.Send(new TestSmtpConnectionCommand(), token);

//    [HttpPut("templates/{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> UpdateTemplate(string id, WorkflowDataRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateEmailTemplateCommand(id, request.Data), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPost("templates/{id}/preview")]
//    public Task<WorkflowQueryResult> PreviewTemplate(string id, WorkflowDataRequest request, CancellationToken token) => sender.Send(new PreviewEmailTemplateQuery(id, request.Data), token);
//    [HttpGet]
//    public async Task<ActionResult<FeatureRecordDto>> Get(CancellationToken token)
//    {
//        var result = await sender.Send(new GetEmailSettingsQuery(), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPut]
//    public async Task<ActionResult<FeatureRecordDto>> Update(RecordRequest request, CancellationToken token)
//    {
//        return Ok(await sender.Send(new UpdateEmailSettingsCommand(ToInput(request)), token));
//    }
//}
