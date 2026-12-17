import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { Rental } from '../../domain/models/rental';
import { API_BASE_URL } from '../config/api.config';
import { ApiError } from '../http/api-error';
import { apiErrorInterceptor } from '../http/api-error.interceptor';
import { RentalApiService } from './rental-api.service';

const rental: Rental = {
  bookingNumber: 'BK-1',
  registrationNumber: 'ABC123',
  customerId: '19900101-1234',
  category: 'Truck',
  deliveredAt: '2026-12-01T09:00:00Z',
  deliveryOdometerKm: 12000,
  returnedAt: '2026-12-04T08:00:00Z',
  returnOdometerKm: 12350,
  numberOfDays: 3,
  numberOfKm: 350,
  price: 3300,
  isReturned: true,
};

describe('RentalApiService', () => {
  let service: RentalApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([apiErrorInterceptor])),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: 'http://api' },
      ],
    });
    service = TestBed.inject(RentalApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('POSTs a delivery to /api/rentals/deliveries', async () => {
    const body = {
      bookingNumber: 'BK-1',
      registrationNumber: 'ABC123',
      customerId: '19900101-1234',
      category: 'Truck' as const,
      deliveredAt: '2026-12-01T09:00:00.000Z',
      odometerKm: 12000,
    };
    const result = firstValueFrom(service.registerDelivery(body));

    const req = http.expectOne('http://api/api/rentals/deliveries');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(body);
    req.flush(rental);

    expect(await result).toEqual(rental);
  });

  it('POSTs a return to /api/rentals/{bookingNumber}/return with an encoded booking number', async () => {
    const result = firstValueFrom(
      service.registerReturn(' BK/1 ', { returnedAt: '2026-12-04T08:00:00.000Z', odometerKm: 12350 }),
    );

    const req = http.expectOne('http://api/api/rentals/BK%2F1/return');
    expect(req.request.method).toBe('POST');
    req.flush(rental);

    expect((await result).price).toBe(3300);
  });

  it('GETs a rental by booking number', async () => {
    const result = firstValueFrom(service.getByBookingNumber('BK-1'));

    const req = http.expectOne('http://api/api/rentals/BK-1');
    expect(req.request.method).toBe('GET');
    req.flush(rental);

    expect(await result).toEqual(rental);
  });

  it('maps ProblemDetails responses to ApiError', async () => {
    const result = firstValueFrom(service.getByBookingNumber('NOPE'));

    http
      .expectOne('http://api/api/rentals/NOPE')
      .flush(
        { title: 'Not found', status: 404, detail: "No rental found with booking number 'NOPE'." },
        { status: 404, statusText: 'Not Found' },
      );

    const error = await result.catch((e: unknown) => e);
    expect(error).toBeInstanceOf(ApiError);
    expect(error).toMatchObject({ status: 404, title: 'Not found' });
    expect((error as ApiError).messages).toEqual(["No rental found with booking number 'NOPE'."]);
  });

  it('includes validation field errors in ApiError messages', async () => {
    const result = firstValueFrom(service.getByBookingNumber('X'));

    http.expectOne('http://api/api/rentals/X').flush(
      { title: 'One or more validation errors occurred.', errors: { OdometerKm: ['The OdometerKm field is required.'] } },
      { status: 400, statusText: 'Bad Request' },
    );

    const error = (await result.catch((e: unknown) => e)) as ApiError;
    expect(error.status).toBe(400);
    expect(error.messages).toEqual(['The OdometerKm field is required.']);
  });
});
