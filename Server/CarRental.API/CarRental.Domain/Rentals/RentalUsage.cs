using CarRental.Domain.Common;

namespace CarRental.Domain.Rentals;

/// <summary>
/// How much a car was used during a rental: the inputs of every pricing formula.
/// </summary>
public sealed record RentalUsage
{
    public int NumberOfDays { get; }
    public int NumberOfKm { get; }

    public RentalUsage(int numberOfDays, int numberOfKm)
    {
        if (numberOfDays < 1)
            throw new DomainException("A rental lasts at least one day.");
        if (numberOfKm < 0)
            throw new DomainException("Driven distance cannot be negative.");

        NumberOfDays = numberOfDays;
        NumberOfKm = numberOfKm;
    }

    /// <summary>
    /// Assumption: every started 24-hour period counts as a full day, with a minimum of one day.
    /// (E.g. 24h = 1 day, 24h 1min = 2 days.)
    /// </summary>
    public static RentalUsage From(
        DateTimeOffset deliveredAt,
        DateTimeOffset returnedAt,
        int deliveryOdometerKm,
        int returnOdometerKm)
    {
        var duration = returnedAt - deliveredAt;
        var days = Math.Max(1, (int)Math.Ceiling(duration.TotalDays));
        return new RentalUsage(days, returnOdometerKm - deliveryOdometerKm);
    }
}
