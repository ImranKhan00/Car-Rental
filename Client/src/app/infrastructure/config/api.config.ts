import { InjectionToken } from '@angular/core';
import { environment } from '../../../environments/environment';

/** Base URL of CarRental.API. Override in tests or per deployment via providers. */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => environment.apiBaseUrl,
});
