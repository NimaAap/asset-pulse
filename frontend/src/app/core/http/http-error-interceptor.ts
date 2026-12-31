import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { API_BASE_URL } from '../config/api-config';
import { toApiError } from './api-error';

export const httpErrorInterceptor: HttpInterceptorFn = (
  request,
  next
) => {
  const apiBaseUrl = inject(API_BASE_URL);

  const isApiRequest =
    request.url === apiBaseUrl ||
    request.url.startsWith(`${apiBaseUrl}/`);

  if (!isApiRequest) {
    return next(request);
  }

  return next(request).pipe(
    catchError((error: unknown) =>
      throwError(() =>
        error instanceof HttpErrorResponse
          ? toApiError(error)
          : error
      )
    )
  );
};