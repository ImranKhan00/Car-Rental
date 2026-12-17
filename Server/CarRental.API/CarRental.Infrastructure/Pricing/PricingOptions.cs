namespace CarRental.Infrastructure.Pricing;

/// <summary>Bound from the "Pricing" section of appsettings.json.</summary>
public sealed class PricingOptions
{
    public const string SectionName = "Pricing";

    public decimal BaseDailyRate { get; set; }
    public decimal BaseKmPrice { get; set; }
}
