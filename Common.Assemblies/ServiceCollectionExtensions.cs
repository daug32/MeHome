using Microsoft.Extensions.DependencyInjection;

namespace Common.Assemblies;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddImplementations(
        this IServiceCollection services,
        Type interfaceType,
        IEnumerable<Type> implementations,
        ServiceLifetime lifetime = ServiceLifetime.Scoped )
    {
        foreach ( Type implementation in implementations )
        {
            services.Add(
                new ServiceDescriptor(
                    interfaceType,
                    implementation,
                    lifetime ) );
        }

        return services;
    }
    
    public static IServiceCollection AddSelfRegistrations(
        this IServiceCollection services,
        IEnumerable<Type> implementations,
        ServiceLifetime lifetime = ServiceLifetime.Scoped )
    {
        foreach ( Type implementation in implementations )
        {
            services.Add(
                new ServiceDescriptor(
                    implementation,
                    implementation,
                    lifetime ) );
        }

        return services;
    }
}