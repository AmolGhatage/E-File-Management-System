
import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const roleGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const token = localStorage.getItem('token');

  if (!token) {
    return router.createUrlTree(['/login']);
  }

  try {
    const parts = token.split('.');

    if (parts.length !== 3) {
      localStorage.removeItem('token');
      return router.createUrlTree(['/login']);
    }

    const payload = JSON.parse(atob(parts[1]));
    const expiry = payload.exp;

    if (typeof expiry !== 'number' || expiry * 1000 <= Date.now()) {
      localStorage.removeItem('token');
      return router.createUrlTree(['/login']);
    }

    const role =
      payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

    const allowedRoles = route.data?.['roles'];

    if (!Array.isArray(allowedRoles)) {
      return router.createUrlTree(['/dashboard']);
    }

    if (typeof role === 'string' && allowedRoles.includes(role)) {
      return true;
    }

    return router.createUrlTree(['/dashboard']);
  } catch {
    localStorage.removeItem('token');
    return router.createUrlTree(['/login']);
  }
};
