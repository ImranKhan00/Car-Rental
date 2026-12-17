using CarRental.Domain.Rentals;

namespace CarRental.Domain.Pricing;

/// <summary>Price = baseDailyRate * numberOfDays * 1.5 + baseKmPrice * numberOfKm * 1.5</summary>
public sealed class TruckPricingStrategy : IPricingStrategy
{
    private const decimal DailyRateFactor = 1.5m;
    private const decimal KmPriceFactor = 1.5m;

    public CarCategory Category => CarCategory.Truck;

    public decimal Calculate(RentalUsage usage, PricingParameters parameters) =>
        parameters.BaseDailyRate * usage.NumberOfDays * DailyRateFactor
        + parameters.BaseKmPrice * usage.NumberOfKm * KmPriceFactor;
}
