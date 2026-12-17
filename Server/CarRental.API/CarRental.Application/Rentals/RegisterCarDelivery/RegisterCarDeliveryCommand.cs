using CarRental.Domain.Rentals;

namespace CarRental.Application.Rentals.RegisterCarDelivery;

public sealed record RegisterCarDeliveryCommand(
    string BookingNumber,
    string RegistrationNumber,
    string CustomerId,
    CarCategory Category,
    DateTimeOffset DeliveredAt,
    int OdometerKm);
