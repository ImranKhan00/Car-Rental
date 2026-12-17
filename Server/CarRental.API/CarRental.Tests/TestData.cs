using CarRental.Domain.Pricing;
using CarRental.Domain.Rentals;

namespace CarRental.Tests;

internal static class TestData
{
    public static readonly DateTimeOffset Delivered = new(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(1));

    public static IRentalPriceCalculator CreateCalculator() =>
        new RentalPriceCalculator([
            new SmallCarPricingStrategy(),
            new CombiPricingStrategy(),
            new TruckPricingStrategy()
        ]);

    public static Rental DeliveredRental(CarCategory category = CarCategory.SmallCar, string bookingNumber = "BK-1") =>
        Rental.RegisterDelivery(bookingNumber, "ABC123", "19900101-1234", category, Delivered, 12_000);
}
