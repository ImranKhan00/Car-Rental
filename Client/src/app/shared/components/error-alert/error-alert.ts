import { Component, input } from '@angular/core';
import { ApiError } from '../../../infrastructure/http/api-error';

/** Shows an ApiError (title plus detail/validation messages). Renders nothing when null. */
@Component({
  selector: 'app-error-alert',
  template: `
    @if (error(); as err) {
      <div class="alert alert--error" role="alert">
        <strong>{{ err.title }}</strong>
        @if (err.messages.length) {
          <ul>
            @for (message of err.messages; track $index) {
              <li>{{ message }}</li>
            }
          </ul>
        }
      </div>
    }
  `,
})
export class ErrorAlert {
  readonly error = input<ApiError | null | undefined>(null);
}
