import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap, catchError } from 'rxjs/operators';
import { throwError } from 'rxjs';

export interface User {
    fullName: string;
    email: string;
    role: string;
}

export interface AuthResponse {
    token: string;
    user: User;
}

@Injectable({
    providedIn: 'root',
})
export class AuthService {
    private apiUrl = 'https://localhost:7097/api/auth';

    private userSignal = signal<User | null>(null);
    private tokenSignal = signal<string | null>(null);

    user = computed(() => this.userSignal());
    isAuthenticated = computed(() => !!this.tokenSignal());

    constructor(private http: HttpClient, private router: Router) {
        const savedToken = localStorage.getItem('token');
        const savedUser = localStorage.getItem('user');
        if (savedToken && savedUser) {
            this.tokenSignal.set(savedToken);
            this.userSignal.set(JSON.parse(savedUser));
        }
    }

    login(credentials: any) {
        return this.http.post<AuthResponse>(`${this.apiUrl}/login`, credentials).pipe(
            tap(res => {
                this.tokenSignal.set(res.token);
                this.userSignal.set(res.user);
                localStorage.setItem('token', res.token);
                localStorage.setItem('user', JSON.stringify(res.user));
                this.router.navigate(['/']);
            }),
            catchError(err => throwError(() => err))
        );
    }

    logout() {
        this.tokenSignal.set(null);
        this.userSignal.set(null);
        localStorage.clear();
        sessionStorage.clear();
        this.router.navigate(['/login']);
    }

    getToken() {
        return this.tokenSignal();
    }
}
