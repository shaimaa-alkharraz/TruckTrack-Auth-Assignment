import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { NavigationIcon } from '../../../shared/components/navigation-icon';
import { AuthService, authError } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, NavigationIcon, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly error = signal('');
  readonly showPassword = signal(false);

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required]
  });

  submit(): void {
    if (this.loading()) return;

    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    this.loading.set(true);
    this.error.set('');

    const { email, password } = this.form.getRawValue();

    this.auth.login(email.trim(), password)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: session => {
          this.form.controls.password.reset();

          if (session.mustChangePassword) {
            void this.router.navigateByUrl('/change-password');
          } else if (session.user.role === 'registereduser') {
            void this.router.navigateByUrl('/my-account');
          } else {
            void this.router.navigateByUrl(
              `/workspace/${session.user.role}/dashboard`
            );
          }
        },
        error: error => this.error.set(authError(error))
      });
  }
}