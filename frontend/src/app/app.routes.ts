import { Routes } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthStore } from './core/stores/auth.store';
import { PriceDashboardComponent } from './ui/organisms/price-dashboard/price-dashboard.component';
import { LoginComponent } from './features/auth/login/login.component';
import { RegisterComponent } from './features/auth/register/register.component';
import { WatchlistComponent } from './features/watchlist/watchlist.component';

const authGuard = () => {
    const store = inject(AuthStore);
    const router = inject(Router);

    if (store.isAuthenticated()) {
        return true;
    }

    router.navigate(['/login']);
    return false;
};

export const routes: Routes = [
    {
        path: '',
        component: PriceDashboardComponent,
        title: 'Crypto Price Monitor',
        canActivate: [authGuard]
    },
    {
        path: 'watchlist',
        component: WatchlistComponent,
        title: 'My Watchlist',
        canActivate: [authGuard]
    },
    {
        path: 'login',
        component: LoginComponent,
        title: 'Sign In'
    },
    {
        path: 'register',
        component: RegisterComponent,
        title: 'Create Account'
    },
    {
        path: '**',
        redirectTo: ''
    }
];
