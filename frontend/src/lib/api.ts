import axios, { AxiosError } from 'axios'
import { clearToken, getToken } from '@/lib/token'

const baseURL = import.meta.env.VITE_API_URL

if (!baseURL) {
  throw new Error('VITE_API_URL is not defined in environment variables.')
}

export const api = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
})

api.interceptors.request.use((config) => {
  const token = getToken()
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

let onUnauthorized: ((message: string) => void) | null = null

export function setUnauthorizedHandler(
  handler: ((message: string) => void) | null,
) {
  onUnauthorized = handler
}

api.interceptors.response.use(
  (response) => response,
  (error: AxiosError<{ message?: string }>) => {
    const status = error.response?.status
    const requestUrl = error.config?.url ?? ''
    const isAuthRequest =
      requestUrl.includes('/auth/login') ||
      requestUrl.includes('/auth/register')

    if (status === 401 && !isAuthRequest) {
      const message =
        error.response?.data?.message ?? 'Session expired. Please sign in again.'

      clearToken()

      if (onUnauthorized) {
        onUnauthorized(message)
      } else if (window.location.pathname !== '/login') {
        window.location.href = '/login'
      }
    }

    return Promise.reject(error)
  },
)