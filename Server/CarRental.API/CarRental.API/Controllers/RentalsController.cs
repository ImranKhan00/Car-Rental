using CarRental.API.Contracts;
using CarRental.Application.Rentals;
using CarRental.Application.Rentals.GetRental;
using CarRental.Application.Rentals.RegisterCarDelivery;
using CarRental.Application.Rentals.RegisterCarReturn;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/rentals")]
[Produces("application/json")]
public sealed class RentalsController : ControllerBase
{
    /// <summary>Registration of car delivery (car handed out to a customer).</summary>
    [HttpPost("deliveries")]
    [ProducesResponseType<RentalDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RentalDto>> RegisterDelivery(
        [FromBody] RegisterCarDeliveryRequest request,
        [FromServices] IRegisterCarDeliveryUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new RegisterCarDeliveryCommand(
            request.BookingNumber,
            request.RegistrationNumber,
            request.CustomerId,
            request.Category!.Value,
            request.DeliveredAt!.Value,
            request.OdometerKm!.Value);

        var result = await useCase.ExecuteAsync(command, cancellationToken);

        return CreatedAtAction(nameof(GetByBookingNumber), new { bookingNumber = result.BookingNumber }, result);
    }

    /// <summary>Registration of returned car. Calculates and returns the rental price.</summary>
    [HttpPost("{bookingNumber}/return")]
    [ProducesResponseType<RentalDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RentalDto>> RegisterReturn(
        [FromRoute] string bookingNumber,
        [FromBody] RegisterCarReturnRequest request,
        [FromServices] IRegisterCarReturnUseCase useCase,
        CancellationToken cancellationToken)
    {
        var command = new RegisterCarReturnCommand(
            bookingNumber,
            request.ReturnedAt!.Value,
            request.OdometerKm!.Value);

        return Ok(await useCase.ExecuteAsync(command, cancellationToken));
    }

    [HttpGet("{bookingNumber}")]
    [ProducesResponseType<RentalDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RentalDto>> GetByBookingNumber(
        [FromRoute] string bookingNumber,
        [FromServices] IGetRentalQuery query,
        CancellationToken cancellationToken) =>
        Ok(await query.ExecuteAsync(bookingNumber, cancellationToken));
}
