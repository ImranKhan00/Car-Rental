import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'deliveries/new' },
  { path: '', loadChildren: () => import('./features/rentals/rentals.routes').then((m) => m.RENTALS_ROUTES) },
  { path: '**', redirectTo: 'deliveries/new' },
];
