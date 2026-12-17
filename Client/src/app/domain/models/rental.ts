import { CarCategory } from './car-category';

/** Mirrors CarRental.Application.Rentals.RentalDto. Dates are ISO-8601 strings. */
export interface Rental {
  readonly bookingNumber: string;
  readonly registrationNumber: string;
  readonly customerId: string;
  readonly category: CarCategory;
  readonly deliveredAt: string;
  readonly deliveryOdometerKm: number;
  readonly returnedAt: string | null;
  readonly returnOdometerKm: number | null;
  readonly numberOfDays: number | null;
  readonly numberOfKm: number | null;
  readonly price: number | null;
  readonly isReturned: boolean;
}

/** Body of POST /api/rentals/deliveries (use case: Registration of car delivery). */
export interface RegisterDeliveryRequest {
  readonly bookingNumber: string;
  readonly registrationNumber: string;
  readonly customerId: string;
  readonly category: CarCategory;
  readonly deliveredAt: string;
  readonly odometerKm: number;
}

/** Body of POST /api/rentals/{bookingNumber}/return (use case: Registration of returned car). */
export interface RegisterReturnRequest {
  readonly returnedAt: string;
  readonly odometerKm: number;
}
