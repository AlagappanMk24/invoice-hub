using InvoiceHub.Application.Abstractions.Services.Authentication;
using InvoiceHub.Application.Abstractions.Services.Authentication.Admin;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Infrastructure.Persistence.Context;
using InvoiceHub.Infrastructure.Seed;
using InvoiceHub.Infrastructure.Services.Authentication;
using InvoiceHub.Infrastructure.Services.Authentication.OAuth;
using InvoiceHub.Infrastructure.Services.Authentication.Security;
using InvoiceHub.Infrastructure.Services.Authentication.Sessions;
using InvoiceHub.Infrastructure.Services.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceHub.Infrastructure;

public static class InfrastructureServiceRegistration
{
    private const int OAuthClientTimeoutSeconds = 15;
    private const string ApplicationName = "InvoiceHub";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ApplicationName)
            ?? throw new InvalidOperationException($"ConnectionStrings:{ApplicationName} is required.");

        services.AddDbContext<InvoiceHubDbContext>(options =>
            options.UseSqlServer(connectionString));

        services
            .AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<InvoiceHubDbContext>()
            .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            };
        });

        ConfigureDataProtection(services, configuration);

        services.AddHttpClient("oauth", client =>
            client.Timeout = TimeSpan.FromSeconds(OAuthClientTimeoutSeconds));

        services.AddHttpContextAccessor();

        services.AddSingleton<IAuthenticationSecurity, AuthenticationSecurity>();
        services.AddSingleton<AuthenticationEmailQueue>();
        services.AddSingleton<IAuthenticationEmailQueue>(provider =>
            provider.GetRequiredService<AuthenticationEmailQueue>());

        services.AddScoped<IDbInitializer, DbInitializer>();

        services.AddScoped<OAuthProviderGateway>();
        services.AddScoped<IAuthenticationSessionFactory, AuthenticationSessionFactory>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IOtpVerificationService, OtpVerificationService>();
        services.AddScoped<IPasswordRecoveryService, PasswordRecoveryService>();
        services.AddScoped<IOAuthAuthenticationService, OAuthAuthenticationService>();
        services.AddScoped<IAuthenticationEmailSender, AuthenticationEmailSender>();
        services.AddScoped<IPermissionService, PermissionService>();

        services.AddHostedService<PasswordResetEmailWorker>();
        services.AddSignalR();

        return services;
    }

    private static void ConfigureDataProtection(
        IServiceCollection services,
        IConfiguration configuration)
    {
        var protectionBuilder = services
            .AddDataProtection()
            .SetApplicationName(ApplicationName);

        var keyRingPath = configuration["DataProtection:KeysPath"];
        if (!string.IsNullOrWhiteSpace(keyRingPath))
        {
            protectionBuilder.PersistKeysToFileSystem(new DirectoryInfo(keyRingPath));
        }
    }
}