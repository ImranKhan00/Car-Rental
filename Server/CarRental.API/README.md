# Car Rental – Server

ASP.NET Core (.NET 9) Web API built with **Clean Architecture**. Dependencies point inwards only;
`ArchitectureTests` enforce this rule.

```
CarRental.API            → Presentation: controllers, request contracts, ProblemDetails error mapping, composition root
CarRental.Infrastructure → Adapters: in-memory repository, pricing parameters from appsettings.json
CarRental.Application    → Use cases + ports (IRentalRepository, IPricingParametersProvider)
CarRental.Domain         → Rental aggregate, RentalUsage, pricing strategies (no dependencies)
CarRental.Tests          → Domain, use-case, HTTP integration and architecture tests (xUnit)
```

## Use cases

| Use case | Endpoint |
|---|---|
| Registration of car delivery | `POST /api/rentals/deliveries` |
| Registration of returned car (calculates price) | `POST /api/rentals/{bookingNumber}/return` |
| Look up a rental | `GET /api/rentals/{bookingNumber}` |

Example requests are in `CarRental.API/CarRental.API.http`.

Errors are returned as ProblemDetails: `400` for invalid input, `404` for an unknown booking,
`409` for a duplicate booking number, `422` for a broken business rule.

## Pricing

| Category | Formula |
|---|---|
| SmallCar | `baseDailyRate * days` |
| Combi | `baseDailyRate * days * 1.3 + baseKmPrice * km` |
| Truck | `baseDailyRate * days * 1.5 + baseKmPrice * km * 1.5` |

`baseDailyRate` and `baseKmPrice` are set in the `Pricing` section of `appsettings.json` and are
reloaded without a restart. Each category is an `IPricingStrategy`. To add a new category:
1. Add a value to `CarCategory`.
2. Add a strategy class.
3. Register it in `Application/DependencyInjection.cs`.

## Supporting other customers

The specification says customers store data in different ways and use different user interfaces.
The design handles this as follows:
- **Storage:** implement `IRentalRepository` (for example with EF Core or a document database) and
  register it in `AddInfrastructure`. No other layer changes.
- **User interface:** any UI, such as a web app, a desktop app or another API, can call the
  Application use cases directly.

## Assumptions

1. **Number of days:** every started 24-hour period counts as one full day, with a minimum of one
   day. For example, 24h is 1 day and 24h 1min is 2 days. Time zone offsets are respected.
2. **Number of km:** the return odometer reading minus the delivery odometer reading.
3. A return must be later than the delivery, and its odometer reading cannot be lower than the
   reading at delivery.
4. A rental can be returned only once. Booking numbers are unique and not case-sensitive.
5. The pricing parameters that apply are those in effect **when the car is returned**. The price is
   then stored on the rental.
6. Prices are calculated exactly with `decimal` and are not rounded. Currency is outside the scope.
7. "Estate car" in the specification is the same as the "Combi" formula.
8. Storage is in-memory, so data is lost on restart. This is deliberate: storage is customer-specific.

## Run

```
dotnet run --project CarRental.API   # Swagger UI: http://localhost:5105/swagger
dotnet test
```
