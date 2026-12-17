using InvoiceHub.Application.Abstractions;
using InvoiceHub.Application.Common.Behaviours;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace InvoiceHub.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        var validatorTypes = assembly
            .GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false });

        foreach (var validatorType in validatorTypes)
        {
            var validatorInterfaces = validatorType
                .GetInterfaces()
                .Where(contract =>
                    contract.IsGenericType &&
                    contract.GetGenericTypeDefinition() == typeof(IRequestValidator<>));

            foreach (var validatorInterface in validatorInterfaces)
            {
                services.AddScoped(validatorInterface, validatorType);
            }
        }

        return services;
    }
}