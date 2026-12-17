using CarRental.Application.Rentals.GetRental;
using CarRental.Application.Rentals.RegisterCarDelivery;
using CarRental.Application.Rentals.RegisterCarReturn;
using CarRental.Domain.Pricing;
using Microsoft.Extensions.DependencyInjection;

namespace CarRental.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Domain pricing: one strategy per car category (add new categories here).
        services.AddSingleton<IPricingStrategy, SmallCarPricingStrategy>();
        services.AddSingleton<IPricingStrategy, CombiPricingStrategy>();
        services.AddSingleton<IPricingStrategy, TruckPricingStrategy>();
        services.AddSingleton<IRentalPriceCalculator, RentalPriceCalculator>();

        // Use cases
        services.AddScoped<IRegisterCarDeliveryUseCase, RegisterCarDeliveryUseCase>();
        services.AddScoped<IRegisterCarReturnUseCase, RegisterCarReturnUseCase>();
        services.AddScoped<IGetRentalQuery, GetRentalQuery>();

        return services;
    }
}
