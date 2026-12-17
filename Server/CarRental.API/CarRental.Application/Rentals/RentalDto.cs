using CarRental.Domain.Rentals;

namespace CarRental.Application.Rentals;

public sealed record RentalDto(
    string BookingNumber,
    string RegistrationNumber,
    string CustomerId,
    CarCategory Category,
    DateTimeOffset DeliveredAt,
    int DeliveryOdometerKm,
    DateTimeOffset? ReturnedAt,
    int? ReturnOdometerKm,
    int? NumberOfDays,
    int? NumberOfKm,
    decimal? Price,
    bool IsReturned)
{
    public static RentalDto FromDomain(Rental rental)
    {
        RentalUsage? usage = rental is { ReturnedAt: { } returnedAt, ReturnOdometerKm: { } returnKm }
            ? RentalUsage.From(rental.DeliveredAt, returnedAt, rental.DeliveryOdometerKm, returnKm)
            : null;

        return new RentalDto(
            rental.BookingNumber,
            rental.RegistrationNumber,
            rental.CustomerId,
            rental.Category,
            rental.DeliveredAt,
            rental.DeliveryOdometerKm,
            rental.ReturnedAt,
            rental.ReturnOdometerKm,
            usage?.NumberOfDays,
            usage?.NumberOfKm,
            rental.Price,
            rental.IsReturned);
    }
}
