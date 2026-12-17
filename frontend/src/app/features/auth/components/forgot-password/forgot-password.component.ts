import { Component, inject, signal } from '@angular/core';
import {
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css',
})
export class ForgotPasswordComponent {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly auth = inject(AuthService);
  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
  });
  readonly isSubmitting = signal(false);
  readonly isRequestSent = signal(false);
  readonly errorMessage = signal('');
  onForgotPasswordSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.isSubmitting.set(true);
    this.errorMessage.set('');
    this.auth
      .forgotPassword(this.form.controls.email.value)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => this.isRequestSent.set(true),
        error: (httpError: { message?: string }) =>
          this.errorMessage.set(
            httpError.message ||
              'We could not process that request. Please try again.',
          ),
      });
  }
}
