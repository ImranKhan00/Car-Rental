using CarRental.Domain.Common;
using CarRental.Domain.Pricing;
using CarRental.Domain.Rentals;

namespace CarRental.Tests.Domain;

public class RentalTests
{
    private static readonly PricingParameters Parameters = new(500m, 2m);
    private readonly IRentalPriceCalculator _calculator = TestData.CreateCalculator();

    [Fact]
    public void RegisterDelivery_records_all_information()
    {
        var rental = Rental.RegisterDelivery(" BK-1 ", "abc123", "19900101-1234", CarCategory.Combi, TestData.Delivered, 12_000);

        Assert.Equal("BK-1", rental.BookingNumber);
        Assert.Equal("ABC123", rental.RegistrationNumber);
        Assert.Equal("19900101-1234", rental.CustomerId);
        Assert.Equal(CarCategory.Combi, rental.Category);
        Assert.Equal(TestData.Delivered, rental.DeliveredAt);
        Assert.Equal(12_000, rental.DeliveryOdometerKm);
        Assert.False(rental.IsReturned);
        Assert.Null(rental.Price);
    }

    [Theory]
    [InlineData("", "ABC123", "cust")]
    [InlineData("BK-1", " ", "cust")]
    [InlineData("BK-1", "ABC123", "")]
    public void RegisterDelivery_requires_identifiers(string booking, string registration, string customer)
    {
        Assert.Throws<DomainException>(() =>
            Rental.RegisterDelivery(booking, registration, customer, CarCategory.SmallCar, TestData.Delivered, 0));
    }

    [Fact]
    public void RegisterDelivery_rejects_negative_odometer()
    {
        Assert.Throws<DomainException>(() =>
            Rental.RegisterDelivery("BK-1", "ABC123", "cust", CarCategory.SmallCar, TestData.Delivered, -1));
    }

    [Fact]
    public void RegisterDelivery_rejects_unknown_category()
    {
        Assert.Throws<DomainException>(() =>
            Rental.RegisterDelivery("BK-1", "ABC123", "cust", (CarCategory)99, TestData.Delivered, 0));
    }

    [Theory]
    [InlineData(CarCategory.SmallCar, 1500)]
    [InlineData(CarCategory.Combi, 2650)]
    [InlineData(CarCategory.Truck, 3300)]
    public void RegisterReturn_records_return_and_calculates_price(CarCategory category, decimal expected)
    {
        var rental = TestData.DeliveredRental(category);   // 12 000 km at delivery

        var price = rental.RegisterReturn(TestData.Delivered.AddHours(71), 12_350, _calculator, Parameters);

        Assert.Equal(expected, price);
        Assert.Equal(expected, rental.Price);
        Assert.True(rental.IsReturned);
        Assert.Equal(12_350, rental.ReturnOdometerKm);
        Assert.Equal(TestData.Delivered.AddHours(71), rental.ReturnedAt);
    }

    [Fact]
    public void RegisterReturn_cannot_be_done_twice()
    {
        var rental = TestData.DeliveredRental();
        rental.RegisterReturn(TestData.Delivered.AddDays(1), 12_100, _calculator, Parameters);

        Assert.Throws<DomainException>(() =>
            rental.RegisterReturn(TestData.Delivered.AddDays(2), 12_200, _calculator, Parameters));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-60)]
    public void RegisterReturn_must_be_after_delivery(int minutesAfterDelivery)
    {
        var rental = TestData.DeliveredRental();

        Assert.Throws<DomainException>(() =>
            rental.RegisterReturn(TestData.Delivered.AddMinutes(minutesAfterDelivery), 12_100, _calculator, Parameters));
        Assert.False(rental.IsReturned);
    }

    [Fact]
    public void RegisterReturn_odometer_cannot_be_lower_than_at_delivery()
    {
        var rental = TestData.DeliveredRental();

        Assert.Throws<DomainException>(() =>
            rental.RegisterReturn(TestData.Delivered.AddDays(1), 11_999, _calculator, Parameters));
        Assert.False(rental.IsReturned);
    }
}
