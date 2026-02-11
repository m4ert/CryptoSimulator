import { ApplicationConfig, provideExperimentalZonelessChangeDetection, ErrorHandler } from '@angular/core';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { routes } from './app.routes';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { GlobalErrorHandler } from './core/handlers/error.handler';

export const appConfig: ApplicationConfig = {
    providers: [
        // Enable Zoneless change detection (Angular 18+)
        // This is the KEY configuration for maximum performance
        provideExperimentalZonelessChangeDetection(),

        // Router with lazy loading support
        provideRouter(routes),

        // Modern HTTP client with fetch API backend and Auth Interceptor
        provideHttpClient(
            withFetch(),
            withInterceptors([authInterceptor])
        ),

        // Global Error Handler
        { provide: ErrorHandler, useClass: GlobalErrorHandler }
    ]
};
