using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Sep2026_NL_DI.Domain.Features.LoyaltyFeature;

public static class LoyaltyServiceCollectionExtensions
{
    public static IServiceCollection AddLoyaltyFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ThirdPartyApiOptions>(configuration.GetSection(ThirdPartyApiOptions.SectionName));

        // IHttpClientFactory typed client (transient lifetime handled by the factory)
        services.AddHttpClient<ILoyaltyApiClient, LoyaltyApiClient>((sp, client) =>
        {
            var opt = configuration.GetSection(ThirdPartyApiOptions.SectionName).Get<ThirdPartyApiOptions>()
                      ?? new ThirdPartyApiOptions();

            if (string.IsNullOrWhiteSpace(opt.ApiKey))
            {
                throw new InvalidOperationException("Set ThirdPartyApi__ApiKey before using the loyalty API.");
            }

            // trailing slash so relative paths like "events/process" resolve under /api/v1/
            client.BaseAddress = new Uri(opt.ApiBaseUrl.TrimEnd('/') + "/");
            client.DefaultRequestHeaders.Add("x-system-id", opt.SystemId);
            client.DefaultRequestHeaders.Add("x-api-key", opt.ApiKey);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Scoped business service (same scope as AppDbContext)
        services.AddScoped<ILoyaltyService, LoyaltyService>();
        return services;
    }
}
