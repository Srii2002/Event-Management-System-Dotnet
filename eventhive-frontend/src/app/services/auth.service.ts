import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { Observable } from 'rxjs';
import { tap } from 'rxjs';

import { environment } from '../../environments/environment';
import { jwtDecode } from 'jwt-decode';
 
@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = `${environment.apiUrl}/Auth`;
 
  constructor(private http: HttpClient) {}
 
 login(email: string, password: string): Observable<any> {
  return this.http.post<any>(`${this.apiUrl}/login`, { email, password })
    .pipe(
      tap(res => {
        if (res && res.token) {
          this.setToken(res.token);   // ✅ save token to localStorage
        }
      })
    );
}
 
  register(fullName: string, email: string, password: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, { fullName, email, password });
  }
 
  setToken(token: string): void {
    localStorage.setItem('token', token);
  }
 
  getToken(): string | null {
    return localStorage.getItem('token');
  }
 
  logout(): void {
    localStorage.removeItem('token');
  }
 
  // ✅ Decode role from token
  getRole(): string | null {
    const token = this.getToken();
    if (!token) return null;
 
    try {
      const decoded: any = jwtDecode(token);
      return decoded.role || decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
    } catch {
      return null;
    }
  }
}