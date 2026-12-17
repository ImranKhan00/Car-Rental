import { HttpErrorResponse } from '@angular/common/http';
import { ApiError } from './api-error';

describe('ApiError', () => {
  it('reports an unreachable server for status 0', () => {
    const error = ApiError.fromHttpError(new HttpErrorResponse({ status: 0 }));

    expect(error.status).toBe(0);
    expect(error.title).toBe('Cannot reach the server');
  });

  it('falls back to the status text when the body is not ProblemDetails', () => {
    const error = ApiError.fromHttpError(
      new HttpErrorResponse({ status: 500, statusText: 'Server Error', error: 'boom' }),
    );

    expect(error.title).toBe('Server Error');
    expect(error.messages).toEqual([]);
  });
});
