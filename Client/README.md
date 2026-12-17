# Car Rental – Client

An Angular 22 app for the CarRental.API backend. It uses standalone components, signals and
lazy-loaded routes.

## Folder structure

The folders follow the same layers as the backend:

```
src/app/
├─ domain/models/            → like CarRental.Domain: Rental, CarCategory, request types
├─ infrastructure/           → like CarRental.Infrastructure: everything that talks to the API
│  ├─ config/                  API_BASE_URL injection token
│  ├─ http/                    ApiError (from ProblemDetails) and the error interceptor
│  └─ services/                RentalApiService, the HTTP adapter for RentalsController
├─ features/rentals/         → like CarRental.API: one page per use case
│  ├─ pages/
│  │  ├─ register-delivery/    POST /api/rentals/deliveries
│  │  ├─ register-return/      POST /api/rentals/{bookingNumber}/return  (shows the price)
│  │  └─ rental-details/       GET  /api/rentals/{bookingNumber}
│  ├─ components/rental-summary/
│  └─ rentals.routes.ts
├─ shared/                   → reusable UI (error-alert) and utilities (dates, form errors)
└─ layout/header/            → the app's navigation bar
```

Dependencies only point inwards:
- pages depend on services and models;
- services depend on models;
- models depend on nothing.

## Run

Start the backend first. In `Server/CarRental.API`, run:

```
dotnet run --project CarRental.API
```

Then start the client:

```
npm install
npm start        # http://localhost:4200
npm test         # Vitest unit tests
npm run build    # production build in dist/
```

While `ng serve` is running, `proxy.conf.json` forwards `/api/*` to `http://localhost:5105`.
Requests stay on the same origin, so no CORS setup is needed. Production builds call
`environment.ts` → `apiBaseUrl` directly. Change that value for your deployment.
