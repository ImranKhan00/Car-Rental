import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { Rental } from '../../../../domain/models/rental';
import { ApiError } from '../../../../infrastructure/http/api-error';
import { RentalApiService } from '../../../../infrastructure/services/rental-api.service';
import { RegisterDeliveryPage } from './register-delivery';

const created: Rental = {
  bookingNumber: 'BK-1',
  registrationNumber: 'ABC123',
  customerId: '19900101-1234',
  category: 'Truck',
  deliveredAt: '2026-12-01T09:00:00Z',
  deliveryOdometerKm: 12000,
  returnedAt: null,
  returnOdometerKm: null,
  numberOfDays: null,
  numberOfKm: null,
  price: null,
  isReturned: false,
};

describe('RegisterDeliveryPage', () => {
  let api: { registerDelivery: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    api = { registerDelivery: vi.fn() };
    TestBed.configureTestingModule({
      imports: [RegisterDeliveryPage],
      providers: [provideRouter([]), { provide: RentalApiService, useValue: api }],
    });
  });

  async function setup() {
    const fixture = TestBed.createComponent(RegisterDeliveryPage);
    await fixture.whenStable();
    const el = fixture.nativeElement as HTMLElement;

    const fill = (name: string, value: string) => {
      const input = el.querySelector(`[formControlName="${name}"]`) as HTMLInputElement | HTMLSelectElement;
      input.value = value;
      input.dispatchEvent(new Event(input.tagName === 'SELECT' ? 'change' : 'input'));
    };
    const submit = async () => {
      (el.querySelector('form') as HTMLFormElement).dispatchEvent(new Event('submit'));
      await fixture.whenStable();
    };

    return { el, fill, submit };
  }

  it('does not call the API and shows field errors when the form is empty', async () => {
    const { el, submit } = await setup();

    await submit();

    expect(api.registerDelivery).not.toHaveBeenCalled();
    expect(el.textContent).toContain('Booking number is required.');
  });

  it('sends the delivery to the API and shows the created rental', async () => {
    api.registerDelivery.mockReturnValue(of(created));
    const { el, fill, submit } = await setup();

    fill('bookingNumber', ' BK-1 ');
    fill('registrationNumber', 'ABC123');
    fill('customerId', '19900101-1234');
    fill('category', 'Truck');
    fill('deliveredAt', '2026-12-01T10:00');
    fill('odometerKm', '12000');
    await submit();

    expect(api.registerDelivery).toHaveBeenCalledWith({
      bookingNumber: 'BK-1',
      registrationNumber: 'ABC123',
      customerId: '19900101-1234',
      category: 'Truck',
      deliveredAt: new Date('2026-12-01T10:00').toISOString(),
      odometerKm: 12000,
    });
    expect(el.textContent).toContain('Delivery registered for booking BK-1.');
  });

  it('shows the API error when the booking number already exists', async () => {
    api.registerDelivery.mockReturnValue(
      throwError(() => new ApiError(409, 'Conflict', "A rental with booking number 'BK-1' already exists.")),
    );
    const { el, fill, submit } = await setup();

    fill('bookingNumber', 'BK-1');
    fill('registrationNumber', 'ABC123');
    fill('customerId', 'cust');
    fill('odometerKm', '1');
    await submit();

    expect(el.querySelector('[role="alert"]')?.textContent).toContain('already exists');
  });
});
