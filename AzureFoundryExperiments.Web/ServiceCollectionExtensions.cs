using AzureFoundryExperiments.Web.Options;
using AzureFoundryExperiments.Web.Services;

namespace AzureFoundryExperiments.Web;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddOpenApi();
        services.AddOptionsType<AiOptions>(configuration, AiOptions.Position);
        services.AddServices();

        return services;
    }

    private static void AddOptionsType<TOptions>(
        this IServiceCollection services,
        IConfiguration configuration,
        string configurationPosition
    ) where TOptions : class
    {
        services.AddOptions<TOptions>().Bind(configuration.GetSection(configurationPosition));
    }

    private static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IAiChatService, AiChatService>();
    }
}