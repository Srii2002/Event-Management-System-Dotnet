import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';
 
@Component({
  selector: 'app-register',
  templateUrl: './register.html',
  styleUrls: ['./register.css'],
  standalone: true,
  imports: [FormsModule]
})
export class RegisterComponent {
  fullName = '';
  email = '';
  password = '';
  message = '';
 
  constructor(private auth: AuthService, private router: Router) {}
 
  register() {
    this.auth.register(this.fullName, this.email, this.password).subscribe({
      next: () => {
        this.message = "Registration successful! Redirecting to login...";
        setTimeout(() => {
          this.router.navigate(['/login']);   // ✅ Redirect to login page
        }, 1500);  // waits 1.5s so user can read the message
      },
      error: () => {
        this.message = "Failed to register. Try again.";
      }
    });
  }
}
 