import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService, authError } from '../../../core/auth/auth.service';

const passwordsMatch: ValidatorFn = (control: AbstractControl) =>
  control.get('newPassword')?.value === control.get('confirmPassword')?.value
    ? null : { passwordMismatch: true };

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './reset-password.html',
  styleUrls: ['../login/login.scss', './reset-password.scss']
})
export class ResetPassword {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly email = this.route.snapshot.queryParamMap.get('email') ?? '';
  private readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';
  readonly invalidLink = !this.email || !/^[a-fA-F0-9]{64}$/.test(this.token);

  readonly loading = signal(false);
  readonly error = signal('');
  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    newPassword: ['', [Validators.required, Validators.minLength(12)]],
    confirmPassword: ['', Validators.required]
  }, { validators: passwordsMatch });

  submit(): void {
    if (this.loading() || this.invalidLink) return;

    this.form.markAllAsTouched();
    this.error.set('');

    if (this.form.invalid) return;

    this.loading.set(true);

    this.auth.resetPassword({
      email: this.email,
      token: this.token,
      ...this.form.getRawValue()
    })
    .pipe(finalize(() => this.loading.set(false)))
    .subscribe({
      next: () => {
        void this.router.navigate(['/login'], {
          queryParams: { reset: '1' }
        });
      },
      error: error => this.error.set(
        error instanceof HttpErrorResponse && error.status === 400
          ? 'Invalid or expired reset link. Request a new link and try again.'
          : authError(error)
      )
    });
  }
}