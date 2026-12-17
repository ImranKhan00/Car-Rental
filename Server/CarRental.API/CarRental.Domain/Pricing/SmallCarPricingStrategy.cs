using CarRental.Domain.Rentals;

namespace CarRental.Domain.Pricing;

/// <summary>Price = baseDailyRate * numberOfDays</summary>
public sealed class SmallCarPricingStrategy : IPricingStrategy
{
    public CarCategory Category => CarCategory.SmallCar;

    public decimal Calculate(RentalUsage usage, PricingParameters parameters) =>
        parameters.BaseDailyRate * usage.NumberOfDays;
}
