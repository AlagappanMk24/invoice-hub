// core/auth/auth.guard.ts
import { Injectable, inject } from '@angular/core';
import {
  CanActivate,
  CanActivateChild,
  ActivatedRouteSnapshot,
  RouterStateSnapshot,
  Router,
  UrlTree,
} from '@angular/router';
import { catchError, map, Observable, of } from 'rxjs';
import { AuthService } from '../../features/auth/services/auth.service';

@Injectable({
  providedIn: 'root',
})
export class AuthGuard implements CanActivate, CanActivateChild {
  private authService = inject(AuthService);
  private router = inject(Router);

  canActivate(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot,
  ):
    | Observable<boolean | UrlTree>
    | Promise<boolean | UrlTree>
    | boolean
    | UrlTree {
    if (this.authService.isLoggedIn()) {
      return true;
    }

    // Case 2: Not logged in yet — try to restore the session from
    // the refresh cookie before giving up. This handles the F5-reload
    // case where the access token is gone from memory but the refresh
    // cookie is still valid.
    return this.authService.refreshSession().pipe(
      map((session) =>
        session
          ? true // refresh succeeded → allow navigation
          : this.router.createUrlTree(['/login'], {
              queryParams: { returnUrl: state.url },
            }),
      ),
      catchError(() =>
        of(
          this.router.createUrlTree(['/login'], {
            queryParams: { returnUrl: state.url },
          }),
        ),
      ),
    );
  }

  canActivateChild(
    route: ActivatedRouteSnapshot,
    state: RouterStateSnapshot,
  ):
    | Observable<boolean | UrlTree>
    | Promise<boolean | UrlTree>
    | boolean
    | UrlTree {
    return this.canActivate(route, state);
  }
}
