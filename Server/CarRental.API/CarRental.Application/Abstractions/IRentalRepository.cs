using CarRental.Domain.Rentals;

namespace CarRental.Application.Abstractions;

/// <summary>
/// Persistence port. Each customer can plug in its own storage (SQL, document DB, files...)
/// by providing an implementation in the Infrastructure layer.
/// </summary>
public interface IRentalRepository
{
    Task<Rental?> GetByBookingNumberAsync(string bookingNumber, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string bookingNumber, CancellationToken cancellationToken = default);

    /// <exception cref="Common.Exceptions.ConflictException">A rental with the same booking number exists.</exception>
    Task AddAsync(Rental rental, CancellationToken cancellationToken = default);

    Task UpdateAsync(Rental rental, CancellationToken cancellationToken = default);
}
