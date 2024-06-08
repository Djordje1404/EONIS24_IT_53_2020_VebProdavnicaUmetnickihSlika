import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, map, throwError } from 'rxjs';
import { LocalStorageService } from './local-storage.service';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private baseUrl = 'http://localhost:7171/api/Auth';
  private redirectUrl: string | null = null;

  constructor(
    private http: HttpClient,
    private router: Router,
    private localStorageService: LocalStorageService,
  ) {}

  register(user: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/register`, user).pipe(
      map(response => {
        console.log('Registration response: ', response);
        return response;
      }),
      catchError((error) => {
        console.error('Registration error: ', error);
        return throwError(error);
      })
    );
  }

  login(username: string, password: string): Observable<void> {
    return this.http.post<{ token: string }>(`${this.baseUrl}/login`, { username, passwordHash: password }).pipe(
      map(response => {
        this.localStorageService.setItem('token', response.token);
        if (this.redirectUrl) {
          this.router.navigate([this.redirectUrl]); // Preusmeri na sačuvani URL
          this.redirectUrl = null; // Resetuj URL za preusmeravanje
        } else {
          this.router.navigate(['/']);
        }
      }),
      catchError((error) => {
        console.error('Login error: ', error);
        return throwError(error);
      })
    );
  }

  logout(): void {
    this.localStorageService.removeItem('token');
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!this.localStorageService.getItem('token');
  }

  getToken(): string | null {
    const token = this.localStorageService.getItem('token');
    console.log('Retrieved token from localStorage:', token);
    return this.localStorageService.getItem('token');
  }

  setRedirectUrl(url: string): void {
    this.redirectUrl = url;
  }

  getRedirectUrl(): string | null {
    return this.redirectUrl;
  }

  isAdmin(): boolean {
    const token = this.getToken();
    if (!token) return false;
  
    const tokenPayload = JSON.parse(atob(token.split('.')[1]));
    console.log('Token payload:', tokenPayload); // Log za proveru celog payload-a
  
    // Provera za Admin rolu koristeći odgovarajući ključ iz token payload-a
    return tokenPayload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] === 'Admin';
  }
}