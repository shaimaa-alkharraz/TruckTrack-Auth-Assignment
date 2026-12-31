import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  ValidatorFn
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService, authError } from '../../../core/auth/auth.service';

const passwordsMatch: ValidatorFn = (control: AbstractControl) => {
  return control.get('password')?.value === control.get('confirmPassword')?.value
    ? null
    : { passwordMismatch: true };
};

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrls: ['../login/login.scss', './register.scss']
})
export class Register {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly error = signal('');
  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [
      Validators.required,
      Validators.pattern(/^\+?[0-9()\s-]{7,20}$/)
    ]],
    password: ['', [Validators.required, Validators.minLength(12)]],
    confirmPassword: ['', Validators.required]
  }, { validators: passwordsMatch });

  submit(): void {
    if (this.loading()) return;

    this.form.markAllAsTouched();
    this.error.set('');

    if (this.form.invalid) return;

    const dto = this.form.getRawValue();

    if (!dto.fullName.trim() || !dto.phoneNumber.trim()) {
      this.error.set('Please enter your full name and phone number.');
      return;
    }

    this.loading.set(true);

    this.auth.register({
      ...dto,
      fullName: dto.fullName.trim(),
      email: dto.email.trim(),
      phoneNumber: dto.phoneNumber.trim()
    })
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: () => {
          void this.router.navigate(['/login'], {
            queryParams: { registered: '1' }
          });
        },
        error: error => this.error.set(authError(error))
      });
  }
}