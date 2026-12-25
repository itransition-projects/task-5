import { api } from '@/lib/api'
import type {
  SortField,
  UserItem,
  UsersActionResponse,
} from '../types/user.types'

export async function getUsers(
  sortBy: SortField = 'last_login_at',
  descending = true,
): Promise<UserItem[]> {
  const response = await api.get<UserItem[]>('/users', {
    params: { sortBy, descending },
  })
  return response.data
}

export async function blockUsers(ids: string[]): Promise<UsersActionResponse> {
  const response = await api.post<UsersActionResponse>('/users/block', { ids })
  return response.data
}

export async function unblockUsers(ids: string[]): Promise<UsersActionResponse> {
  const response = await api.post<UsersActionResponse>('/users/unblock', { ids })
  return response.data
}

export async function deleteUsers(ids: string[]): Promise<UsersActionResponse> {
  const response = await api.post<UsersActionResponse>('/users/delete', { ids })
  return response.data
}

export async function deleteUnverifiedUsers(): Promise<UsersActionResponse> {
  const response = await api.delete<UsersActionResponse>('/users/unverified')
  return response.data
}