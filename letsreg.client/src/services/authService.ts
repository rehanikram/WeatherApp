import type { RegisterRequest, LoginRequest, AuthResponse, UserInfo, ChangePasswordRequest } from '../types/auth';

const API_BASE_URL = import.meta.env.VITE_API_URL || '/api/Auth';

class AuthServiceClass {
    private readonly TOKEN_KEY = 'authToken';
    private readonly USER_EMAIL_KEY = 'userEmail';
    private readonly USER_ROLES_KEY = 'userRoles';

    async register(request: RegisterRequest): Promise<AuthResponse> {
        const response = await fetch(`${API_BASE_URL}/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(request)
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Registration failed');
        }

        const data: AuthResponse = await response.json();
        this.saveAuthData(data);
        return data;
    }

    async login(request: LoginRequest): Promise<AuthResponse> {
        const response = await fetch(`${API_BASE_URL}/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(request)
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Login failed');
        }

        const data: AuthResponse = await response.json();
        this.saveAuthData(data);
        return data;
    }

    async getCurrentUser(): Promise<UserInfo> {
        const token = this.getToken();
        if (!token) {
            throw new Error('No authentication token found');
        }

        const response = await fetch(`${API_BASE_URL}/me`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        if (!response.ok) {
            if (response.status === 401) {
                this.logout();
                throw new Error('Session expired. Please login again.');
            }
            throw new Error('Failed to fetch user info');
        }

        return response.json();
    }

    async changePassword(request: ChangePasswordRequest): Promise<void> {
        const token = this.getToken();
        if (!token) {
            throw new Error('No authentication token found');
        }

        const response = await fetch(`${API_BASE_URL}/change-password`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(request)
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Failed to change password');
        }
    }

    logout(): void {
        localStorage.removeItem(this.TOKEN_KEY);
        localStorage.removeItem(this.USER_EMAIL_KEY);
        localStorage.removeItem(this.USER_ROLES_KEY);
    }

    isAuthenticated(): boolean {
        return !!this.getToken();
    }

    getToken(): string | null {
        return localStorage.getItem(this.TOKEN_KEY);
    }

    getUserEmail(): string | null {
        return localStorage.getItem(this.USER_EMAIL_KEY);
    }

    getUserRoles(): string[] {
        const roles = localStorage.getItem(this.USER_ROLES_KEY);
        return roles ? JSON.parse(roles) : [];
    }

    isAdmin(): boolean {
        return this.getUserRoles().includes('Admin');
    }

    private saveAuthData(data: AuthResponse): void {
        localStorage.setItem(this.TOKEN_KEY, data.token);
        localStorage.setItem(this.USER_EMAIL_KEY, data.email);
        localStorage.setItem(this.USER_ROLES_KEY, JSON.stringify(data.roles));
    }
}

export const authService = new AuthServiceClass();
