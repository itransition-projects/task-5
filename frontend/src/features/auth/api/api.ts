import { api } from '@/lib/api'
import type {
  AuthResponse,
  ForgotPasswordRequest,
  LoginRequest,
  MessageResponse,
  RegisterRequest,
  ResendVerificationResponse,
  ResetPasswordRequest,
} from '../types/auth.types'

export async function login(data: LoginRequest): Promise<AuthResponse> {
  const response = await api.post<AuthResponse>('/auth/login', data)
  return response.data
}

export async function register(data: RegisterRequest): Promise<AuthResponse> {
  const response = await api.post<AuthResponse>('/auth/register', data)
  return response.data
}

export async function verifyEmail(token: string): Promise<MessageResponse> {
  const response = await api.get<MessageResponse>('/auth/verify-email', {
    params: { token },
  })
  return response.data
}

export async function forgotPassword(
  data: ForgotPasswordRequest,
): Promise<MessageResponse> {
  const response = await api.post<MessageResponse>('/auth/forgot-password', data)
  return response.data
}

export async function resetPassword(
  data: ResetPasswordRequest,
): Promise<MessageResponse> {
  const response = await api.post<MessageResponse>('/auth/reset-password', data)
  return response.data
}

export async function resendVerification(): Promise<ResendVerificationResponse> {
  const response = await api.post<ResendVerificationResponse>(
    '/auth/resend-verification',
  )
  return response.data
}