import { AbstractControl } from '@angular/forms';

/** First validation message for a control, shown once the user has touched it. */
export function controlError(control: AbstractControl, label: string): string | null {
  if (!control.touched || !control.errors) {
    return null;
  }

  const errors = control.errors;
  if (errors['required']) return `${label} is required.`;
  if (errors['maxlength']) return `${label} must be at most ${errors['maxlength'].requiredLength} characters.`;
  if (errors['min']) return `${label} must be at least ${errors['min'].min}.`;
  if (errors['pattern']) return `${label} must be a whole number.`;
  return `${label} is invalid.`;
}
