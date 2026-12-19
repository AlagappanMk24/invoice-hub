import {
  ApplicationRef,
  Component,
  OnDestroy,
  OnInit,
  inject,
  signal,
} from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { LoginChallenge } from '../../interfaces/auth.interface';
import { AuthService } from '../../services/auth.service';
import { RedirectOverlayService } from '@app/shared/services/redirect-overlay.service';

@Component({
  selector: 'app-otp-verification',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './otp-verification.component.html',
  styleUrl: './otp-verification.component.css',
})
export class OtpVerificationComponent implements OnInit, OnDestroy {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly form = this.fb.group({
    otpCode: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
  });

  readonly challenge = signal<LoginChallenge | null>(null);
  readonly challengeSecondsRemaining = signal(0);
  readonly resendCooldownSecondsRemaining = signal(0);
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal('');
  readonly notice = signal('');
  readonly otpDigits = [0, 1, 2, 3, 4, 5];

  private timer?: ReturnType<typeof setInterval>;
  private hasRedirectedOnExpiry = false;

  private readonly overlay = inject(RedirectOverlayService);
  private readonly appRef = inject(ApplicationRef);

  get canResend(): boolean {
    return (
      this.challengeSecondsRemaining() > 0 &&
      this.resendCooldownSecondsRemaining() === 0 &&
      !this.isSubmitting()
    );
  }

  get isExpired(): boolean {
    return (
      !!this.challenge() &&
      this.challengeSecondsRemaining() === 0 &&
      !this.isSubmitting()
    );
  }

  onOtpInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const sanitized = input.value.replace(/\D/g, '').slice(0, 6);
    if (input.value !== sanitized) {
      input.value = sanitized;
    }
    this.form.controls.otpCode.setValue(sanitized);
  }

  getOtpDigit(index: number): string {
    return this.form.controls.otpCode.value[index] ?? '';
  }

  ngOnInit(): void {
    try {
      const serializedChallenge = sessionStorage.getItem(
        'pending-auth-challenge',
      );
      this.challenge.set(
        serializedChallenge
          ? (JSON.parse(serializedChallenge) as LoginChallenge)
          : null,
      );
    } catch {
      this.challenge.set(null);
    }
    if (!this.challenge()) {
      void this.router.navigate(['/login']);
      return;
    }
    this.tick();
    this.timer = setInterval(() => this.tick(), 1000);
  }

  ngOnDestroy(): void {
    if (this.timer) clearInterval(this.timer);
  }

  private tick(): void {
    const challenge = this.challenge();
    if (!challenge) return;

    const now = Date.now();
    const challengeRemaining = Math.max(
      0,
      Math.ceil((Date.parse(challenge.expiresAtUtc) - now) / 1000),
    );
    this.challengeSecondsRemaining.set(challengeRemaining);
    this.resendCooldownSecondsRemaining.set(
      Math.max(
        0,
        Math.ceil((Date.parse(challenge.resendAvailableAtUtc) - now) / 1000),
      ),
    );

    if (
      challengeRemaining === 0 &&
      !this.isSubmitting() &&
      !this.hasRedirectedOnExpiry
    ) {
      this.hasRedirectedOnExpiry = true;
      sessionStorage.removeItem('pending-auth-challenge');

      this.redirectToLogin();
    }
  }

  get countdown(): string {
    const secondsRemaining = this.challengeSecondsRemaining();
    return `${Math.floor(secondsRemaining / 60)}:${String(
      secondsRemaining % 60,
    ).padStart(2, '0')}`;
  }

  onOtpSubmit(): void {
    const challenge = this.challenge();
    if (!challenge || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.challengeSecondsRemaining() === 0) {
      this.errorMessage.set(
        'Your code has expired. Please sign in again to get a new one.',
      );
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.notice.set('');

    this.auth
      .verifyOtp(challenge.challengeToken, this.form.controls.otpCode.value)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          sessionStorage.removeItem('pending-auth-challenge');
          const returnUrl = sessionStorage.getItem('auth-return-url');
          sessionStorage.removeItem('auth-return-url');
          void this.router.navigateByUrl(
            returnUrl?.startsWith('/') && !returnUrl.startsWith('//')
              ? returnUrl
              : '/dashboard',
          );
        },
        error: (httpError: { message?: string }) => {
          // ✅ CHANGED: the backend now returns messages like
          //   "Too many incorrect codes. Please sign in again to get a new one."
          //   "That code has expired. Please sign in again to get a new one."
          // If the challenge is now dead (401/429), send the user to /login
          // instead of leaving them stuck on a page that can't succeed.
          const message =
            httpError.message || 'That code could not be verified.';
          this.errorMessage.set(message);

          if (this.isChallengeDeadMessage(message)) {
            sessionStorage.removeItem('pending-auth-challenge');
            this.redirectToLogin();
          }
        },
      });
  }
  resendVerificationCode(): void {
    const challenge = this.challenge();
    if (!challenge) return;

    // ✅ CHANGED: guard against resending an expired challenge.
    if (this.challengeSecondsRemaining() === 0) {
      this.errorMessage.set(
        'Your code has expired. Please sign in again to get a new one.',
      );
      return;
    }

    // ✅ CHANGED: guard against resending during cooldown.
    if (this.resendCooldownSecondsRemaining() > 0) return;

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.notice.set('');

    this.auth
      .resendOtp(challenge.challengeToken)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: (renewedChallenge) => {
          // ✅ CHANGED: reset expiry-redirect flag because we now have a fresh challenge.
          this.hasRedirectedOnExpiry = false;

          this.challenge.set(renewedChallenge);
          sessionStorage.setItem(
            'pending-auth-challenge',
            JSON.stringify(renewedChallenge),
          );
          this.notice.set('A new code has been sent.');
          this.form.controls.otpCode.setValue('');
          this.form.controls.otpCode.markAsPristine();
          this.form.controls.otpCode.markAsUntouched();
          this.tick();
        },
        error: (httpError: { message?: string }) => {
          const message = httpError.message || 'We could not resend the code.';
          this.errorMessage.set(message);

          if (this.isChallengeDeadMessage(message)) {
            sessionStorage.removeItem('pending-auth-challenge');
            this.redirectToLogin();
          }
        },
      });
  }

  private isChallengeDeadMessage(message: string): boolean {
    const lower = message.toLowerCase();
    return (
      lower.includes('has expired') ||
      lower.includes('sign in again') ||
      lower.includes('too many incorrect') ||
      lower.includes('too many codes')
    );
  }

  /**
   * Redirects to /login with the overlay visible.
   * Sequence:
   *   1. Show overlay
   *   2. Wait a beat so the fade-in paints
   *   3. Navigate
   *   4. After navigation resolves, request a hide — the service enforces
   *      a minimum display duration (700ms) so the overlay never flashes.
   */
  private redirectToLogin(): void {
    // 1. Show the overlay + force CD (service does appRef.tick() internally now)
    this.overlay.show(null);

    if (this.timer) {
      clearInterval(this.timer);
      this.timer = undefined;
    }

    const returnUrl = sessionStorage.getItem('auth-return-url');

    // 2. Wait two animation frames so the browser paints the overlay
    //    before we start navigating.
    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        void this.router
          .navigate(['/login'], {
            queryParams: returnUrl ? { returnUrl } : {},
          })
          .finally(() => {
            // 3. Force the destination route to render, then wait two
            //    frames so the login page has painted, then hide.
            this.appRef.tick();
            requestAnimationFrame(() => {
              requestAnimationFrame(() => this.overlay.hide());
            });
          });
      });
    });
  }
}
