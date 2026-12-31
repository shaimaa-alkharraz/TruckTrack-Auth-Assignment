import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { map, Observable } from 'rxjs';
import { WorkspaceRole } from '../../shared/navigation';
import { environment } from '../../../environments/environment';

export interface AuthUser {
  id: number;
  email: string;
  fullName: string;
  role: WorkspaceRole;
}

export interface AuthSession {
  token: string;
  expiresAt: string;
  user: AuthUser;
  mustChangePassword: boolean;
}

export interface RegisterRequest {
  fullName: string;
  email: string;
  phoneNumber: string;
  password: string;
  confirmPassword: string;
}

export interface ResetPasswordRequest {
  email: string;
  token: string;
  newPassword: string;
  confirmPassword: string;
}

export interface AuthMessage {
  message: string;
}

const STORAGE_KEY = 'trucktrack.auth.v1';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly state = signal<AuthSession | null>(this.restore());
  private readonly apiUrl = `${environment.apiUrl}/auth`;
  readonly session = this.state.asReadonly();
  private expiryTimer?: ReturnType<typeof setTimeout>;

  constructor() {
    this.scheduleExpiry();
  }

  register(dto: RegisterRequest): Observable<AuthMessage> {
    return this.http.post<AuthMessage>(`${this.apiUrl}/register`, dto);
  }

  forgotPassword(email: string): Observable<AuthMessage> {
    return this.http.post<AuthMessage>(
      `${this.apiUrl}/forgot-password`, { email: email.trim() }
    );
  }

  resetPassword(dto: ResetPasswordRequest): Observable<AuthMessage> {
    return this.http.post<AuthMessage>(
      `${this.apiUrl}/reset-password`, dto
    );
  }

  login(email: string, password: string): Observable<AuthSession> {
    return this.http.post<unknown>(
      `${this.apiUrl}/login`, { email, password }
    ).pipe(
      map(response => {
        const session = this.parse(response);
        this.state.set(session);
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
        this.scheduleExpiry();
        return session;
      })
    );
  }

  activeSession(): AuthSession | null {
    const value = this.state();
    return value && Date.parse(value.expiresAt) > Date.now()
      ? value
      : null;
  }

  changePassword(currentPassword: string, newPassword: string, confirmPassword: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/change-password`, {
      currentPassword, newPassword, confirmPassword
    });
  }

  updateFullName(fullName: string): void {
    const current = this.state();
    if (!current) return;

    const updated: AuthSession = {
      ...current,
      user: { ...current.user, fullName }
    };

    this.state.set(updated);
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(updated));
  }

  logout(): void {
    clearTimeout(this.expiryTimer);
    this.state.set(null);
    sessionStorage.removeItem(STORAGE_KEY);
    void this.router.navigateByUrl('/login');
  }

  private scheduleExpiry(): void {
    clearTimeout(this.expiryTimer);
    const value = this.state();
    if (!value) return;

    const remaining = Date.parse(value.expiresAt) - Date.now();
    if (remaining <= 0) {
      this.logout();
      return;
    }

    this.expiryTimer = setTimeout(
      () => this.scheduleExpiry(),
      Math.min(remaining, 2147483647)
    );
  }

  private restore(): AuthSession | null {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);
      if (!raw) return null;
      return this.parse(JSON.parse(raw));
    } catch {
      sessionStorage.removeItem(STORAGE_KEY);
      return null;
    }
  }

  private parse(value: unknown): AuthSession {
    if (!value || typeof value !== 'object') {
      throw new Error('Invalid login response.');
    }

    const data = value as Record<string, unknown>;

    const user = (data['user'] ?? {
      id: data['userId'],
      email: data['email'],
      fullName: data['fullName'],
      role: data['role']
    }) as Record<string, unknown>;

    const token = data['token'] ?? data['accessToken'];
    const expiresAt = data['expiresAt'];
    const role = typeof user?.['role'] === 'string'
      ? user['role'].toLowerCase()
      : '';
    const mustChange = data['mustChangePassword'] ?? user?.['mustChangePassword'];

    if (
      typeof token !== 'string' || !token ||
      typeof expiresAt !== 'string' ||
      !Number.isFinite(Date.parse(expiresAt)) ||
      Date.parse(expiresAt) <= Date.now() ||
      !user ||
      typeof user['id'] !== 'number' ||
      typeof user['email'] !== 'string' ||
      typeof user['fullName'] !== 'string' ||
      typeof mustChange !== 'boolean' ||
      (role !== 'admin' &&
       role !== 'dispatcher' &&
       role !== 'driver' &&
       role !== 'registereduser')
    ) {
      throw new Error('Unexpected login response. Check the API response contract in Swagger.');
    }

    let effectiveExpiry = Date.parse(expiresAt);

    try {
      const part = token.split('.')[1];
      const decoded = JSON.parse(
        atob(part.replace(/-/g, '+').replace(/_/g, '/'))
      );

      const claimRole = decoded.role ??
        decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

      if (typeof claimRole !== 'string' || claimRole.toLowerCase() !== role) {
        throw new Error();
      }

      if (typeof decoded.exp === 'number') {
        if (decoded.exp * 1000 <= Date.now()) throw new Error();

        effectiveExpiry = Math.min(
          effectiveExpiry, decoded.exp * 1000
        );
      }
    } catch {
      throw new Error('Invalid or unexpected JWT claims.');
    }

    return {
      token,
      expiresAt: new Date(effectiveExpiry).toISOString(),
      user: {
        id: user['id'],
        email: user['email'],
        fullName: user['fullName'],
        role
      },
      mustChangePassword: mustChange
    };
  }
}

export function authError(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if ([0, 502, 504].includes(error.status))
      return 'Cannot connect to TruckTrack API. Check that the API is running.';

    if (error.status === 401)
      return 'Invalid email or password.';

    if (error.status === 403)
      return 'Access denied. Check that your account is active.';

    if (error.status === 409)
      return 'Email is already registered.';

    if (error.status === 400)
      return 'Please check the submitted details and try again.';

    return `Request failed (${error.status}). Please try again.`;
  }

  return error instanceof Error
    ? error.message
    : 'Something went wrong.';
}