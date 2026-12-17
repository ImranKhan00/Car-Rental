import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { carCategoryLabel } from '../../../../domain/models/car-category';
import { Rental } from '../../../../domain/models/rental';

/** Read-only view of a rental: delivery data, and return data with the calculated price. */
@Component({
  selector: 'app-rental-summary',
  imports: [DatePipe, DecimalPipe],
  templateUrl: './rental-summary.html',
  styleUrl: './rental-summary.scss',
})
export class RentalSummary {
  readonly rental = input.required<Rental>();

  protected readonly categoryLabel = computed(() => carCategoryLabel(this.rental().category));
}
