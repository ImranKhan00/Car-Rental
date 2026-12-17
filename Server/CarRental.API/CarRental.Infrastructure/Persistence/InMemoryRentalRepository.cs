using System.Collections.Concurrent;
using CarRental.Application.Abstractions;
using CarRental.Application.Common.Exceptions;
using CarRental.Domain.Rentals;

namespace CarRental.Infrastructure.Persistence;

/// <summary>
/// Thread-safe in-memory store. Swap for an EF Core / Dapper / document-DB implementation
/// of <see cref="IRentalRepository"/> per customer without changing any other layer.
/// Booking numbers are compared case-insensitively.
/// </summary>
public sealed class InMemoryRentalRepository : IRentalRepository
{
    private readonly ConcurrentDictionary<string, Rental> _rentals = new(StringComparer.OrdinalIgnoreCase);

    public Task<Rental?> GetByBookingNumberAsync(string bookingNumber, CancellationToken cancellationToken = default) =>
        Task.FromResult(_rentals.GetValueOrDefault(bookingNumber));

    public Task<bool> ExistsAsync(string bookingNumber, CancellationToken cancellationToken = default) =>
        Task.FromResult(_rentals.ContainsKey(bookingNumber));

    public Task AddAsync(Rental rental, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rental);

        if (!_rentals.TryAdd(rental.BookingNumber, rental))
            throw new ConflictException($"A rental with booking number '{rental.BookingNumber}' already exists.");

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Rental rental, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rental);
        _rentals[rental.BookingNumber] = rental;
        return Task.CompletedTask;
    }
}
