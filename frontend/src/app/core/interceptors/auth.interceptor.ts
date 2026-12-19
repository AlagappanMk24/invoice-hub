import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../../features/auth/services/auth.service';
import { environment } from '../../../environments/environment.development';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const apiBase = new URL(environment.apiBaseUrl);
  const requestUrl = new URL(request.url, apiBase);
  if (requestUrl.origin !== apiBase.origin) return next(request);
  const isAuthEndpoint = requestUrl.pathname.includes('/api/v1/auth/');
  const token = auth.getAccessToken();
  const authenticatedRequest = token
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(authenticatedRequest).pipe(
    catchError((error: unknown) => {
      if (
        !(error instanceof HttpErrorResponse) ||
        error.status !== 401 ||
        isAuthEndpoint ||
        !token
      )
        return throwError(() => error);
      return auth.refreshSession().pipe(
        switchMap((session) =>
          session
            ? next(
                request.clone({
                  setHeaders: {
                    Authorization: `Bearer ${session.accessToken}`,
                  },
                }),
              )
            : (router.navigate(['/login']), throwError(() => error)),
        ),
        catchError((refreshError: unknown) => {
          void router.navigate(['/login']);
          return throwError(() => refreshError);
        }),
      );
    }),
  );
};