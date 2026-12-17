using System.ComponentModel.DataAnnotations;
using CarRental.Domain.Rentals;

namespace CarRental.API.Contracts;

public sealed class RegisterCarDeliveryRequest
{
    [Required, StringLength(50)]
    public string BookingNumber { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string RegistrationNumber { get; init; } = string.Empty;

    /// <summary>Customer's personal identification number or equivalent.</summary>
    [Required, StringLength(50)]
    public string CustomerId { get; init; } = string.Empty;

    [Required, EnumDataType(typeof(CarCategory))]
    public CarCategory? Category { get; init; }

    [Required]
    public DateTimeOffset? DeliveredAt { get; init; }

    [Required, Range(0, int.MaxValue)]
    public int? OdometerKm { get; init; }
}
