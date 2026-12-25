import { useCallback, useEffect, useRef, useState } from 'react'
import axios from 'axios'
import { useLocation, useNavigate } from 'react-router-dom'
import { LogOut, Users } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { ResendVerificationButton } from '@/features/auth/components/ResendVerificationButton'
import { useAuth } from '@/features/auth/context/AuthContext'
import {
  blockUsers,
  deleteUnverifiedUsers,
  deleteUsers,
  getUsers,
  unblockUsers,
} from '@/features/users/api/usersApi'
import { UsersTable } from '@/features/users/components/UsersTable'
import { UsersToolbar } from '@/features/users/components/UsersToolbar'
import type {
  SortField,
  UserItem,
  UsersActionResponse,
} from '@/features/users/types/user.types'
import { getApiErrorMessage } from '@/lib/errors'

interface LocationState {
  notice?: string
}

export function UsersPage() {
  const location = useLocation()
  const navigate = useNavigate()
  const { user: currentUser, updateUser, logout } = useAuth()
  const currentUserRef = useRef(currentUser)
  useEffect(() => {
    currentUserRef.current = currentUser
  }, [currentUser])
  const shownInitialToastRef = useRef(false)

  const [users, setUsers] = useState<UserItem[]>([])
  const [selectedIds, setSelectedIds] = useState<string[]>([])
  const [sortBy, setSortBy] = useState<SortField>('last_login_at')
  const [descending, setDescending] = useState(true)
  const [isLoading, setIsLoading] = useState(true)
  const [isBusy, setIsBusy] = useState(false)

  useEffect(() => {
    if (shownInitialToastRef.current) return
    shownInitialToastRef.current = true

    const initialNotice = (location.state as LocationState | null)?.notice
    if (initialNotice) {
      toast.success(initialNotice, { duration: 6000 })
      navigate(location.pathname, { replace: true, state: null })
      return
    }

    if (currentUser?.status.toLowerCase() === 'unverified') {
      toast.warning('Email verification pending', {
        description: `A confirmation link was sent to ${currentUser.email}. Check your inbox (and spam folder) to activate your account.`,
        duration: 8000,
      })
    }
  }, [currentUser, location.pathname, location.state, navigate])

  const loadUsers = useCallback(
    async (field: SortField = sortBy, desc: boolean = descending) => {
      setIsLoading(true)
      try {
        const data = await getUsers(field, desc)
        setUsers(data)
        const activeUser = currentUserRef.current
        if (activeUser) {
          const freshMe = data.find((item) => item.id === activeUser.id)
          if (
            freshMe &&
            (freshMe.status !== activeUser.status ||
              freshMe.name !== activeUser.name ||
              freshMe.lastLoginAt !== activeUser.lastLoginAt)
          ) {
            updateUser(freshMe)
          }
        }
        setSelectedIds((prev) =>
          prev.filter((id) => data.some((item) => item.id === id)),
        )
      } catch (err) {
        if (axios.isAxiosError(err) && err.response?.status === 401) {
          return
        }
        toast.error(getApiErrorMessage(err, 'Failed to load users.'))
      } finally {
        setIsLoading(false)
      }
    },
    [sortBy, descending, updateUser],
  )

  useEffect(() => {
    void loadUsers(sortBy, descending)
  }, [loadUsers, sortBy, descending])

  function handleToggleOne(id: string, checked: boolean) {
    setSelectedIds((prev) =>
      checked ? [...new Set([...prev, id])] : prev.filter((item) => item !== id),
    )
  }

  function handleToggleAll(checked: boolean) {
    setSelectedIds(checked ? users.map((item) => item.id) : [])
  }

  function handleSort(field: SortField) {
    if (field === sortBy) {
      setDescending((prev) => !prev)
    } else {
      setSortBy(field)
      setDescending(field === 'last_login_at' || field === 'created_at')
    }
  }

  async function runAction(
    action: () => Promise<UsersActionResponse>,
    fallbackError: string,
  ) {
    setIsBusy(true)
    try {
      const result = await action()
      setSelectedIds([])
      toast.success(result.message)
      await loadUsers(sortBy, descending)
    } catch (err) {
      if (axios.isAxiosError(err) && err.response?.status === 401) {
        return
      }
      toast.error(getApiErrorMessage(err, fallbackError))
    } finally {
      setIsBusy(false)
    }
  }

  const selectedUsers = users.filter((item) => selectedIds.includes(item.id))
  const blockableIds = selectedUsers
    .filter((item) => item.status.toLowerCase() !== 'blocked')
    .map((item) => item.id)
  const unblockableIds = selectedUsers
    .filter((item) => item.status.toLowerCase() === 'blocked')
    .map((item) => item.id)
  const hasUnverified = users.some(
    (item) => item.status.toLowerCase() === 'unverified',
  )

  return (
    <div className="min-h-dvh bg-background">
      <header className="border-b bg-card shadow-xs">
        <div className="mx-auto flex max-w-7xl flex-col gap-3 px-4 py-3.5 sm:flex-row sm:items-center sm:justify-between sm:gap-4 sm:px-6 sm:py-4 lg:px-8">
          <div className="flex min-w-0 items-center gap-3 sm:gap-3.5">
            <div className="flex size-10 shrink-0 items-center justify-center rounded-xl bg-primary text-primary-foreground sm:size-11">
              <Users className="size-5" />
            </div>
            <div className="min-w-0">
              <h1 className="text-lg font-semibold leading-tight tracking-tight sm:text-xl">
                User Management
              </h1>
              {currentUser && (
                <p className="truncate text-xs text-muted-foreground sm:text-sm">
                  {currentUser.name} ({currentUser.email})
                </p>
              )}
            </div>
          </div>

          <div className="flex flex-wrap items-center gap-2 sm:shrink-0 sm:gap-2.5">
            {currentUser?.status.toLowerCase() === 'unverified' && (
              <ResendVerificationButton />
            )}
            <Button type="button" variant="outline" size="lg" onClick={logout}>
              <LogOut className="size-4" />
              Logout
            </Button>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-7xl space-y-4 px-3 py-5 sm:space-y-5 sm:px-6 sm:py-8 lg:px-8">
        <UsersToolbar
          selectedCount={selectedIds.length}
          canBlock={blockableIds.length > 0}
          canUnblock={unblockableIds.length > 0}
          canDelete={selectedIds.length > 0}
          hasUnverified={hasUnverified}
          isBusy={isBusy || isLoading}
          onBlock={() =>
            void runAction(
              () => blockUsers(blockableIds),
              'Failed to block selected users.',
            )
          }
          onUnblock={() =>
            void runAction(
              () => unblockUsers(unblockableIds),
              'Failed to unblock selected users.',
            )
          }
          onDelete={() =>
            void runAction(
              () => deleteUsers(selectedIds),
              'Failed to delete selected users.',
            )
          }
          onDeleteUnverified={() =>
            void runAction(
              () => deleteUnverifiedUsers(),
              'Failed to delete unverified users.',
            )
          }
        />

        <UsersTable
          users={users}
          selectedIds={selectedIds}
          sortBy={sortBy}
          descending={descending}
          isLoading={isLoading}
          onToggleOne={handleToggleOne}
          onToggleAll={handleToggleAll}
          onSort={handleSort}
        />
      </main>
    </div>
  )
}
