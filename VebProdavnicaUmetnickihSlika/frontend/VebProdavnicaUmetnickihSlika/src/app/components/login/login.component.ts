import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { NavbarComponent } from '../navbar/navbar.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, MatInputModule, FormsModule, RouterModule, NavbarComponent],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  username: string = '';
  password: string = '';
  errorMessage: string = '';
  successMessage: string = '';

  constructor(private authService: AuthService, private router: Router) {}

  login(): void {
    const loginData = { username: this.username, passwordHash: this.password };
    console.log('Sending login request with:', loginData);
    this.authService.login(this.username, this.password).subscribe(
      () => {
        //Prijava je uspešna, AuthService se brine o preusmeravanju
      },
      (error: any) => {
        console.error('Login error: ', error);
        if (error.error) {
          console.error('Error details: ', error.error);
        }
        this.errorMessage = 'Invalid username or password';
      }
    );
  }
}
