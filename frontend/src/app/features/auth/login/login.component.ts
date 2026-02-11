import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthStore } from '../../../core/stores/auth.store';

@Component({
    selector: 'app-login',
    standalone: true,
    imports: [ReactiveFormsModule, RouterLink],
    template: `
    <div class="auth-container">
      <div class="auth-card">
        <h2>Welcome Back</h2>
        <p class="subtitle">Sign in to monitor your assets</p>
        
        <form [formGroup]="loginForm" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label for="email">Email</label>
            <input id="email" type="email" formControlName="email" placeholder="Enter your email">
          </div>
          
          <div class="form-group">
            <label for="password">Password</label>
            <input id="password" type="password" formControlName="password" placeholder="Enter your password">
          </div>

          <div class="form-actions">
            <button type="submit" [disabled]="loginForm.invalid || authStore.isLoading()">
              @if (authStore.isLoading()) {
                Loading...
              } @else {
                Sign In
              }
            </button>
          </div>

          @if (authStore.error()) {
            <div class="error-message">
              {{ authStore.error() }}
            </div>
          }

          <div class="footer-links">
            <p>Don't have an account? <a routerLink="/register">Sign up</a></p>
          </div>
        </form>
      </div>
    </div>
  `,
    styles: [`
    .auth-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 80vh;
      padding: 1rem;
    }
    
    .auth-card {
      background: rgba(30, 30, 40, 0.8);
      backdrop-filter: blur(10px);
      border: 1px solid rgba(255, 255, 255, 0.1);
      border-radius: 12px;
      padding: 2.5rem;
      width: 100%;
      max-width: 400px;
      box-shadow: 0 4px 20px rgba(0, 0, 0, 0.3);
    }
    
    h2 {
      margin: 0 0 0.5rem;
      text-align: center;
      color: #fff;
    }
    
    .subtitle {
      text-align: center;
      color: #aaa;
      margin-bottom: 2rem;
    }
    
    .form-group {
      margin-bottom: 1.25rem;
    }
    
    label {
      display: block;
      margin-bottom: 0.5rem;
      color: #ddd;
      font-size: 0.9rem;
    }
    
    input {
      width: 100%;
      padding: 0.75rem;
      border-radius: 6px;
      border: 1px solid rgba(255, 255, 255, 0.2);
      background: rgba(0, 0, 0, 0.2);
      color: #fff;
      font-size: 1rem;
      transition: all 0.2s;
    }
    
    input:focus {
      outline: none;
      border-color: #64ffda;
      box-shadow: 0 0 0 2px rgba(100, 255, 218, 0.1);
    }
    
    button {
      width: 100%;
      padding: 0.75rem;
      border: none;
      border-radius: 6px;
      background: #64ffda;
      color: #0a192f;
      font-weight: 600;
      font-size: 1rem;
      cursor: pointer;
      transition: opacity 0.2s;
    }
    
    button:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }
    
    .error-message {
      margin-top: 1rem;
      padding: 0.75rem;
      background: rgba(255, 80, 80, 0.1);
      border: 1px solid rgba(255, 80, 80, 0.3);
      border-radius: 6px;
      color: #ff5050;
      text-align: center;
      font-size: 0.9rem;
    }
    
    .footer-links {
      margin-top: 1.5rem;
      text-align: center;
      font-size: 0.9rem;
      color: #aaa;
    }
    
    a {
      color: #64ffda;
      text-decoration: none;
    }
    
    a:hover {
      text-decoration: underline;
    }
  `]
})
export class LoginComponent {
    authStore = inject(AuthStore);
    fb = inject(FormBuilder);

    loginForm = this.fb.group({
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required]]
    });

    onSubmit() {
        if (this.loginForm.valid) {
            this.authStore.login(this.loginForm.value).subscribe({
            next: () => console.log('Logged successfully'),
            error: (err) => console.error('Unhandled error:', err)
          });
        }
    }
}
