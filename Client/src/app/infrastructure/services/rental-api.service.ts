import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RegisterDeliveryRequest, RegisterReturnRequest, Rental } from '../../domain/models/rental';
import { API_BASE_URL } from '../config/api.config';

/**
 * HTTP adapter for CarRental.API's RentalsController.
 * Errors are emitted as ApiError (see apiErrorInterceptor).
 */
@Injectable({ providedIn: 'root' })
export class RentalApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${inject(API_BASE_URL)}/api/rentals`;

  registerDelivery(request: RegisterDeliveryRequest): Observable<Rental> {
    return this.http.post<Rental>(`${this.baseUrl}/deliveries`, request);
  }

  registerReturn(bookingNumber: string, request: RegisterReturnRequest): Observable<Rental> {
    return this.http.post<Rental>(`${this.bookingUrl(bookingNumber)}/return`, request);
  }

  getByBookingNumber(bookingNumber: string): Observable<Rental> {
    return this.http.get<Rental>(this.bookingUrl(bookingNumber));
  }

  private bookingUrl(bookingNumber: string): string {
    return `${this.baseUrl}/${encodeURIComponent(bookingNumber.trim())}`;
  }
}
