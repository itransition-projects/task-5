import { ArrowDown, ArrowUp, ArrowUpDown } from 'lucide-react'
import { Badge } from '@/components/ui/badge'
import { Checkbox } from '@/components/ui/checkbox'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import type { SortField, UserItem, UserStatus } from '../types/user.types'

interface UsersTableProps {
  users: UserItem[]
  selectedIds: string[]
  sortBy: SortField
  descending: boolean
  isLoading: boolean
  onToggleOne: (id: string, checked: boolean) => void
  onToggleAll: (checked: boolean) => void
  onSort: (field: SortField) => void
}

function formatDate(iso: string | null): string {
  if (!iso) return '—'
  return new Date(iso).toLocaleString()
}

function StatusBadge({ status }: { status: UserStatus }) {
  const normalized = status.toLowerCase()
  const baseClass =
    'w-28 justify-center gap-2 py-1 text-xs font-medium h-7 sm:text-sm'

  if (normalized === 'active') {
    return (
      <Badge
        variant="outline"
        className={`${baseClass} border-emerald-200 bg-emerald-50 text-emerald-700`}
      >
        <span className="size-2 shrink-0 rounded-full bg-emerald-500" />
        Active
      </Badge>
    )
  }
  if (normalized === 'blocked') {
    return (
      <Badge
        variant="outline"
        className={`${baseClass} border-rose-200 bg-rose-50 text-rose-700`}
      >
        <span className="size-2 shrink-0 rounded-full bg-rose-500" />
        Blocked
      </Badge>
    )
  }
  return (
    <Badge
      variant="outline"
      className={`${baseClass} border-amber-200 bg-amber-50 text-amber-700`}
    >
      <span className="size-2 shrink-0 rounded-full bg-amber-500" />
      Unverified
    </Badge>
  )
}

function SortIcon({
  field,
  activeField,
  descending,
}: {
  field: SortField
  activeField: SortField
  descending: boolean
}) {
  if (field !== activeField) {
    return <ArrowUpDown className="size-3.5 text-muted-foreground" />
  }
  return descending ? (
    <ArrowDown className="size-3.5" />
  ) : (
    <ArrowUp className="size-3.5" />
  )
}

export function UsersTable({
  users,
  selectedIds,
  sortBy,
  descending,
  isLoading,
  onToggleOne,
  onToggleAll,
  onSort,
}: UsersTableProps) {
  const allSelected = users.length > 0 && selectedIds.length === users.length
  const someSelected = selectedIds.length > 0 && selectedIds.length < users.length

  function renderSortHeader(label: string, field: SortField) {
    const isActive = field === sortBy
    return (
      <button
        type="button"
        onClick={() => onSort(field)}
        className={`inline-flex cursor-pointer items-center gap-1 rounded px-1.5 py-0.5 font-medium hover:bg-muted hover:text-foreground active:bg-muted/80 ${
          isActive ? 'text-foreground' : 'text-muted-foreground'
        }`}
      >
        <span>{label}</span>
        <SortIcon field={field} activeField={sortBy} descending={descending} />
      </button>
    )
  }

  return (
    <div className="overflow-x-auto rounded-xl border bg-card shadow-xs">
      <Table className="min-w-[640px] text-sm sm:text-[15px]">
        <TableHeader className="bg-muted/60">
          <TableRow>
            <TableHead className="w-10 px-3 py-3 sm:w-12 sm:px-4 sm:py-3.5">
              <Checkbox
                checked={allSelected}
                indeterminate={someSelected}
                onCheckedChange={(checked) => onToggleAll(Boolean(checked))}
                aria-label="Select all users"
                disabled={users.length === 0 || isLoading}
              />
            </TableHead>
            <TableHead className="px-3 py-3 sm:px-4 sm:py-3.5">
              {renderSortHeader('Name', 'name')}
            </TableHead>
            <TableHead className="px-3 py-3 sm:px-4 sm:py-3.5">
              {renderSortHeader('E-mail', 'email')}
            </TableHead>
            <TableHead className="px-3 py-3 sm:px-4 sm:py-3.5">
              {renderSortHeader('Last login', 'last_login_at')}
            </TableHead>
            <TableHead className="px-3 py-3 sm:px-4 sm:py-3.5">
              {renderSortHeader('Status', 'status')}
            </TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {isLoading ? (
            <TableRow>
              <TableCell
                colSpan={5}
                className="h-28 text-center text-muted-foreground"
              >
                Loading users...
              </TableCell>
            </TableRow>
          ) : users.length === 0 ? (
            <TableRow>
              <TableCell
                colSpan={5}
                className="h-28 text-center text-muted-foreground"
              >
                No users found.
              </TableCell>
            </TableRow>
          ) : (
            users.map((user) => {
              const isSelected = selectedIds.includes(user.id)
              const isBlocked = user.status.toLowerCase() === 'blocked'
              return (
                <TableRow
                  key={user.id}
                  data-state={isSelected ? 'selected' : undefined}
                  onClick={() => onToggleOne(user.id, !isSelected)}
                  className="cursor-pointer hover:bg-accent/50 active:bg-accent data-[state=selected]:bg-accent/70 data-[state=selected]:hover:bg-accent"
                >
                  <TableCell
                    className="px-3 py-3 sm:px-4 sm:py-4"
                    onClick={(e) => e.stopPropagation()}
                  >
                    <Checkbox
                      checked={isSelected}
                      onCheckedChange={(checked) =>
                        onToggleOne(user.id, Boolean(checked))
                      }
                      aria-label={`Select ${user.email}`}
                    />
                  </TableCell>
                  <TableCell className="px-3 py-3 sm:px-4 sm:py-4">
                    <div
                      className={
                        isBlocked
                          ? 'font-medium text-muted-foreground line-through'
                          : 'font-medium text-foreground'
                      }
                    >
                      {user.name}
                    </div>
                    <div className="text-xs text-muted-foreground">
                      {[user.jobTitle, user.company].filter(Boolean).join(', ') ||
                        'N/A'}
                    </div>
                  </TableCell>
                  <TableCell className="whitespace-nowrap px-3 py-3 text-muted-foreground sm:px-4 sm:py-4">
                    {user.email}
                  </TableCell>
                  <TableCell className="whitespace-nowrap px-3 py-3 text-muted-foreground tabular-nums sm:px-4 sm:py-4">
                    {formatDate(user.lastLoginAt)}
                  </TableCell>
                  <TableCell className="px-3 py-3 sm:px-4 sm:py-4">
                    <StatusBadge status={user.status} />
                  </TableCell>
                </TableRow>
              )
            })
          )}
        </TableBody>
      </Table>
    </div>
  )
}