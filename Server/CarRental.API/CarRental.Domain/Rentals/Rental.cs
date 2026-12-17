using CarRental.Domain.Common;
using CarRental.Domain.Pricing;

namespace CarRental.Domain.Rentals;

/// <summary>
/// Aggregate root for a single car rental, uniquely identified by its booking number.
/// A rental is created when the car is delivered (handed out) to the customer and
/// completed when the car is returned, at which point the price is calculated.
/// </summary>
public sealed class Rental
{
    public string BookingNumber { get; }
    public string RegistrationNumber { get; }
    public string CustomerId { get; }
    public CarCategory Category { get; }
    public DateTimeOffset DeliveredAt { get; }
    public int DeliveryOdometerKm { get; }

    public DateTimeOffset? ReturnedAt { get; private set; }
    public int? ReturnOdometerKm { get; private set; }
    public decimal? Price { get; private set; }

    public bool IsReturned => ReturnedAt.HasValue;

    private Rental(
        string bookingNumber,
        string registrationNumber,
        string customerId,
        CarCategory category,
        DateTimeOffset deliveredAt,
        int deliveryOdometerKm)
    {
        BookingNumber = bookingNumber;
        RegistrationNumber = registrationNumber;
        CustomerId = customerId;
        Category = category;
        DeliveredAt = deliveredAt;
        DeliveryOdometerKm = deliveryOdometerKm;
    }

    /// <summary>Use case "Registration of car delivery".</summary>
    public static Rental RegisterDelivery(
        string bookingNumber,
        string registrationNumber,
        string customerId,
        CarCategory category,
        DateTimeOffset deliveredAt,
        int odometerKm)
    {
        if (string.IsNullOrWhiteSpace(bookingNumber))
            throw new DomainException("Booking number is required.");
        if (string.IsNullOrWhiteSpace(registrationNumber))
            throw new DomainException("Registration number is required.");
        if (string.IsNullOrWhiteSpace(customerId))
            throw new DomainException("Customer identification number is required.");
        if (!Enum.IsDefined(category))
            throw new DomainException($"Unknown car category '{category}'.");
        if (odometerKm < 0)
            throw new DomainException("Odometer reading cannot be negative.");

        return new Rental(
            bookingNumber.Trim(),
            registrationNumber.Trim().ToUpperInvariant(),
            customerId.Trim(),
            category,
            deliveredAt,
            odometerKm);
    }

    /// <summary>
    /// Use case "Registration of returned car". Records the return and calculates the price.
    /// </summary>
    public decimal RegisterReturn(
        DateTimeOffset returnedAt,
        int odometerKm,
        IRentalPriceCalculator priceCalculator,
        PricingParameters pricingParameters)
    {
        ArgumentNullException.ThrowIfNull(priceCalculator);
        ArgumentNullException.ThrowIfNull(pricingParameters);

        if (IsReturned)
            throw new DomainException($"Rental '{BookingNumber}' has already been returned.");
        if (returnedAt <= DeliveredAt)
            throw new DomainException("Return time must be after the delivery time.");
        if (odometerKm < DeliveryOdometerKm)
            throw new DomainException(
                $"Return odometer reading ({odometerKm} km) cannot be lower than the delivery reading ({DeliveryOdometerKm} km).");

        var usage = RentalUsage.From(DeliveredAt, returnedAt, DeliveryOdometerKm, odometerKm);
        var price = priceCalculator.Calculate(Category, usage, pricingParameters);

        ReturnedAt = returnedAt;
        ReturnOdometerKm = odometerKm;
        Price = price;

        return price;
    }
}
