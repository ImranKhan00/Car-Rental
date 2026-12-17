import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { CAR_CATEGORIES, CarCategory } from '../../../../domain/models/car-category';
import { Rental } from '../../../../domain/models/rental';
import { ApiError } from '../../../../infrastructure/http/api-error';
import { RentalApiService } from '../../../../infrastructure/services/rental-api.service';
import { ErrorAlert } from '../../../../shared/components/error-alert/error-alert';
import { dateTimeLocalToIso, toDateTimeLocalValue } from '../../../../shared/utils/date-time';
import { controlError } from '../../../../shared/utils/form-errors';
import { RentalSummary } from '../../components/rental-summary/rental-summary';

/** Use case: Registration of car delivery. */
@Component({
  selector: 'app-register-delivery-page',
  imports: [ReactiveFormsModule, RouterLink, ErrorAlert, RentalSummary],
  templateUrl: './register-delivery.html',
})
export class RegisterDeliveryPage {
  private readonly api = inject(RentalApiService);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly categories = CAR_CATEGORIES;
  protected readonly saving = signal(false);
  protected readonly error = signal<ApiError | null>(null);
  protected readonly created = signal<Rental | null>(null);

  protected readonly form = this.fb.group({
    bookingNumber: ['', [Validators.required, Validators.maxLength(50)]],
    registrationNumber: ['', [Validators.required, Validators.maxLength(20)]],
    customerId: ['', [Validators.required, Validators.maxLength(50)]],
    category: ['SmallCar' as CarCategory, Validators.required],
    deliveredAt: [toDateTimeLocalValue(new Date()), Validators.required],
    odometerKm: [null as number | null, [Validators.required, Validators.min(0), Validators.pattern(/^\d+$/)]],
  });

  protected errorFor(name: keyof typeof this.form.controls, label: string): string | null {
    return controlError(this.form.controls[name], label);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.saving.set(true);
    this.error.set(null);

    this.api
      .registerDelivery({
        bookingNumber: value.bookingNumber.trim(),
        registrationNumber: value.registrationNumber.trim(),
        customerId: value.customerId.trim(),
        category: value.category,
        deliveredAt: dateTimeLocalToIso(value.deliveredAt),
        odometerKm: Number(value.odometerKm),
      })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: (rental) => this.created.set(rental),
        error: (err: ApiError) => this.error.set(err),
      });
  }

  protected startNew(): void {
    this.created.set(null);
    this.error.set(null);
    this.form.reset();
    this.form.controls.deliveredAt.setValue(toDateTimeLocalValue(new Date()));
  }
}
