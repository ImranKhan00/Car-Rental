using System.ComponentModel.DataAnnotations;

namespace CarRental.API.Contracts;

public sealed class RegisterCarReturnRequest
{
    [Required]
    public DateTimeOffset? ReturnedAt { get; init; }

    [Required, Range(0, int.MaxValue)]
    public int? OdometerKm { get; init; }
}
