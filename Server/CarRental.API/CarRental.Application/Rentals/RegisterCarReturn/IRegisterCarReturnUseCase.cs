namespace CarRental.Application.Rentals.RegisterCarReturn;

public interface IRegisterCarReturnUseCase
{
    Task<RentalDto> ExecuteAsync(RegisterCarReturnCommand command, CancellationToken cancellationToken = default);
}
