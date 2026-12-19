import { Component, computed, inject, signal } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

type OAuthProvider = 'microsoft' | 'google' | 'github';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private redirectTimeout?: ReturnType<typeof setTimeout>;

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.maxLength(128)]],
  });

  readonly busy = signal(false);
  readonly error = signal('');
  readonly showPassword = signal(false);

  // Which OAuth provider is currently being prepared.
  // null = no OAuth in progress; 'google' | 'microsoft' | 'github' = loading that provider.
  readonly oauthProvider = signal<OAuthProvider | null>(null);

  // Derived flag — the sign-in form should be hidden while OAuth is loading.
  readonly isOAuthLoading = computed(() => this.oauthProvider() !== null);

  // Friendly display name for the provider.
  readonly oauthProviderName = computed(() => {
    const p = this.oauthProvider();
    if (!p) return '';
    return p === 'microsoft'
      ? 'Microsoft'
      : p === 'google'
        ? 'Google'
        : 'GitHub';
  });

  togglePassword(): void {
    this.showPassword.update((visible) => !visible);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.storeReturnUrl();
    this.busy.set(true);
    this.error.set('');
    this.auth
      .login(this.form.getRawValue())
      .pipe(finalize(() => this.busy.set(false)))
      .subscribe({
        next: (challenge) => {
          sessionStorage.setItem(
            'pending-auth-challenge',
            JSON.stringify(challenge),
          );
          void this.router.navigate(['/verify-otp']);
        },
        error: (error: { message?: string }) =>
          this.error.set(
            error.message || 'We could not sign you in. Please try again.',
          ),
      });
  }

  signInWith(provider: OAuthProvider): void {
    // Prevent double-clicks while an OAuth request is in flight.
    if (this.oauthProvider() || this.busy()) return;

    this.storeReturnUrl();
    this.busy.set(true);
    this.error.set('');
    this.oauthProvider.set(provider); // trigger the loading view

    this.auth
      .beginOAuth(provider)
      .pipe(finalize(() => this.busy.set(false)))
      .subscribe({
        next: (result) => {
          const state = new URL(result.authorizationUrl).searchParams.get(
            'state',
          );
          if (!state) {
            this.error.set('The provider returned an invalid sign-in request.');
            return;
          }
          sessionStorage.setItem('oauth-provider', provider);
          sessionStorage.setItem('oauth-state', state);
          this.redirectTimeout = setTimeout(() => {
            window.location.assign(result.authorizationUrl);
          }, 1000);
        },
        error: (error: { message?: string }) => {
          this.error.set(
            error.message || `${provider} sign-in is temporarily unavailable.`,
          );
          this.oauthProvider.set(null); // ✅ stop the loading view
        },
      });
  }

  cancelOAuth(): void {
    if (this.redirectTimeout) {
      clearTimeout(this.redirectTimeout);
      this.redirectTimeout = undefined;
    }
    this.oauthProvider.set(null);
    this.busy.set(false);
    this.error.set('');
  }

  private storeReturnUrl(): void {
    const target = this.route.snapshot.queryParamMap.get('returnUrl');
    if (target?.startsWith('/') && !target.startsWith('//'))
      sessionStorage.setItem('auth-return-url', target);
  }

  ngOnDestroy(): void {
    if (this.redirectTimeout) clearTimeout(this.redirectTimeout);
  }
}