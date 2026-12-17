/** Mirrors CarRental.Domain.Rentals.CarCategory (serialized as strings by the API). */
export type CarCategory = 'SmallCar' | 'Combi' | 'Truck';

export interface CarCategoryOption {
  readonly value: CarCategory;
  readonly label: string;
  readonly formula: string;
}

export const CAR_CATEGORIES: readonly CarCategoryOption[] = [
  { value: 'SmallCar', label: 'Small car', formula: 'baseDailyRate × days' },
  {
    value: 'Combi',
    label: 'Combi (estate car)',
    formula: 'baseDailyRate × days × 1.3 + baseKmPrice × km',
  },
  {
    value: 'Truck',
    label: 'Truck',
    formula: 'baseDailyRate × days × 1.5 + baseKmPrice × km × 1.5',
  },
];

export function carCategoryLabel(category: CarCategory): string {
  return CAR_CATEGORIES.find((c) => c.value === category)?.label ?? category;
}
