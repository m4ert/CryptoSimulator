import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthStore } from '../../../core/stores/auth.store';

@Component({
    selector: 'app-register',
    standalone: true,
    imports: [ReactiveFormsModule, RouterLink],
    template: `
    <div class="auth-container">
      <div class="auth-card">
        <h2>Create Account</h2>
        <p class="subtitle">Join to track crypto markets</p>
        
        <form [formGroup]="registerForm" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label for="displayName">Display Name</label>
            <input id="displayName" type="text" formControlName="displayName" placeholder="How should we call you?">
          </div>

          <div class="form-group">
            <label for="email">Email</label>
            <input id="email" type="email" formControlName="email" placeholder="Enter your email">
          </div>
          
          <div class="form-group">
            <label for="password">Password</label>
            <input id="password" type="password" formControlName="password" placeholder="Create a strong password">
            <small class="hint">Must be at least 8 chars, 1 uppercase, 1 digit</small>
          </div>

          <div class="form-actions">
            <button type="submit" [disabled]="registerForm.invalid || authStore.isLoading()">
              @if (authStore.isLoading()) {
                Creating Account...
              } @else {
                Sign Up
              }
            </button>
          </div>

          @if (authStore.error()) {
            <div class="error-message">
              {{ authStore.error() }}
            </div>
          }

          <div class="footer-links">
            <p>Already have an account? <a routerLink="/login">Sign in</a></p>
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
    
    .hint {
      display: block;
      margin-top: 0.25rem;
      font-size: 0.8rem;
      color: #8892b0;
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
export class RegisterComponent {
    authStore = inject(AuthStore);
    fb = inject(FormBuilder);

    registerForm = this.fb.group({
        displayName: ['', Validators.required],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(8), Validators.pattern(/(?=.*[A-Z])/)]]
    });

    onSubmit() {
        if (this.registerForm.valid) {
          console.log("Registering...")
          this.authStore.register(this.registerForm.value).subscribe({
            next: () => console.log('Registered successfully'),
            error: (err) => console.error('Unhandled error:', err)
          });
          return;
        }

        console.log("Invalid registration");
    }
}
