import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { AuthService, authError } from '../../../core/auth/auth.service';

@Component({selector:'app-change-password', standalone:true, imports:[ReactiveFormsModule], templateUrl:'./change-password.html', styleUrl:'./change-password.scss'})
export class ChangePassword {
  readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly form = this.fb.nonNullable.group({
    currentPassword: ['', Validators.required],
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required]
  });
  submit(): void {
    if (this.loading()) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) { this.error.set('Complete all fields. New password must have at least 8 characters.'); return; }
    const {currentPassword,newPassword,confirmPassword} = this.form.getRawValue();
    if (newPassword !== confirmPassword) { this.error.set('Passwords do not match.'); return; }
    if (newPassword === currentPassword) { this.error.set('Choose a different new password.'); return; }
    this.loading.set(true); this.error.set('');
    this.auth.changePassword(currentPassword,newPassword,confirmPassword).pipe(finalize(() => this.loading.set(false))).subscribe({
      next: () => { this.form.reset(); this.auth.logout(); },
      error: error => this.error.set(authError(error))
    });
  }
}
