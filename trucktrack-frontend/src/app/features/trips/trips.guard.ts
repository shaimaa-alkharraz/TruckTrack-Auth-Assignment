import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

export const tripManagerGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const session = auth.activeSession();
  if (!session) return router.parseUrl('/login');
  return session.user.role === 'admin' || session.user.role === 'dispatcher'
    ? true
    : router.createUrlTree(['/workspace', session.user.role, 'dashboard']);
};
