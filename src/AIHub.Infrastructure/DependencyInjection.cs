using AIHub.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AIHubOptions>(
            configuration.GetSection(AIHubOptions.SectionName));

        // Named HttpClients prepared for future providers.
        // Concrete providers (OpenAI, Gemini, Claude, Ollama) will register here
        // as IModelProvider without requiring controller changes.
        services.AddHttpClient("OpenAI");
        services.AddHttpClient("Gemini");
        services.AddHttpClient("Claude");
        services.AddHttpClient("Ollama");

        return services;
    }
}
