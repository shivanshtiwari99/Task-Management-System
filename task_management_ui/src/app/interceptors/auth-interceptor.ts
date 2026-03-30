import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs/operators';
import { LoaderService } from '../Services/loaderservice';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
 
  const loader = inject(LoaderService); 
  const token = localStorage.getItem('token');

  loader.show();
  
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(cloned).pipe(
      finalize(() => loader.hide()) // 👈 API end
    );
  }

  return next(req).pipe(
    finalize(() => loader.hide()) // 👈 API end
  );
};