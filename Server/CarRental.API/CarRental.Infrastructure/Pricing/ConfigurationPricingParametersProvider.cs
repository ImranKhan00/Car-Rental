using CarRental.Application.Abstractions;
using CarRental.Domain.Pricing;
using Microsoft.Extensions.Options;

namespace CarRental.Infrastructure.Pricing;

/// <summary>
/// Reads pricing parameters from configuration. IOptionsMonitor picks up changes
/// to appsettings.json without restarting the service.
/// </summary>
public sealed class ConfigurationPricingParametersProvider(IOptionsMonitor<PricingOptions> options)
    : IPricingParametersProvider
{
    public Task<PricingParameters> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        var current = options.CurrentValue;
        return Task.FromResult(new PricingParameters(current.BaseDailyRate, current.BaseKmPrice));
    }
}
