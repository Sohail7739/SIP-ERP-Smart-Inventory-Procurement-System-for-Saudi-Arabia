import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { tap, filter, map } from 'rxjs/operators';
import { LoginResponse } from './models/auth.models';
import { Observable } from 'rxjs';
import { HttpResponse } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  constructor(private api: ApiService) { }

  login(username: string, password: string): Observable<LoginResponse> {
    return this.api
      .post<LoginResponse>('/v1/auth/login', { username, password })
      .pipe(
        filter((event: any): event is HttpResponse<LoginResponse> => event instanceof HttpResponse),
        map((response) => response.body as LoginResponse),
        tap((res) => localStorage.setItem('token', res.token))
      );
  }

  logout() {
    localStorage.removeItem('token');
  }

  isAuthenticated() {
    return !!localStorage.getItem('token');
  }
}
