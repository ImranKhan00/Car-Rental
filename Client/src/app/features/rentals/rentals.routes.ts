import { Routes } from '@angular/router';

/** Lazy-loaded pages, one per backend use case. */
export const RENTALS_ROUTES: Routes = [
  {
    path: 'deliveries/new',
    title: 'Register delivery · Car Rental',
    loadComponent: () => import('./pages/register-delivery/register-delivery').then((m) => m.RegisterDeliveryPage),
  },
  {
    path: 'returns/new',
    title: 'Register return · Car Rental',
    loadComponent: () => import('./pages/register-return/register-return').then((m) => m.RegisterReturnPage),
  },
  {
    path: 'rentals',
    title: 'Find rental · Car Rental',
    loadComponent: () => import('./pages/rental-details/rental-details').then((m) => m.RentalDetailsPage),
  },
  {
    path: 'rentals/:bookingNumber',
    title: 'Rental · Car Rental',
    loadComponent: () => import('./pages/rental-details/rental-details').then((m) => m.RentalDetailsPage),
  },
];
