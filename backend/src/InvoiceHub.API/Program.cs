using InvoiceHub.API;
using InvoiceHub.API.Middlewares;
using InvoiceHub.Application;
using InvoiceHub.Infrastructure;
using InvoiceHub.Infrastructure.Realtime;
using InvoiceHub.Infrastructure.Seed;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "InvoiceHub API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseExceptionHandler();

app.UseCors("Angular");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<InvoiceHubHub>("/hubs/invoice-hub").RequireAuthorization();

await using (var scope = app.Services.CreateAsyncScope())
    await scope.ServiceProvider.GetRequiredService<IDbInitializer>()
        .InitializeAsync(app.Lifetime.ApplicationStopping);

app.Run();
