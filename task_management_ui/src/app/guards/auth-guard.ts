import { CanActivateFn, Router } from '@angular/router';

export const authGuard: CanActivateFn = (route, state) => {

  const token = localStorage.getItem('token');
  const role = localStorage.getItem('role');

  const router = new Router();

  if (!token) {
    window.location.href = '/login';
    return false;
  }

  if (route.data?.['role'] && route.data['role'] !== role) {
    window.location.href = '/login';
    return false;
  }

  return true;
};