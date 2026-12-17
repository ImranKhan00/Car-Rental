using CarRental.Domain.Common;
using CarRental.Domain.Rentals;

namespace CarRental.Domain.Pricing;

/// <summary>
/// Picks the pricing strategy that matches the car category.
/// </summary>
public sealed class RentalPriceCalculator : IRentalPriceCalculator
{
    private readonly IReadOnlyDictionary<CarCategory, IPricingStrategy> _strategies;

    public RentalPriceCalculator(IEnumerable<IPricingStrategy> strategies)
    {
        ArgumentNullException.ThrowIfNull(strategies);

        var byCategory = new Dictionary<CarCategory, IPricingStrategy>();
        foreach (var strategy in strategies)
        {
            if (!byCategory.TryAdd(strategy.Category, strategy))
                throw new InvalidOperationException(
                    $"More than one pricing strategy is registered for category '{strategy.Category}'.");
        }

        _strategies = byCategory;
    }

    public decimal Calculate(CarCategory category, RentalUsage usage, PricingParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(usage);
        ArgumentNullException.ThrowIfNull(parameters);

        if (!_strategies.TryGetValue(category, out var strategy))
            throw new DomainException($"No pricing strategy is defined for car category '{category}'.");

        return strategy.Calculate(usage, parameters);
    }
}
