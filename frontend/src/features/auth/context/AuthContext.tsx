import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useState,
  type ReactNode,
} from 'react'
import { useNavigate } from 'react-router-dom'
import { setUnauthorizedHandler } from '@/lib/api'
import { clearToken, getToken, setToken } from '@/lib/token'
import type { AuthResponse, User } from '../types/auth.types'

const USER_KEY = 'current_user'

function loadStoredUser(): User | null {
  try {
    const raw = localStorage.getItem(USER_KEY)
    return raw ? (JSON.parse(raw) as User) : null
  } catch {
    return null
  }
}

interface AuthContextValue {
  user: User | null
  token: string | null
  isAuthenticated: boolean
  setSession: (auth: AuthResponse) => void
  updateUser: (user: User) => void
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const navigate = useNavigate()
  const [token, setTokenState] = useState<string | null>(() => getToken())
  const [user, setUserState] = useState<User | null>(() =>
    getToken() ? loadStoredUser() : null,
  )

  const clearSession = useCallback(() => {
    clearToken()
    localStorage.removeItem(USER_KEY)
    localStorage.removeItem('resend_verification_until')
    setTokenState(null)
    setUserState(null)
  }, [])

  const setSession = useCallback((auth: AuthResponse) => {
    setToken(auth.token)
    localStorage.setItem(USER_KEY, JSON.stringify(auth.user))
    setTokenState(auth.token)
    setUserState(auth.user)
  }, [])

  const updateUser = useCallback((nextUser: User) => {
    localStorage.setItem(USER_KEY, JSON.stringify(nextUser))
    setUserState(nextUser)
  }, [])

  const logout = useCallback(() => {
    clearSession()
    navigate('/login', { replace: true })
  }, [clearSession, navigate])

  useEffect(() => {
    setUnauthorizedHandler((message) => {
      clearSession()
      navigate('/login', { replace: true, state: { notice: message } })
    })

    return () => {
      setUnauthorizedHandler(null)
    }
  }, [clearSession, navigate])

  return (
    <AuthContext.Provider
      value={{
        user,
        token,
        isAuthenticated: Boolean(token),
        setSession,
        updateUser,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth must be used within AuthProvider.')
  }
  return context
}