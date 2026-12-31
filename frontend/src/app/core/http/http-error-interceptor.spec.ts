import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { API_BASE_URL } from '../config/api-config';
import { httpErrorInterceptor } from './http-error-interceptor';

describe('httpErrorInterceptor', () => {
  let http: HttpClient;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([httpErrorInterceptor])),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: '/api' }
      ]
    });

    http = TestBed.inject(HttpClient);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should map validation errors', async () => {
    const response = firstValueFrom(
      http.get('/api/organizations')
    );

    const assertion = expect(response).rejects.toMatchObject({
      name: 'ApiError',
      status: 400,
      validationErrors: {
        Name: ['Organization name is required.']
      },
      traceId: 'test-trace-id'
    });

    httpTesting.expectOne('/api/organizations').flush(
      {
        errors: {
          Name: ['Organization name is required.']
        },
        traceId: 'test-trace-id'
      },
      {
        status: 400,
        statusText: 'Bad Request'
      }
    );

    await assertion;
  });

  it('should handle unexpected server errors', async () => {
    const response = firstValueFrom(
      http.get('/api/organizations')
    );

    const assertion = expect(response).rejects.toMatchObject({
      status: 500,
      message: 'An unexpected error occurred.'
    });

    httpTesting.expectOne('/api/organizations').flush(
      {},
      {
        status: 500,
        statusText: 'Internal Server Error'
      }
    );

    await assertion;
  });

  it('should leave non-api errors unchanged', async () => {
    const response = firstValueFrom(
      http.get('/assets/config.json')
    );

    const assertion = expect(response).rejects.toMatchObject({
      name: 'HttpErrorResponse',
      status: 404
    });

    httpTesting.expectOne('/assets/config.json').flush(
      null,
      {
        status: 404,
        statusText: 'Not Found'
      }
    );

    await assertion;
  });
});