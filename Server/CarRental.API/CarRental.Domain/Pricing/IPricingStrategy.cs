using CarRental.Domain.Rentals;

namespace CarRental.Domain.Pricing;

/// <summary>
/// Strategy pattern: one implementation per car category.
/// New categories are added by adding a new strategy, without touching existing ones.
/// </summary>
public interface IPricingStrategy
{
    CarCategory Category { get; }

    decimal Calculate(RentalUsage usage, PricingParameters parameters);
}
