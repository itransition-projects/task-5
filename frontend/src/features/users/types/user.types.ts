export type UserStatus = 'Unverified' | 'Active' | 'Blocked'

export type SortField = 'name' | 'email' | 'status' | 'created_at' | 'last_login_at'

export interface UserItem {
  id: string
  name: string
  email: string
  status: UserStatus
  createdAt: string
  lastLoginAt: string | null
  jobTitle: string | null
  company: string | null
}

export interface UsersActionResponse {
  affected: number
  message: string
}