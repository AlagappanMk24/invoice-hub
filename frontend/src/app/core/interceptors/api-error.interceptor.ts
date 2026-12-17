import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const apiErrorInterceptor: HttpInterceptorFn = (_request, next) =>
  next(_request).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        const message =
          typeof error.error?.detail === 'string'
            ? error.error.detail
            : typeof error.error?.title === 'string'
              ? error.error.title
              : error.message;
        return throwError(() => new Error(message));
      }
      return throwError(() => error);
    }),
  );
