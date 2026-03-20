import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthStore } from '../../../core/stores/auth.store';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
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
