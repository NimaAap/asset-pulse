import { HttpErrorResponse } from '@angular/common/http';

export class ApiError extends Error {
  constructor(
    public readonly status: number,
    message: string,
    public readonly validationErrors: Readonly<Record<string, readonly string[]>>,
    public readonly traceId: string | undefined,
    cause: HttpErrorResponse
  ) {
    super(message, { cause });
    this.name = 'ApiError';
  }
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object'
    && value !== null
    && !Array.isArray(value);
}

function getValidationErrors(
  value: unknown
): Record<string, string[]> {
  if (!isRecord(value)) {
    return {};
  }

  return Object.fromEntries(
    Object.entries(value).filter(
      (entry): entry is [string, string[]] =>
        Array.isArray(entry[1]) &&
        entry[1].every(item => typeof item === 'string')
    )
  );
}

function getErrorMessage(status: number): string {
  switch (status) {
    case 0:
      return 'Unable to connect to the server.';
    case 400:
      return 'The request contains invalid data.';
    case 401:
      return 'Authentication is required.';
    case 403:
      return 'Access denied.';
    case 404:
      return 'The requested resource was not found.';
    case 409:
      return 'The request conflicts with existing data.';
    case 429:
      return 'Too many requests. Please try again later.';
    default:
      return 'An unexpected error occurred.';
  }
}

export function toApiError(response: HttpErrorResponse): ApiError {
  const body: unknown = response.error;
  const problem = isRecord(body) ? body : undefined;

  const traceId = problem?.['traceId'];

  return new ApiError(
    response.status,
    getErrorMessage(response.status),
    getValidationErrors(problem?.['errors']),
    typeof traceId === 'string' ? traceId : undefined,
    response
  );
}