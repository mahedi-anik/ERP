using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Base.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddValidators<T>(this IServiceCollection services)
    {
        services.AddFluentValidationClientsideAdapters().AddValidatorsFromAssemblyContaining<T>();
        return services;
    }

    public static IServiceCollection AddHelpers<I, T>(this IServiceCollection services, bool singleton = false)
    {
        AddServiceFromAssemblyWithKeyword<I, T>(services, "Helper", singleton);
        return services;
    }

    public static IServiceCollection AddServices<I, T>(this IServiceCollection services, bool singleton = false)
    {
        AddServiceFromAssemblyWithKeyword<I, T>(services, "Service", singleton);
        return services;
    }

    public static IServiceCollection AddProviders<I, T>(this IServiceCollection services, bool singleton = false)
    {
        AddServiceFromAssemblyWithKeyword<I, T>(services, "Provider", singleton);
        return services;
    }

    public static IServiceCollection AddRepositories<I, T>(this IServiceCollection services, bool singleton = false)
    {
        AddServiceFromAssemblyWithKeyword<I, T>(services, "Repository", singleton);
        return services;
    }

    private static void AddServiceFromAssemblyWithKeyword<I, T>(IServiceCollection services, string keyword, bool singleton)
    {
        Type interfaceAssembly = typeof(I);
        var foundServices = Assembly.GetAssembly(typeof(T))?.GetTypes().Where(type => !type.IsInterface && type.Name.EndsWith(keyword));

        if (foundServices is not null)
        {
            foreach (var service in foundServices)
            {
                //var implementedInterface = service.GetTypeInfo().ImplementedInterfaces.FirstOrDefault(x => x.Namespace == interfaceAssembly.Namespace);
                Type servicetype = service.GetTypeInfo();

                Type[]? implementedInterfaces = default;

                Type[]? baseInterfacesType = servicetype?.BaseType?.GetInterfaces();
                if (baseInterfacesType is not null && baseInterfacesType.Any())
                {
                    implementedInterfaces = servicetype?.GetInterfaces().Except(baseInterfacesType).ToArray();
                }
                else
                {
                    implementedInterfaces = servicetype?.GetInterfaces().ToArray();
                }

                Type? implementedInterface = implementedInterfaces?.FirstOrDefault();

                if (implementedInterface is not null)
                {
                    if (singleton)
                        services.AddSingleton(implementedInterface, service);
                    else
                        services.AddScoped(implementedInterface, service);
                }
            }
        }
    }
}
