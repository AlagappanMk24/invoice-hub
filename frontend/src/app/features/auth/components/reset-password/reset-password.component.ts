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
  selector: 'app-reset-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.css',
})

export class ResetPasswordComponent {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  readonly email = this.route.snapshot.queryParamMap.get('email') ?? '';
  readonly resetToken = this.route.snapshot.fragment ?? '';
  readonly form = this.fb.group({
    password: [
      '',
      [
        Validators.required,
        Validators.minLength(12),
        Validators.maxLength(128),
      ],
    ],
    confirmPassword: ['', Validators.required],
  });
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal('');
  readonly isSuccess = signal(false);
  readonly isPasswordVisible = signal(false);
  readonly isConfirmPasswordVisible = signal(false);
  readonly passwordStrength = signal(0);

  hasMinLength(): boolean {
    return this.form.controls.password.value.length >= 12;
  }

  hasMixedCase(): boolean {
    const val = this.form.controls.password.value;
    return /[a-z]/.test(val) && /[A-Z]/.test(val);
  }

  hasNumber(): boolean {
    return /\d/.test(this.form.controls.password.value);
  }

  hasSymbol(): boolean {
    return /[^A-Za-z0-9]/.test(this.form.controls.password.value);
  }

  passwordsMismatch(): boolean {
    const confirm = this.form.controls.confirmPassword;
    return (
      confirm.touched &&
      confirm.value.length > 0 &&
      this.form.controls.password.value !== confirm.value
    );
  }

  updatePasswordStrength(): void {
    const value = this.form.controls.password.value;
    this.passwordStrength.set(
      [
        value.length >= 12,
        /[a-z]/.test(value) && /[A-Z]/.test(value),
        /\d/.test(value),
        /[^A-Za-z0-9]/.test(value),
      ].filter(Boolean).length,
    );
  }

  togglePasswordVisibility(): void {
    this.isPasswordVisible.update((visible) => !visible);
  }

  toggleConfirmPasswordVisibility(): void {
    this.isConfirmPasswordVisible.update((visible) => !visible);
  }
  onResetPasswordSubmit(): void {
    if (!this.email || !this.resetToken) {
      this.errorMessage.set(
        'This reset link is incomplete or invalid. Request a new one.',
      );
      return;
    }
    if (
      this.form.invalid ||
      this.form.controls.password.value !==
        this.form.controls.confirmPassword.value
    ) {
      this.form.markAllAsTouched();
      this.errorMessage.set(
        'Enter matching passwords that meet the requirements.',
      );
      return;
    }
    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.auth
      .resetPassword(
        this.email,
        this.resetToken,
        this.form.controls.password.value,
      )
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.isSuccess.set(true);
          setTimeout(() => void this.router.navigate(['/login']), 1500);
        },
        error: (httpError: { message?: string }) =>
          this.errorMessage.set(
            httpError.message || 'This reset link is invalid or has expired.',
          ),
      });
  }
}