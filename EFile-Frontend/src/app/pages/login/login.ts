import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email = '';
  password = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  login() {

    this.authService.login(this.email, this.password).subscribe({

      next: (response) => {
        console.log('Login successful:', response);

        localStorage.setItem('token', response.token);

        this.router.navigate(['/dashboard']);
      },

      error: (error) => {
        console.error('Login failed:', error);
      }

    });

  }
}