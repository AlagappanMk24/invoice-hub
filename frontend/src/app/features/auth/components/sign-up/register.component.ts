import { Component, inject, signal } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  readonly form = this.fb.group({
    fullName: [
      '',
      [Validators.required, Validators.minLength(2), Validators.maxLength(120)],
    ],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: [''],
    password: [
      '',
      [
        Validators.required,
        Validators.minLength(12),
        Validators.maxLength(128),
      ],
    ],
    confirmPassword: ['', [Validators.required]],
  });
  readonly isSubmitting = signal(false);
  readonly errorMessage = signal('');
  readonly success = signal('');
  readonly isPasswordVisible = signal(false);
  readonly isConfirmPasswordVisible = signal(false);
  readonly passwordStrength = signal(0);

  togglePasswordVisibility(): void {
    this.isPasswordVisible.update((visible) => !visible);
  }

  toggleConfirmPasswordVisibility(): void {
    this.isConfirmPasswordVisible.update((visible) => !visible);
  }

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
    const score = [
      value.length >= 12,
      /[a-z]/.test(value) && /[A-Z]/.test(value),
      /\d/.test(value),
      /[^A-Za-z0-9]/.test(value),
    ].filter(Boolean).length;
    this.passwordStrength.set(score);
  }

  onRegisterSubmit(): void {
    if (
      this.form.invalid ||
      this.form.controls.password.value !==
        this.form.controls.confirmPassword.value
    ) {
      this.form.markAllAsTouched();
      if (
        this.form.controls.password.value !==
        this.form.controls.confirmPassword.value
      )
        this.errorMessage.set('Passwords do not match.');
      return;
    }
    this.isSubmitting.set(true);
    this.errorMessage.set('');
    const { confirmPassword: _confirm, ...registerRequest } =
      this.form.getRawValue();
    this.auth
      .register(registerRequest)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: (registerResponse) => {
          this.success.set(
            registerResponse.message ||
              'Your account is ready. Sign in to continue.',
          );
          setTimeout(() => void this.router.navigate(['/login']), 1200);
        },
        error: (httpError: { message?: string }) =>
          this.errorMessage.set(
            httpError.message ||
              'We could not create your account. Please try again.',
          ),
      });
  }
}
