namespace CarRental.Application.Rentals.RegisterCarDelivery;

public interface IRegisterCarDeliveryUseCase
{
    Task<RentalDto> ExecuteAsync(RegisterCarDeliveryCommand command, CancellationToken cancellationToken = default);
}
