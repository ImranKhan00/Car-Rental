using CarRental.Domain.Pricing;

namespace CarRental.Application.Abstractions;

/// <summary>
/// Supplies the current baseDailyRate / baseKmPrice (e.g. from configuration or a database).
/// </summary>
public interface IPricingParametersProvider
{
    Task<PricingParameters> GetCurrentAsync(CancellationToken cancellationToken = default);
}
