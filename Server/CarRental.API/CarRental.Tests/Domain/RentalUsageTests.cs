using CarRental.Domain.Rentals;

namespace CarRental.Tests.Domain;

public class RentalUsageTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(1, 1)]              // 1 minute  -> 1 day (minimum)
    [InlineData(60 * 24, 1)]        // exactly 24h -> 1 day
    [InlineData(60 * 24 + 1, 2)]    // 24h 1min -> 2 days (each started day counts)
    [InlineData(60 * 71, 3)]        // 71h -> 3 days
    [InlineData(60 * 72, 3)]        // 72h -> 3 days
    public void Every_started_24h_period_counts_as_a_day(int minutes, int expectedDays)
    {
        var usage = RentalUsage.From(Start, Start.AddMinutes(minutes), 1000, 1000);

        Assert.Equal(expectedDays, usage.NumberOfDays);
    }

    [Fact]
    public void Driven_km_is_the_odometer_difference()
    {
        var usage = RentalUsage.From(Start, Start.AddDays(1), 12_000, 12_350);

        Assert.Equal(350, usage.NumberOfKm);
    }

    [Fact]
    public void Day_count_is_independent_of_time_zone_offset()
    {
        var delivered = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(1));
        var returned = new DateTimeOffset(2026, 12, 2, 9, 0, 0, TimeSpan.Zero); // = 10:00 +01:00 -> 24h

        Assert.Equal(1, RentalUsage.From(delivered, returned, 0, 0).NumberOfDays);
    }
}
