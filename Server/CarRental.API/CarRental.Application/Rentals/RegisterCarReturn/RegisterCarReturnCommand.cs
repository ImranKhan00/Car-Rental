namespace CarRental.Application.Rentals.RegisterCarReturn;

public sealed record RegisterCarReturnCommand(
    string BookingNumber,
    DateTimeOffset ReturnedAt,
    int OdometerKm);
