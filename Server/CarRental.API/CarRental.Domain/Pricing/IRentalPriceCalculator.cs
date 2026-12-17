using CarRental.Domain.Rentals;

namespace CarRental.Domain.Pricing;

public interface IRentalPriceCalculator
{
    decimal Calculate(CarCategory category, RentalUsage usage, PricingParameters parameters);
}
