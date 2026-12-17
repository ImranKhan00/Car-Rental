using CarRental.Application.Abstractions;
using CarRental.Application.Common.Exceptions;

namespace CarRental.Application.Rentals.GetRental;

public sealed class GetRentalQuery(IRentalRepository repository) : IGetRentalQuery
{
    public async Task<RentalDto> ExecuteAsync(string bookingNumber, CancellationToken cancellationToken = default)
    {
        var key = bookingNumber?.Trim() ?? string.Empty;
        var rental = await repository.GetByBookingNumberAsync(key, cancellationToken)
                     ?? throw new NotFoundException($"No rental found with booking number '{key}'.");

        return RentalDto.FromDomain(rental);
    }
}
