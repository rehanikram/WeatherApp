export interface RegisterRequest {
    email: string;
    password: string;
    confirmPassword: string;
    firstName?: string;
    lastName?: string;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface AuthResponse {
    token: string;
    email: string;
    firstName?: string;
    lastName?: string;
    roles: string[];
    expiresAt: string;
}

export interface UserInfo {
    id: string;
    email: string;
    firstName?: string;
    lastName?: string;
    createdAt: string;
}

export interface ChangePasswordRequest {
    currentPassword: string;
    newPassword: string;
    confirmNewPassword: string;
}
