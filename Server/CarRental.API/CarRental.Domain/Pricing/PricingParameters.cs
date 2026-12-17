using CarRental.Domain.Common;

namespace CarRental.Domain.Pricing;

/// <summary>
/// The two variable parameters of the price formulas. They differ per customer
/// (rental company) and are supplied from configuration, not hard-coded.
/// </summary>
public sealed record PricingParameters
{
    public decimal BaseDailyRate { get; }
    public decimal BaseKmPrice { get; }

    public PricingParameters(decimal baseDailyRate, decimal baseKmPrice)
    {
        if (baseDailyRate < 0)
            throw new DomainException("Base daily rate cannot be negative.");
        if (baseKmPrice < 0)
            throw new DomainException("Base km price cannot be negative.");

        BaseDailyRate = baseDailyRate;
        BaseKmPrice = baseKmPrice;
    }
}
