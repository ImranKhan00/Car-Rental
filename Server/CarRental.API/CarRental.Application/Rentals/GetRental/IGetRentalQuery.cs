namespace CarRental.Application.Rentals.GetRental;

public interface IGetRentalQuery
{
    Task<RentalDto> ExecuteAsync(string bookingNumber, CancellationToken cancellationToken = default);
}
