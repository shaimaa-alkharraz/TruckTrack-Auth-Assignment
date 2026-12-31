import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth.service';
import { environment } from '../../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const apiUrl = environment.apiUrl;

  // Only attach credentials to the application's own API, never third-party URLs.
  if (!request.url.startsWith(`${apiUrl}`) || request.url === `${apiUrl}/auth/login`) return next(request);
  const auth = inject(AuthService);
  const session = auth.activeSession();
  if (!session && auth.session()) auth.logout();
  const secured = session ? request.clone({ setHeaders: { Authorization: `Bearer ${session.token}` } }) : request;
  return next(secured).pipe(catchError(error => {
    if (error instanceof HttpErrorResponse && error.status === 401 && session && auth.session()?.token === session.token) auth.logout();
    return throwError(() => error);
  }));
};
