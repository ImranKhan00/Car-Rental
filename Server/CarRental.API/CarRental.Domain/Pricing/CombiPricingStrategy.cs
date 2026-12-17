using CarRental.Domain.Rentals;

namespace CarRental.Domain.Pricing;

/// <summary>Price = baseDailyRate * numberOfDays * 1.3 + baseKmPrice * numberOfKm</summary>
public sealed class CombiPricingStrategy : IPricingStrategy
{
    private const decimal DailyRateFactor = 1.3m;

    public CarCategory Category => CarCategory.Combi;

    public decimal Calculate(RentalUsage usage, PricingParameters parameters) =>
        parameters.BaseDailyRate * usage.NumberOfDays * DailyRateFactor
        + parameters.BaseKmPrice * usage.NumberOfKm;
}
