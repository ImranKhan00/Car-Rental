using CarRental.Application.Abstractions;
using CarRental.Application.Common.Exceptions;
using CarRental.Domain.Rentals;

namespace CarRental.Application.Rentals.RegisterCarDelivery;

/// <summary>
/// Use case: the rental company hands out a car to a customer.
/// </summary>
public sealed class RegisterCarDeliveryUseCase(IRentalRepository repository) : IRegisterCarDeliveryUseCase
{
    public async Task<RentalDto> ExecuteAsync(
        RegisterCarDeliveryCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var rental = Rental.RegisterDelivery(
            command.BookingNumber,
            command.RegistrationNumber,
            command.CustomerId,
            command.Category,
            command.DeliveredAt,
            command.OdometerKm);

        if (await repository.ExistsAsync(rental.BookingNumber, cancellationToken))
            throw new ConflictException($"A rental with booking number '{rental.BookingNumber}' already exists.");

        await repository.AddAsync(rental, cancellationToken);

        return RentalDto.FromDomain(rental);
    }
}
