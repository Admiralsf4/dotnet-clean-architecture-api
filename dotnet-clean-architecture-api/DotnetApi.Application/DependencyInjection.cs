using Microsoft.Extensions.DependencyInjection;

namespace DotnetApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
    {
        // Register Orchestrators for dependency injection


        return services;
    }
}