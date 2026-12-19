import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../../features/auth/services/auth.service';
import { map, catchError, of } from 'rxjs';
export const guestGuard: CanActivateFn = (route,state) => {
  // -----------------------------------
  // SERVICES
  // -----------------------------------

  const authService = inject(AuthService);

  const router = inject(Router);

  // -----------------------------------
  // AUTH CHECK
  // -----------------------------------

 if (authService.isLoggedIn()) {
    return router.createUrlTree(['/dashboard']);
  }


 // Not logged in? Try a refresh — the user might have a valid refresh
  // cookie but no in-memory token (e.g., after F5 on /login).
  return authService.refreshSession().pipe(
    map((session) =>
      session ? router.createUrlTree(['/dashboard']) : true,
    ),
    catchError(() => of(true)),
  );
};