import { patchState, signalStore, withMethods, withState } from '@ngrx/signals';
import { inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, tap, throwError } from 'rxjs';

export interface User {
    id: string;
    email: string;
    displayName: string;
}

export interface AuthState {
    user: User | null;
    accessToken: string | null;
    refreshToken: string | null;
    isAuthenticated: boolean;
    isLoading: boolean;
    error: string | null;
}

const initialState: AuthState = {
    user: null,
    accessToken: localStorage.getItem('access_token'),
    refreshToken: localStorage.getItem('refresh_token'),
    isAuthenticated: !!localStorage.getItem('access_token'),
    isLoading: false,
    error: null
};

export const AuthStore = signalStore(
    { providedIn: 'root' },
    withState(initialState),
    withMethods((store, http = inject(HttpClient), router = inject(Router)) => ({
        login(credentials: any) {
            patchState(store, { isLoading: true, error: null });
            return http.post<any>('/api/auth/login', credentials).pipe(
                tap(response => {
                    localStorage.setItem('access_token', response.accessToken);
                    localStorage.setItem('refresh_token', response.refreshToken);
                    patchState(store, {
                        user: response.user,
                        accessToken: response.accessToken,
                        refreshToken: response.refreshToken,
                        isAuthenticated: true,
                        isLoading: false
                    });
                    router.navigate(['/']);
                }),
                catchError(err => {
                    patchState(store, {
                        isLoading: false,
                        error: 'Login failed. Please check your credentials.'
                    });
                    return throwError(() => err);
                })
            );
        },

        register(data: any) {
            patchState(store, { isLoading: true, error: null });
            return http.post('/api/auth/register', data).pipe(
                tap(() => {
                    patchState(store, { isLoading: false });
                    console.log('Registering...');
                    router.navigate(['/login']);
                }),
                catchError(err => {
                    console.log('Registration failed');
                    patchState(store, { isLoading: false, error: 'Registration failed.' });
                    return throwError(() => err);
                })
            );
        },

        logout() {
            const refreshToken = store.refreshToken();
            if (refreshToken) {
                http.post('/api/auth/logout', { refreshToken }).subscribe();
            }

            localStorage.removeItem('access_token');
            localStorage.removeItem('refresh_token');
            patchState(store, {
                user: null,
                accessToken: null,
                refreshToken: null,
                isAuthenticated: false
            });
            router.navigate(['/login']);
        },

        updateTokens(accessToken: string, refreshToken: string) {
            localStorage.setItem('access_token', accessToken);
            localStorage.setItem('refresh_token', refreshToken);
            patchState(store, { accessToken, refreshToken });
        }
    }))
);
