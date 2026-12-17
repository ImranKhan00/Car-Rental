import { TestBed } from '@angular/core/testing';
import { Rental } from '../../../../domain/models/rental';
import { RentalSummary } from './rental-summary';

const delivered: Rental = {
  bookingNumber: 'BK-1',
  registrationNumber: 'ABC123',
  customerId: '19900101-1234',
  category: 'Combi',
  deliveredAt: '2026-12-01T09:00:00Z',
  deliveryOdometerKm: 12000,
  returnedAt: null,
  returnOdometerKm: null,
  numberOfDays: null,
  numberOfKm: null,
  price: null,
  isReturned: false,
};

async function render(rental: Rental): Promise<HTMLElement> {
  const fixture = TestBed.createComponent(RentalSummary);
  fixture.componentRef.setInput('rental', rental);
  await fixture.whenStable();
  return fixture.nativeElement as HTMLElement;
}

describe('RentalSummary', () => {
  it('shows delivery details and no price for an open rental', async () => {
    const el = await render(delivered);

    expect(el.textContent).toContain('Booking BK-1');
    expect(el.textContent).toContain('Combi (estate car)');
    expect(el.textContent).toContain('Out on rental');
    expect(el.querySelector('[data-testid="price"]')).toBeNull();
  });

  it('shows return details and the calculated price for a returned rental', async () => {
    const el = await render({
      ...delivered,
      returnedAt: '2026-12-04T08:00:00Z',
      returnOdometerKm: 12350,
      numberOfDays: 3,
      numberOfKm: 350,
      price: 2650,
      isReturned: true,
    });

    expect(el.textContent).toContain('Returned');
    expect(el.querySelector('[data-testid="price"]')?.textContent).toContain('2,650.00');
  });
});
