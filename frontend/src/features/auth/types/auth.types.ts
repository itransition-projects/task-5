export interface User {
  id: string
  name: string
  email: string
  status: string
  createdAt: string
  lastLoginAt: string | null
  jobTitle: string | null
  company: string | null
}

export interface AuthResponse {
  token: string
  user: User
}

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  name: string
  email: string
  password: string
  jobTitle?: string
  company?: string
}

export interface ForgotPasswordRequest {
  email: string
}

export interface ResetPasswordRequest {
  token: string
  newPassword: string
}

export interface MessageResponse {
  message: string
}

export interface ResendVerificationResponse {
  message: string
  retryAfterSeconds: number
}