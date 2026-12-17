using CarRental.Domain.Common;
using CarRental.Domain.Pricing;
using CarRental.Domain.Rentals;

namespace CarRental.Tests.Domain;

public class PricingStrategyTests
{
    private static readonly PricingParameters Parameters = new(baseDailyRate: 500m, baseKmPrice: 2m);

    [Theory]
    [InlineData(1, 0, 500)]
    [InlineData(3, 350, 1500)]   // km do not affect small car price
    [InlineData(7, 1000, 3500)]
    public void SmallCar_price_is_daily_rate_times_days(int days, int km, decimal expected)
    {
        var price = new SmallCarPricingStrategy().Calculate(new RentalUsage(days, km), Parameters);

        Assert.Equal(expected, price);
    }

    [Theory]
    [InlineData(1, 0, 650)]      // 500*1*1.3
    [InlineData(3, 350, 2650)]   // 500*3*1.3 + 2*350
    [InlineData(2, 125, 1550)]   // 500*2*1.3 + 2*125
    public void Combi_price_is_daily_rate_times_days_times_1_3_plus_km_price_times_km(int days, int km, decimal expected)
    {
        var price = new CombiPricingStrategy().Calculate(new RentalUsage(days, km), Parameters);

        Assert.Equal(expected, price);
    }

    [Theory]
    [InlineData(1, 0, 750)]      // 500*1*1.5
    [InlineData(3, 350, 3300)]   // 500*3*1.5 + 2*350*1.5
    [InlineData(2, 125, 1875)]   // 500*2*1.5 + 2*125*1.5
    public void Truck_price_is_daily_rate_times_days_times_1_5_plus_km_price_times_km_times_1_5(int days, int km, decimal expected)
    {
        var price = new TruckPricingStrategy().Calculate(new RentalUsage(days, km), Parameters);

        Assert.Equal(expected, price);
    }

    [Fact]
    public void Formulas_use_the_supplied_parameters()
    {
        var parameters = new PricingParameters(baseDailyRate: 199.90m, baseKmPrice: 1.25m);
        var usage = new RentalUsage(2, 100);

        Assert.Equal(399.80m, new SmallCarPricingStrategy().Calculate(usage, parameters));
        Assert.Equal(644.74m, new CombiPricingStrategy().Calculate(usage, parameters));   // 519.74 + 125
        Assert.Equal(787.20m, new TruckPricingStrategy().Calculate(usage, parameters));   // 599.70 + 187.5
    }

    [Theory]
    [InlineData(CarCategory.SmallCar, 1500)]
    [InlineData(CarCategory.Combi, 2650)]
    [InlineData(CarCategory.Truck, 3300)]
    public void Calculator_selects_strategy_by_category(CarCategory category, decimal expected)
    {
        var calculator = TestData.CreateCalculator();

        Assert.Equal(expected, calculator.Calculate(category, new RentalUsage(3, 350), Parameters));
    }

    [Fact]
    public void Calculator_throws_when_category_has_no_strategy()
    {
        var calculator = new RentalPriceCalculator([new SmallCarPricingStrategy()]);

        Assert.Throws<DomainException>(() => calculator.Calculate(CarCategory.Truck, new RentalUsage(1, 0), Parameters));
    }

    [Fact]
    public void Calculator_rejects_duplicate_strategies_for_a_category()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new RentalPriceCalculator([new SmallCarPricingStrategy(), new SmallCarPricingStrategy()]));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -0.01)]
    public void Pricing_parameters_cannot_be_negative(decimal dailyRate, decimal kmPrice)
    {
        Assert.Throws<DomainException>(() => new PricingParameters(dailyRate, kmPrice));
    }
}
