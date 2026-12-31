import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
export const adminUsersGuard: CanActivateFn = () => {
  const session = inject(AuthService).activeSession();
  const router = inject(Router);
  if (!session) return router.parseUrl('/login');
  if (session.mustChangePassword) return router.parseUrl('/change-password');
  return session.user.role === 'admin' ? true : router.createUrlTree(['/workspace', session.user.role, 'dashboard']);
};
