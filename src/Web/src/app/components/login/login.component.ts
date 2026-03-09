import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';

@Component({
    selector: 'app-login',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './login.component.html',
    styleUrl: './login.component.css'
})
export class LoginComponent {
    email = signal('admin@retailpricing.com');
    password = signal('Admin123!');
    isLoading = signal(false);
    errorMessage = signal<string | null>(null);

    constructor(private authService: AuthService) { }

    onLogin() {
        this.isLoading.set(true);
        this.errorMessage.set(null);

        this.authService.login({ email: this.email(), password: this.password() }).subscribe({
            next: () => this.isLoading.set(false),
            error: (err) => {
                this.isLoading.set(false);
                this.errorMessage.set(err.error?.message || 'Authentication failed');
            }
        });
    }
}
