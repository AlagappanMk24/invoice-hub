using InvoiceHub.API.Authentication;
using InvoiceHub.API.Filters;
using InvoiceHub.API.GlobalExceptionHandlers;
using InvoiceHub.API.Helpers;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using System.Threading.RateLimiting;

namespace InvoiceHub.API;

public static class ApiServiceRegistration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddProblemDetails();

        services.AddExceptionHandler<ApiExceptionHandler>();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "InvoiceHub API",
                Version = "v1"
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "Opaque",
                In = ParameterLocation.Header,
                Description = "Enter your Bearer access token (without typing 'Bearer ')."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
        });

        services.AddControllers(options => options.Filters.Add<RecordRequestValidationFilter>());

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "Bearer";
            options.DefaultChallengeScheme = "Bearer";
            options.DefaultScheme = "Bearer";
        })
        .AddScheme<AuthenticationSchemeOptions, OpaqueBearerHandler>("Bearer", _ => { });

        services.AddAuthorization(
            options => options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().
            RequireAuthenticatedUser()
            .Build());

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0, AutoReplenishment = true }));
        });

        services.AddCors(options => options.AddPolicy("Angular", policy =>
            policy.WithOrigins(configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:4200"])
                .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

        services.AddScoped<IAuthCookieService, AuthCookieService>();

        return services;
    }
}