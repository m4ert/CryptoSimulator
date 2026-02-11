import { Component, inject } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthStore } from './core/stores/auth.store';
import { ToastService } from './core/services/toast.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <main class="app-container">
      @if (authStore.isAuthenticated()) {
        <nav class="navbar">
          <div class="nav-brand">
            <span class="logo">⚡</span>
            <span class="brand-text">CryptoMonitor</span>
          </div>
          
          <div class="nav-links">
            <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{exact: true}">Dashboard</a>
            <a routerLink="/watchlist" routerLinkActive="active">Watchlist</a>
          </div>

          <div class="user-menu">
            <span class="user-name">{{ authStore.user()?.displayName }}</span>
            <button class="logout-btn" (click)="authStore.logout()">Sign Out</button>
          </div>
        </nav>
      }

      <div class="content">
        <router-outlet />
      </div>

      <!-- Toast Container -->
      <div class="toast-container">
        @for (toast of toastService.toasts(); track toast.id) {
          <div class="toast" [class]="toast.type" (click)="toastService.remove(toast.id)">
            {{ toast.message }}
          </div>
        }
      </div>
    </main>
  `,
  styles: [`
    .app-container {
      min-height: 100vh;
      background: linear-gradient(135deg, #0f0f23 0%, #1a1a3e 50%, #0d0d1f 100%);
      display: flex;
      flex-direction: column;
    }

    .navbar {
      background: rgba(10, 25, 47, 0.85);
      backdrop-filter: blur(10px);
      padding: 1rem 2rem;
      display: flex;
      justify-content: space-between;
      align-items: center;
      border-bottom: 1px solid rgba(255, 255, 255, 0.05);
      position: sticky;
      top: 0;
      z-index: 100;
    }

    .nav-brand {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 1.25rem;
      font-weight: 700;
      color: #64ffda;
    }

    .nav-links {
      display: flex;
      gap: 2rem;
    }

    .nav-links a {
      color: #8892b0;
      text-decoration: none;
      font-weight: 500;
      transition: color 0.2s;
      padding: 0.5rem 0;
      border-bottom: 2px solid transparent;
    }

    .nav-links a:hover, .nav-links a.active {
      color: #fff;
    }

    .nav-links a.active {
      border-bottom-color: #64ffda;
    }

    .user-menu {
      display: flex;
      align-items: center;
      gap: 1.5rem;
    }

    .user-name {
      color: #e6f1ff;
      font-size: 0.9rem;
    }

    .logout-btn {
      background: transparent;
      border: 1px solid rgba(255, 255, 255, 0.2);
      color: #fff;
      padding: 0.4rem 1rem;
      border-radius: 4px;
      cursor: pointer;
      font-size: 0.85rem;
      transition: all 0.2s;
    }

    .logout-btn:hover {
      background: rgba(255, 255, 255, 0.1);
      border-color: #fff;
    }

    .content {
      flex: 1;
      padding: 0;
    }

    /* Toasts */
    .toast-container {
      position: fixed;
      bottom: 2rem;
      right: 2rem;
      z-index: 1000;
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
    }

    .toast {
      padding: 1rem 1.5rem;
      border-radius: 8px;
      color: #fff;
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.3);
      animation: slideIn 0.3s ease-out;
      cursor: pointer;
      min-width: 300px;
    }

    .toast.success { background: rgba(20, 180, 100, 0.9); }
    .toast.error { background: rgba(255, 80, 80, 0.9); }
    .toast.warning { background: rgba(255, 170, 50, 0.9); }
    .toast.info { background: rgba(50, 100, 255, 0.9); }

    @keyframes slideIn {
      from { transform: translateX(100%); opacity: 0; }
      to { transform: translateX(0); opacity: 1; }
    }
  `]
})
export class AppComponent {
  authStore = inject(AuthStore);
  toastService = inject(ToastService);
}
