using CarRental.Application.Abstractions;
using CarRental.Application.Common.Exceptions;
using CarRental.Domain.Pricing;

namespace CarRental.Application.Rentals.RegisterCarReturn;

/// <summary>
/// Use case: the customer returns the car; the system records it and calculates the price.
/// </summary>
public sealed class RegisterCarReturnUseCase(
    IRentalRepository repository,
    IRentalPriceCalculator priceCalculator,
    IPricingParametersProvider pricingParametersProvider) : IRegisterCarReturnUseCase
{
    public async Task<RentalDto> ExecuteAsync(
        RegisterCarReturnCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var bookingNumber = command.BookingNumber?.Trim() ?? string.Empty;
        var rental = await repository.GetByBookingNumberAsync(bookingNumber, cancellationToken)
                     ?? throw new NotFoundException($"No rental found with booking number '{bookingNumber}'.");

        var pricingParameters = await pricingParametersProvider.GetCurrentAsync(cancellationToken);

        rental.RegisterReturn(command.ReturnedAt, command.OdometerKm, priceCalculator, pricingParameters);

        await repository.UpdateAsync(rental, cancellationToken);

        return RentalDto.FromDomain(rental);
    }
}
