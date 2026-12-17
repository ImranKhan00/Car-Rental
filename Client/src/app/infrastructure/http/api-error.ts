import { HttpErrorResponse } from '@angular/common/http';

/**
 * A failed API call, normalised from the backend's RFC 7807 ProblemDetails
 * (400 validation, 404 not found, 409 conflict, 422 business rule, 500).
 */
export class ApiError extends Error {
  constructor(
    readonly status: number,
    readonly title: string,
    readonly detail: string | null = null,
    readonly fieldErrors: Readonly<Record<string, readonly string[]>> = {},
  ) {
    super(detail ?? title);
    this.name = 'ApiError';
  }

  /** All messages: the detail plus every field-level validation message. */
  get messages(): string[] {
    const fieldMessages = Object.values(this.fieldErrors).flat();
    return this.detail ? [this.detail, ...fieldMessages] : fieldMessages;
  }

  static fromHttpError(error: HttpErrorResponse): ApiError {
    if (error.status === 0) {
      return new ApiError(
        0,
        'Cannot reach the server',
        'Check that CarRental.API is running on http://localhost:5105.',
      );
    }

    const body = isProblemDetails(error.error) ? error.error : null;

    return new ApiError(
      error.status,
      body?.title ?? error.statusText ?? 'Request failed',
      body?.detail ?? null,
      body?.errors ?? {},
    );
  }
}

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

function isProblemDetails(value: unknown): value is ProblemDetails {
  return typeof value === 'object' && value !== null && ('title' in value || 'errors' in value);
}
