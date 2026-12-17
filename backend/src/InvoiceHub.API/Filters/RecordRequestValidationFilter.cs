using InvoiceHub.API.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace InvoiceHub.API.Filters;

public sealed class RecordRequestValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var request = context.ActionArguments.Values
            .OfType<RecordRequest>()
            .FirstOrDefault();

        // Only validate actions that actually receive a RecordRequest argument.
        if (request is null || request.Data.ValueKind == JsonValueKind.Object)
        {
            return;
        }

        var problem = new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            ["data"] = ["Data must be a JSON object."]
        });

        context.Result = new BadRequestObjectResult(problem);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}