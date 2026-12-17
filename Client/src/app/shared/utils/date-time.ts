/** Formats a Date as the value of an <input type="datetime-local"> (local time, minutes precision). */
export function toDateTimeLocalValue(date: Date): string {
  const pad = (n: number) => n.toString().padStart(2, '0');
  return (
    `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}` +
    `T${pad(date.getHours())}:${pad(date.getMinutes())}`
  );
}

/** Converts a datetime-local value (browser's local time) to an ISO-8601 instant for the API. */
export function dateTimeLocalToIso(value: string): string {
  return new Date(value).toISOString();
}
