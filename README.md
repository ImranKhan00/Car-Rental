# Car Rental

This system registers car deliveries and returns, and calculates the rental price from the car
category.

| Folder | What it contains | Details |
|---|---|---|
| [`Server/CarRental.API`](Server/CarRental.API) | ASP.NET Core 9 Web API built with Clean Architecture. Swagger UI and xUnit tests are included. | [Server README](Server/CarRental.API/README.md): architecture, pricing rules, assumptions |
| [`Client`](Client) | Angular 22 app that calls the API, with Vitest tests. | [Client README](Client/README.md): folder structure, dev proxy |

## Quick start

```bash
# 1. API: http://localhost:5105 (Swagger UI at /swagger)
cd Server/CarRental.API
dotnet run --project CarRental.API

# 2. Client: http://localhost:4200
cd Client
npm install
npm start
```

## Tests

```bash
cd Server/CarRental.API && dotnet test   # 53 tests
cd Client && npm test                    # 13 tests
```
