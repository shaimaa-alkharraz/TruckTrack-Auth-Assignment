import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize, switchMap } from 'rxjs';
import { AuthService, authError } from '../../core/auth/auth.service';
import { ProfileData, ProfileService, UpdateProfileRequest } from './profile.service';
import { environment } from '../../../environments/environment';

@Component({ selector: 'app-profile', standalone: true,
  imports: [ReactiveFormsModule, RouterLink], 
  templateUrl: './profile.html', 
  styleUrl: './profile.scss' 
})
export class Profile implements OnInit {
  readonly auth = inject(AuthService);
  private readonly api = inject(ProfileService);
  private readonly fb = inject(FormBuilder);
  readonly profile = signal<ProfileData | null>(null);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly uploading = signal(false);
  readonly error = signal('');
  readonly success = signal('');
  readonly imageFailed = signal(false);
  readonly role = computed(() => this.auth.session()?.user.role ?? '');
  readonly isDriver = computed(() => this.role() === 'driver');
  private readonly apiUrl = environment.apiUrl;

  readonly initials = computed(() => (this.profile()?.fullName || this.auth.session()?.user.fullName || 'User')
    .trim().split(/\s+/).slice(0, 2).map(s => s.charAt(0).toUpperCase()).join(''));

  readonly photo = computed(() => {
  const path = this.profile()?.photoUrl;

  if (!path || this.imageFailed()) return '';

  try {
    const apiOrigin = new URL(this.apiUrl).origin;
    const url = new URL(path, `${apiOrigin}/`);

    return url.origin === apiOrigin ? url.href : '';
  } catch {
    return '';
  }
});

  readonly form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(150)]],
    phoneNumber: ['', [Validators.required, Validators.maxLength(30), Validators.pattern(/^\+?[0-9]+$/)]],
    licenceNumber: ['', Validators.maxLength(50)], licenceExpiry: ['']
  });

  ngOnInit() { this.load(); }
  private apply(data: ProfileData) {
    if (!data || typeof data.fullName !== 'string' || typeof data.email !== 'string') {
      throw new Error('Unexpected profile response. Check GET /api/users/me in Swagger.');
    }
    this.profile.set(data); 
    this.auth.updateFullName(data.fullName);
    this.imageFailed.set(false);
    this.form.reset({fullName: data.fullName, phoneNumber: data.phoneNumber ?? '',
      licenceNumber: data.licenceNumber ?? '', licenceExpiry: (data.licenceExpiry ?? '').slice(0,10)});
  }

  load() {
    if (this.loading()) return;
    this.loading.set(true); this.error.set('');
    this.api.get().pipe(finalize(() => this.loading.set(false))).subscribe({
      next: data => { try { this.apply(data); } catch (e) { this.error.set(authError(e)); } },
      error: e => this.error.set(this.message(e))
    });
  }

  save() {
    if (this.saving() || this.uploading() || !this.profile()) return;
    this.form.markAllAsTouched(); this.error.set(''); this.success.set('');
    const v = this.form.getRawValue();
    if (this.form.invalid || !v.fullName.trim()) { this.error.set('Enter a valid name and phone number.'); return; }
    const body: UpdateProfileRequest = {fullName:v.fullName.trim(), phoneNumber:v.phoneNumber.trim()};
    if (this.isDriver()) {
      body.licenceNumber = v.licenceNumber.trim() || null;
      body.licenceExpiry = v.licenceExpiry || null;
    }
    this.saving.set(true);
    this.api.update(body).pipe(switchMap(() => this.api.get()), finalize(() => this.saving.set(false))).subscribe({
      next: data => {try { this.apply(data); this.success.set('Profile saved.'); } catch(e) {this.error.set(authError(e));}},
      error: e => this.error.set(this.message(e))
    });
  }

  upload(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0]; input.value = '';
    if (!file || this.uploading() || this.saving() || !this.profile()) return;
    this.error.set(''); this.success.set('');
    if (!['image/jpeg','image/png','image/webp'].includes(file.type) || file.size > 5 * 1024 * 1024 || file.size === 0) {
      this.error.set('Choose a JPG, PNG or WEBP image up to 5 MB.'); return;
    }
    this.uploading.set(true);
    this.api.upload(file).pipe(switchMap(() => this.api.get()), finalize(() => this.uploading.set(false))).subscribe({
      next: data => {try { this.apply(data); this.success.set('Profile photo updated.'); } catch(e) {this.error.set(authError(e));}},
      error: e => this.error.set(this.message(e))
    });
  }

  private message(e: unknown): string {
    if (e instanceof HttpErrorResponse) {
      const b = e.error;
      if (typeof b?.message === 'string') return b.message;
      if (b?.errors && typeof b.errors === 'object') return Object.values(b.errors).flat().join(' ');
      if (typeof b?.detail === 'string') return b.detail;
    }
    return authError(e);
  }
}
