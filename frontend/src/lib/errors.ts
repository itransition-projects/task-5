import axios from 'axios'

interface ApiErrorBody {
  message?: string
  errors?: Record<string, string[]>
}

export function getApiErrorMessage(error: unknown, fallback = 'Something went wrong.'): string {
  if (!axios.isAxiosError<ApiErrorBody>(error)) {
    return error instanceof Error ? error.message : fallback
  }

  const data = error.response?.data
  if (data?.errors) {
    const firstFieldErrors = Object.values(data.errors).flat()
    if (firstFieldErrors.length > 0) {
      return firstFieldErrors.join(' ')
    }
  }

  return data?.message ?? error.message ?? fallback
}

export function getApiFieldErrors(error: unknown): Record<string, string> {
  if (!axios.isAxiosError<ApiErrorBody>(error)) {
    return {}
  }

  const errors = error.response?.data?.errors
  if (!errors) {
    return {}
  }

  const mapped: Record<string, string> = {}
  for (const [key, messages] of Object.entries(errors)) {
    if (messages && messages.length > 0) {
      const fieldName = key.charAt(0).toLowerCase() + key.slice(1)
      mapped[fieldName] = messages.join(' ')
    }
  }

  return mapped
}