namespace CarRental.Domain.Rentals;

/// <summary>
/// The category of a rented car. Each category has its own pricing formula,
/// implemented by an <see cref="Pricing.IPricingStrategy"/>.
/// To add a category: add a value here and register a matching strategy.
/// </summary>
public enum CarCategory
{
    SmallCar = 1,
    Combi = 2,
    Truck = 3
}
