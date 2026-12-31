import { inject } from '@angular/core';
import {
  ActivatedRouteSnapshot,
  CanActivateFn,
  CanActivateChildFn,
  Router
} from '@angular/router';
import { AuthService } from './auth.service';
import { navigationFor } from '../../shared/navigation';

function checkWorkspace(route: ActivatedRouteSnapshot) {
  const auth = inject(AuthService);
  const router = inject(Router);
  const session = auth.activeSession();

  if (!session) return router.parseUrl('/login');

  if (session.mustChangePassword)
    return router.parseUrl('/change-password');

  if (session.user.role === 'registereduser')
    return router.parseUrl('/my-account');

  const role = route.pathFromRoot
    .find(r => r.paramMap.has('role'))
    ?.paramMap.get('role');

  const page = route.paramMap.get('page');

  if (
    role !== session.user.role ||
    (page && !navigationFor(session.user.role).some(item => item.path === page))
  ) {
    return router.createUrlTree([
      '/workspace', session.user.role, 'dashboard'
    ]);
  }

  return true;
}

export const workspaceGuard: CanActivateFn =
  route => checkWorkspace(route);

export const workspaceChildGuard: CanActivateChildFn =
  route => checkWorkspace(route);

export const signedInGuard: CanActivateFn = () =>
  inject(AuthService).activeSession()
    ? true
    : inject(Router).parseUrl('/login');

export const myAccountGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const session = auth.activeSession();

  if (!session) return router.parseUrl('/login');
  if (session.mustChangePassword)
    return router.parseUrl('/change-password');

  if (session.user.role !== 'registereduser') {
    return router.createUrlTree([
      '/workspace', session.user.role, 'dashboard'
    ]);
  }

  return true;
};