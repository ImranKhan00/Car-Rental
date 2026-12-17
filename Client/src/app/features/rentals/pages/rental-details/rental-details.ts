import { Component, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../../infrastructure/http/api-error';
import { RentalApiService } from '../../../../infrastructure/services/rental-api.service';
import { ErrorAlert } from '../../../../shared/components/error-alert/error-alert';
import { RentalSummary } from '../../components/rental-summary/rental-summary';

/** Look up a rental by booking number (GET /api/rentals/{bookingNumber}). */
@Component({
  selector: 'app-rental-details-page',
  imports: [ReactiveFormsModule, RouterLink, ErrorAlert, RentalSummary],
  templateUrl: './rental-details.html',
})
export class RentalDetailsPage {
  private readonly api = inject(RentalApiService);
  private readonly router = inject(Router);

  /** Route parameter :bookingNumber (bound by withComponentInputBinding). */
  readonly bookingNumber = input<string>();

  protected readonly searchForm = new FormGroup({
    bookingNumber: new FormControl('', { nonNullable: true, validators: Validators.required }),
  });

  protected readonly rental = rxResource({
    params: () => this.bookingNumber() || undefined,
    stream: ({ params }) => this.api.getByBookingNumber(params),
  });

  protected apiError(): ApiError | null {
    const error = this.rental.error();
    return error instanceof ApiError ? error : error ? new ApiError(0, 'Something went wrong', error.message) : null;
  }

  protected find(): void {
    const value = this.searchForm.controls.bookingNumber.value.trim();
    if (value) {
      this.router.navigate(['/rentals', value]);
    }
  }
}
