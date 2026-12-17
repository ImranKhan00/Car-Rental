using System.Reflection;

namespace CarRental.Tests;

/// <summary>
/// Guards the Clean Architecture dependency rule: dependencies only point inwards.
/// </summary>
public class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(CarRental.Domain.Rentals.Rental).Assembly;
    private static readonly Assembly Application = typeof(CarRental.Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(CarRental.Infrastructure.DependencyInjection).Assembly;

    private static IEnumerable<string> ReferencedCarRentalAssemblies(Assembly assembly) =>
        assembly.GetReferencedAssemblies()
            .Select(a => a.Name!)
            .Where(n => n.StartsWith("CarRental.", StringComparison.Ordinal));

    [Fact]
    public void Domain_depends_on_nothing() =>
        Assert.Empty(ReferencedCarRentalAssemblies(Domain));

    [Fact]
    public void Application_depends_only_on_Domain() =>
        Assert.Equal(["CarRental.Domain"], ReferencedCarRentalAssemblies(Application));

    [Fact]
    public void Infrastructure_does_not_depend_on_Api() =>
        Assert.DoesNotContain("CarRental.API", ReferencedCarRentalAssemblies(Infrastructure));
}
