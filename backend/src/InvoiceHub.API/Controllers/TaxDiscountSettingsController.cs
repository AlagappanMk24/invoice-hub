//using InvoiceHub.Application.Common;
//using InvoiceHub.API.Helpers;
//using InvoiceHub.Application.Features.TaxDiscountSettings.Commands;
//using InvoiceHub.Application.Features.TaxDiscountSettings.Queries;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//namespace InvoiceHub.API.Controllers;

//[ApiController]
//[Route("api/v1")]
//public sealed class TaxDiscountSettingsController(ISender sender) : ApiControllerBase
//{
//    [HttpGet("settings/tax-discount/configuration")]
//    public Task<WorkflowQueryResult> GetConfiguration(CancellationToken token) => sender.Send(new GetTaxDiscountConfigurationQuery(), token);

//    [HttpPatch("settings/tax-discount/modes")]
//    public async Task<ActionResult<FeatureRecordDto>> UpdateModes(WorkflowDataRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateTaxDiscountModesCommand(request.Data), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPatch("tax-rates/{id}/default")]
//    public async Task<ActionResult<FeatureRecordDto>> SetDefaultRate(string id, CancellationToken token)
//    {
//        var result = await sender.Send(new SetDefaultTaxRateCommand(id), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPatch("discount-rules/{id}/status")]
//    public async Task<ActionResult<FeatureRecordDto>> ToggleDiscountRule(string id, WorkflowDataRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new ToggleDiscountRuleStatusCommand(id, request.Data), token);
//        return result is null ? NotFound() : Ok(result);
//    }
//    [HttpGet("settings/tax-discount")]
//    public async Task<ActionResult<FeatureRecordDto>> GetSettings(CancellationToken token)
//    {
//        var result = await sender.Send(new GetTaxDiscountSettingsQuery(), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPut("settings/tax-discount")]
//    public async Task<ActionResult<FeatureRecordDto>> UpdateSettings(RecordRequest request, CancellationToken token)
//    {
//        return Ok(await sender.Send(new UpdateTaxDiscountSettingsCommand(ToInput(request)), token));
//    }

//    [HttpGet("tax-rates")]
//    public Task<IReadOnlyList<FeatureRecordDto>> ListRates([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new ListTaxRatesQuery(search), token);

//    [HttpPost("tax-rates")]
//    public async Task<ActionResult<FeatureRecordDto>> CreateRate(RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreateTaxRateCommand(ToInput(request)), token);
//        return Created($"/api/v1/tax-rates/{result.Id}", result);
//    }

//    [HttpPut("tax-rates/{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> UpdateRate(string id, RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateTaxRateCommand(id, ToInput(request)), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpPatch("tax-rates/{id}/enabled")]
//    public async Task<ActionResult<FeatureRecordDto>> ToggleTaxRate(string id, [FromQuery] bool enabled, CancellationToken token)
//    {
//        var result = await sender.Send(new ToggleTaxRateCommand(id, enabled), token);
//        return result is null ? NotFound() : Ok(result);
//    }

//    [HttpGet("discount-rules")]
//    public Task<IReadOnlyList<FeatureRecordDto>> ListDiscountRules([FromQuery] string? search, CancellationToken token) =>
//        sender.Send(new ListDiscountRulesQuery(search), token);

//    [HttpPost("discount-rules")]
//    public async Task<ActionResult<FeatureRecordDto>> CreateDiscountRule(RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new CreateDiscountRuleCommand(ToInput(request)), token);
//        return Created($"/api/v1/discount-rules/{result.Id}", result);
//    }

//    [HttpPut("discount-rules/{id}")]
//    public async Task<ActionResult<FeatureRecordDto>> UpdateDiscountRule(string id, RecordRequest request, CancellationToken token)
//    {
//        var result = await sender.Send(new UpdateDiscountRuleCommand(id, ToInput(request)), token);
//        return result is null ? NotFound() : Ok(result);
//    }
//}