import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject, Injector } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthStore } from '../stores/auth.store';
import { HttpClient } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const injector = inject(Injector);
    const http = inject(HttpClient);

    const authStore = injector.get(AuthStore);
    const token = authStore.accessToken();

    const baseUrl = 'http://localhost:5200';

    // Prepend baseUrl if it's an API call (starts with /api)
    const url = req.url.startsWith('/') ? `${baseUrl}${req.url}` : req.url;

    req = req.clone({
        url: url,
        setHeaders: token ? { Authorization: `Bearer ${token}` } : {}
    });

    console.log(`Intercepted request to: ${req.url}`);

    return next(req).pipe(
        catchError((error: HttpErrorResponse) => {
            // Handle 401 Unauthorized
            if (error.status === 401 && !req.url.includes('auth/login') && !req.url.includes('auth/refresh')) {
                const refreshToken = authStore.refreshToken();

                if (refreshToken) {
                    return http.post<any>(`${baseUrl}/api/auth/refresh`, { refreshToken }).pipe(
                        switchMap(response => {
                            authStore.updateTokens(response.accessToken, response.refreshToken);
                            const newReq = req.clone({
                                url: url,
                                setHeaders: { Authorization: `Bearer ${response.accessToken}` }
                            });
                            return next(newReq);
                        }),
                        catchError(refreshErr => {
                            authStore.logout();
                            return throwError(() => refreshErr);
                        })
                    );
                } else {
                    authStore.logout();
                }
            }
            return throwError(() => error);
        })
    );
};
