
import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const authGuard: CanActivateFn = () => {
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

    return true;
  } catch {
    localStorage.removeItem('token');
    return router.createUrlTree(['/login']);
  }
};
