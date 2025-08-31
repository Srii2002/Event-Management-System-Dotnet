import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
 
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule,CommonModule],
  templateUrl: './login.html',
  styleUrls:['./login.css']
})
export class LoginComponent {
  email = '';
  password = '';
  message = '';
 
  constructor(private auth: AuthService, private router: Router) {}
 
  login() {
    this.auth.login(this.email, this.password).subscribe({
      next: (res) => {
        this.auth.setToken(res.token);
        this.message = '✅ Login successful!';
 
        const role = this.auth.getRole();
        if (role === 'Admin') {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/user-home']);
        }
      },
      error: () => {
        this.message = '❌ Login failed. Check credentials.';
      }
    });
  }
}