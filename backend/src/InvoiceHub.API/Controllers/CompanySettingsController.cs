//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.CompanySettings.Commands;
//using InvoiceHub.Application.Features.CompanySettings.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1/settings/company")]
//public sealed class CompanySettingsController(ISender sender) : ApiControllerBase
//{
//    [HttpGet]
//    public async Task<ActionResult<FeatureRecordDto>> Get(CancellationToken token)
//    {
//        var result = await sender.Send(new GetCompanySettingsQuery(), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPut]
//    public async Task<ActionResult<FeatureRecordDto>> Update(RecordRequest request, CancellationToken token)
//    {
//        return Ok(await sender.Send(new UpdateCompanySettingsCommand(ToInput(request)), token));
//    }
//}