using CarRental.Application.Abstractions;
using CarRental.Infrastructure.Persistence;
using CarRental.Infrastructure.Pricing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PricingOptions>()
            .Bind(configuration.GetSection(PricingOptions.SectionName))
            .Validate(o => o.BaseDailyRate >= 0 && o.BaseKmPrice >= 0,
                "Pricing:BaseDailyRate and Pricing:BaseKmPrice must be non-negative.")
            .ValidateOnStart();

        services.AddSingleton<IPricingParametersProvider, ConfigurationPricingParametersProvider>();

        // Singleton because the in-memory store must outlive a single request.
        services.AddSingleton<IRentalRepository, InMemoryRentalRepository>();

        return services;
    }
}
