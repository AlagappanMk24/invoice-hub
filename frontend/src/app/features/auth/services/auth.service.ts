import { Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import {
  BehaviorSubject,
  Observable,
  catchError,
  finalize,
  map,
  of,
  shareReplay,
  tap,
} from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import {
  AuthMessage,
  AuthTokenResponse,
  AuthUser,
  LoginChallenge,
  LoginRequest,
  OAuthStart,
  RegisterRequest,
} from '../interfaces/auth.interface';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = `${environment.apiBaseUrl}/api/v1/auth`;
  private accessToken: string | null = null;
  private readonly userSubject = new BehaviorSubject<AuthUser | null>(null);
  readonly currentUser$ = this.userSubject.asObservable();
  readonly authenticated = signal(false);
  private refreshRequest?: Observable<AuthTokenResponse | null>;

  constructor(private readonly http: HttpClient) {}

  initializeSession(): Promise<void> {
    return new Promise((resolve) =>
      this.refreshSession()
        .pipe(catchError(() => of(null)))
        .subscribe(() => resolve()),
    );
  }

  register(payload: RegisterRequest): Observable<AuthMessage> {
    return this.http.post<AuthMessage>(`${this.apiUrl}/register`, payload);
  }

  login(payload: LoginRequest): Observable<LoginChallenge> {
    return this.http.post<LoginChallenge>(`${this.apiUrl}/login`, payload);
  }

  verifyOtp(
    challengeToken: string,
    code: string,
  ): Observable<AuthTokenResponse> {
    return this.http
      .post<AuthTokenResponse>(
        `${this.apiUrl}/login/verify-otp`,
        { challengeToken, code },
        { withCredentials: true },
      )
      .pipe(tap((response) => this.acceptSession(response)));
  }

  resendOtp(challengeToken: string): Observable<LoginChallenge> {
    return this.http.post<LoginChallenge>(`${this.apiUrl}/login/resend-otp`, {
      challengeToken,
    });
  }

  forgotPassword(email: string): Observable<AuthMessage> {
    return this.http.post<AuthMessage>(`${this.apiUrl}/forgot-password`, {
      email,
    });
  }

  resetPassword(
    email: string,
    token: string,
    newPassword: string,
  ): Observable<AuthMessage> {
    return this.http.post<AuthMessage>(`${this.apiUrl}/reset-password`, {
      email,
      token,
      newPassword,
    });
  }

  beginOAuth(
    provider: 'microsoft' | 'google' | 'github',
  ): Observable<OAuthStart> {
    return this.http.post<OAuthStart>(
      `${this.apiUrl}/oauth/${provider}/begin`,
      {},
    );
  }

  completeOAuth(
    provider: string,
    code: string,
    state: string,
  ): Observable<AuthTokenResponse> {
    return this.http
      .post<AuthTokenResponse>(
        `${this.apiUrl}/oauth/${encodeURIComponent(provider)}/complete`,
        { code, state },
        { withCredentials: true },
      )
      .pipe(tap((response) => this.acceptSession(response)));
  }

  refreshSession(): Observable<AuthTokenResponse | null> {
    if (!this.refreshRequest) {
      this.refreshRequest = this.http
        .post<AuthTokenResponse>(
          `${this.apiUrl}/refresh`,
          {},
          { withCredentials: true },
        )
        .pipe(
          tap((response) => this.acceptSession(response)),
          catchError((error: HttpErrorResponse) => {
            if (error.status === 401) {
              this.clearSession();
            }
            return of(null);
          }),
          finalize(() => {
            this.refreshRequest = undefined;
          }),
          shareReplay({ bufferSize: 1, refCount: false }),
        );
    }
    return this.refreshRequest;
  }

  logout(): Observable<void> {
    return this.http
      .post<void>(`${this.apiUrl}/logout`, {}, { withCredentials: true })
      .pipe(
        catchError(() => of(void 0)),
        tap(() => this.clearSession()),
      );
  }

  getAccessToken(): string | null {
    return this.accessToken;
  }
  isLoggedIn(): boolean {
    return this.authenticated();
  }

  private acceptSession(response: AuthTokenResponse): void {
    this.accessToken = response.accessToken;
    this.userSubject.next(response.user);
    this.authenticated.set(true);
  }

  private clearSession(): void {
    this.accessToken = null;
    this.userSubject.next(null);
    this.authenticated.set(false);
  }
}
