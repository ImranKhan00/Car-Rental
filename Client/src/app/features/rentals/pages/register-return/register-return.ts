import { Component, OnInit, inject, input, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { Rental } from '../../../../domain/models/rental';
import { ApiError } from '../../../../infrastructure/http/api-error';
import { RentalApiService } from '../../../../infrastructure/services/rental-api.service';
import { ErrorAlert } from '../../../../shared/components/error-alert/error-alert';
import { dateTimeLocalToIso, toDateTimeLocalValue } from '../../../../shared/utils/date-time';
import { controlError } from '../../../../shared/utils/form-errors';
import { RentalSummary } from '../../components/rental-summary/rental-summary';

/** Use case: Registration of returned car. The API calculates and returns the price. */
@Component({
  selector: 'app-register-return-page',
  imports: [ReactiveFormsModule, RouterLink, ErrorAlert, RentalSummary],
  templateUrl: './register-return.html',
})
export class RegisterReturnPage implements OnInit {
  private readonly api = inject(RentalApiService);
  private readonly fb = inject(NonNullableFormBuilder);

  /** Optional ?bookingNumber= query parameter (bound by withComponentInputBinding). */
  readonly bookingNumber = input<string>();

  protected readonly saving = signal(false);
  protected readonly loading = signal(false);
  protected readonly error = signal<ApiError | null>(null);
  /** The rental as delivered, loaded so the user can check it before returning. */
  protected readonly current = signal<Rental | null>(null);
  protected readonly completed = signal<Rental | null>(null);

  protected readonly form = this.fb.group({
    bookingNumber: ['', [Validators.required, Validators.maxLength(50)]],
    returnedAt: [toDateTimeLocalValue(new Date()), Validators.required],
    odometerKm: [null as number | null, [Validators.required, Validators.min(0), Validators.pattern(/^\d+$/)]],
  });

  ngOnInit(): void {
    const bookingNumber = this.bookingNumber();
    if (bookingNumber) {
      this.form.controls.bookingNumber.setValue(bookingNumber);
      this.lookUp();
    }
  }

  protected errorFor(name: keyof typeof this.form.controls, label: string): string | null {
    return controlError(this.form.controls[name], label);
  }

  protected lookUp(): void {
    const control = this.form.controls.bookingNumber;
    if (control.invalid) {
      control.markAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    this.current.set(null);

    this.api
      .getByBookingNumber(control.value)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (rental) => {
          this.current.set(rental);
          // The return reading can never be below the delivery reading.
          this.form.controls.odometerKm.setValidators([
            Validators.required,
            Validators.min(rental.deliveryOdometerKm),
            Validators.pattern(/^\d+$/),
          ]);
          this.form.controls.odometerKm.updateValueAndValidity();
        },
        error: (err: ApiError) => this.error.set(err),
      });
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
      .registerReturn(value.bookingNumber, {
        returnedAt: dateTimeLocalToIso(value.returnedAt),
        odometerKm: Number(value.odometerKm),
      })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: (rental) => this.completed.set(rental),
        error: (err: ApiError) => this.error.set(err),
      });
  }

  protected startNew(): void {
    this.completed.set(null);
    this.current.set(null);
    this.error.set(null);
    this.form.reset();
    this.form.controls.returnedAt.setValue(toDateTimeLocalValue(new Date()));
  }
}
