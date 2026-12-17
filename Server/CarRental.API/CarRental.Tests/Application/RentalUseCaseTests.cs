using CarRental.Application.Abstractions;
using CarRental.Application.Common.Exceptions;
using CarRental.Application.Rentals.GetRental;
using CarRental.Application.Rentals.RegisterCarDelivery;
using CarRental.Application.Rentals.RegisterCarReturn;
using CarRental.Domain.Common;
using CarRental.Domain.Pricing;
using CarRental.Domain.Rentals;
using CarRental.Infrastructure.Persistence;

namespace CarRental.Tests.Application;

public class RentalUseCaseTests
{
    private sealed class FixedPricing(PricingParameters parameters) : IPricingParametersProvider
    {
        public Task<PricingParameters> GetCurrentAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(parameters);
    }

    private readonly InMemoryRentalRepository _repository = new();
    private readonly RegisterCarDeliveryUseCase _delivery;
    private readonly RegisterCarReturnUseCase _return;
    private readonly GetRentalQuery _get;

    public RentalUseCaseTests()
    {
        _delivery = new RegisterCarDeliveryUseCase(_repository);
        _return = new RegisterCarReturnUseCase(
            _repository, TestData.CreateCalculator(), new FixedPricing(new PricingParameters(500m, 2m)));
        _get = new GetRentalQuery(_repository);
    }

    private static RegisterCarDeliveryCommand Delivery(string booking = "BK-1", CarCategory category = CarCategory.Truck) =>
        new(booking, "ABC123", "19900101-1234", category, TestData.Delivered, 12_000);

    [Fact]
    public async Task Delivery_is_stored_and_can_be_read_back()
    {
        var created = await _delivery.ExecuteAsync(Delivery());

        var fetched = await _get.ExecuteAsync("BK-1");

        Assert.Equal(created, fetched);
        Assert.False(fetched.IsReturned);
        Assert.Null(fetched.Price);
    }

    [Fact]
    public async Task Booking_number_must_be_unique()
    {
        await _delivery.ExecuteAsync(Delivery("BK-1"));

        await Assert.ThrowsAsync<ConflictException>(() => _delivery.ExecuteAsync(Delivery("bk-1")));
    }

    [Fact]
    public async Task Invalid_delivery_is_not_stored()
    {
        var command = Delivery() with { OdometerKm = -5 };

        await Assert.ThrowsAsync<DomainException>(() => _delivery.ExecuteAsync(command));
        Assert.False(await _repository.ExistsAsync("BK-1"));
    }

    [Fact]
    public async Task Return_calculates_price_with_configured_parameters()
    {
        await _delivery.ExecuteAsync(Delivery(category: CarCategory.Truck));

        var result = await _return.ExecuteAsync(new RegisterCarReturnCommand("BK-1", TestData.Delivered.AddHours(71), 12_350));

        Assert.True(result.IsReturned);
        Assert.Equal(3, result.NumberOfDays);
        Assert.Equal(350, result.NumberOfKm);
        Assert.Equal(3300m, result.Price);
        Assert.Equal(3300m, (await _get.ExecuteAsync("BK-1")).Price);
    }

    [Fact]
    public async Task Return_for_unknown_booking_throws_not_found()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _return.ExecuteAsync(new RegisterCarReturnCommand("NOPE", TestData.Delivered.AddDays(1), 12_100)));
    }

    [Fact]
    public async Task Second_return_is_rejected()
    {
        await _delivery.ExecuteAsync(Delivery());
        await _return.ExecuteAsync(new RegisterCarReturnCommand("BK-1", TestData.Delivered.AddDays(1), 12_100));

        await Assert.ThrowsAsync<DomainException>(() =>
            _return.ExecuteAsync(new RegisterCarReturnCommand("BK-1", TestData.Delivered.AddDays(2), 12_200)));
    }
}
