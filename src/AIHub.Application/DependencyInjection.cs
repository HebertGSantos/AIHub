using AIHub.Application.Interfaces;
using AIHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AIHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IModelProviderResolver, ModelProviderResolver>();
        return services;
    }
}
