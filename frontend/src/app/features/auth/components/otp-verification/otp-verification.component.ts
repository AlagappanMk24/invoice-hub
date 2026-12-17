import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { LoginChallenge } from '../../interfaces/auth.interface';
import { AuthService } from '../../services/auth.service';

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
    this.challengeSecondsRemaining.set(
      Math.max(0, Math.ceil((Date.parse(challenge.expiresAtUtc) - now) / 1000)),
    );
    this.resendCooldownSecondsRemaining.set(
      Math.max(
        0,
        Math.ceil((Date.parse(challenge.resendAvailableAtUtc) - now) / 1000),
      ),
    );
  }

  get countdown(): string {
    const secondsRemaining = this.challengeSecondsRemaining();
    return `${Math.floor(secondsRemaining / 60)}:${String(secondsRemaining % 60).padStart(2, '0')}`;
  }

  onOtpSubmit(): void {
    const challenge = this.challenge();
    if (!challenge || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.errorMessage.set('');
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
        error: (httpError: { message?: string }) =>
          this.errorMessage.set(
            httpError.message || 'That code could not be verified.',
          ),
      });
  }
  resendVerificationCode(): void {
    const challenge = this.challenge();
    if (!challenge || this.resendCooldownSecondsRemaining() > 0) return;
    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.auth
      .resendOtp(challenge.challengeToken)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: (renewedChallenge) => {
          this.challenge.set(renewedChallenge);
          sessionStorage.setItem(
            'pending-auth-challenge',
            JSON.stringify(renewedChallenge),
          );
          this.notice.set('A new code has been sent.');
          this.tick();
        },
        error: (httpError: { message?: string }) =>
          this.errorMessage.set(
            httpError.message || 'We could not resend the code.',
          ),
      });
  }
}
