using Microsoft.Extensions.DependencyInjection;

namespace DotnetApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
    {
        // Register Providers for dependency injection
        
        
        // Register the DbContext for dependency injection
        
        
        // Register Repositories for dependency injection 
        
        
        return services;
    }
}