using Microsoft.Extensions.DependencyInjection;

namespace DotnetApi.Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedDependencies(this IServiceCollection services)
    {
        // Register singleton helper services like the datetime service
        
        return services;
    }
}