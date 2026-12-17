import { Component, inject, signal } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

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
  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.maxLength(128)]],
  });
  readonly busy = signal(false);
  readonly error = signal('');
  readonly showPassword = signal(false);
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

  signInWith(provider: 'microsoft' | 'google' | 'github'): void {
    this.storeReturnUrl();
    this.busy.set(true);
    this.error.set('');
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
          window.location.assign(result.authorizationUrl);
        },
        error: (error: { message?: string }) =>
          this.error.set(
            error.message || `${provider} sign-in is temporarily unavailable.`,
          ),
      });
  }

  private storeReturnUrl(): void {
    const target = this.route.snapshot.queryParamMap.get('returnUrl');
    if (target?.startsWith('/') && !target.startsWith('//'))
      sessionStorage.setItem('auth-return-url', target);
  }
}
