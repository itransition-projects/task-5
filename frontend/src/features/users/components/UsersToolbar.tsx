import { Lock, Trash2, Unlock, UserX } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
  Tooltip,
  TooltipContent,
  TooltipTrigger,
} from '@/components/ui/tooltip'

interface UsersToolbarProps {
  selectedCount: number
  canBlock: boolean
  canUnblock: boolean
  canDelete: boolean
  hasUnverified: boolean
  isBusy: boolean
  onBlock: () => void
  onUnblock: () => void
  onDelete: () => void
  onDeleteUnverified: () => void
}

export function UsersToolbar({
  selectedCount,
  canBlock,
  canUnblock,
  canDelete,
  hasUnverified,
  isBusy,
  onBlock,
  onUnblock,
  onDelete,
  onDeleteUnverified,
}: UsersToolbarProps) {
  const hasSelection = selectedCount > 0
  const blockDisabled = !canBlock || isBusy
  const unblockDisabled = !canUnblock || isBusy
  const deleteDisabled = !canDelete || isBusy
  const deleteUnverifiedDisabled = !hasUnverified || isBusy

  const blockTooltip = !hasSelection
    ? 'Select user(s) to block'
    : canBlock
      ? 'Block selected user(s)'
      : 'Selected user(s) are already blocked'

  const unblockTooltip = !hasSelection
    ? 'Select blocked user(s) to unblock'
    : canUnblock
      ? 'Unblock selected user(s)'
      : 'No blocked users selected'

  const deleteTooltip = hasSelection
    ? 'Delete selected user(s)'
    : 'Select user(s) to delete'

  const deleteUnverifiedTooltip = hasUnverified
    ? 'Delete all unverified users'
    : 'No unverified users to delete'

  return (
    <div className="flex flex-col gap-2.5 rounded-xl border bg-card p-2.5 shadow-xs sm:flex-row sm:flex-wrap sm:items-center sm:justify-between sm:gap-3 sm:p-3">
      <div className="flex flex-wrap items-center gap-2.5">
        <Tooltip>
          <TooltipTrigger
            render={
              <span className="inline-flex">
                <Button
                  type="button"
                  variant="outline"
                  size="lg"
                  onClick={onBlock}
                  disabled={blockDisabled}
                  className="border-indigo-200 text-indigo-700 hover:bg-indigo-50 hover:text-indigo-800 active:bg-indigo-100 disabled:border-border disabled:text-muted-foreground"
                >
                  <Lock className="size-[18px]" />
                  Block
                </Button>
              </span>
            }
          />
          <TooltipContent>{blockTooltip}</TooltipContent>
        </Tooltip>

        <Tooltip>
          <TooltipTrigger
            render={
              <span className="inline-flex">
                <Button
                  type="button"
                  variant="outline"
                  size="icon-lg"
                  onClick={onUnblock}
                  disabled={unblockDisabled}
                  aria-label="Unblock selected users"
                  className="border-emerald-200 text-emerald-700 hover:bg-emerald-50 hover:text-emerald-800 active:bg-emerald-100 disabled:border-border disabled:text-muted-foreground"
                >
                  <Unlock className="size-[18px]" />
                </Button>
              </span>
            }
          />
          <TooltipContent>{unblockTooltip}</TooltipContent>
        </Tooltip>

        <Tooltip>
          <TooltipTrigger
            render={
              <span className="inline-flex">
                <Button
                  type="button"
                  variant="destructive"
                  size="icon-lg"
                  onClick={onDelete}
                  disabled={deleteDisabled}
                  aria-label="Delete selected users"
                >
                  <Trash2 className="size-[18px]" />
                </Button>
              </span>
            }
          />
          <TooltipContent>{deleteTooltip}</TooltipContent>
        </Tooltip>

        <Tooltip>
          <TooltipTrigger
            render={
              <span className="inline-flex">
                <Button
                  type="button"
                  variant="outline"
                  size="icon-lg"
                  onClick={onDeleteUnverified}
                  disabled={deleteUnverifiedDisabled}
                  aria-label="Delete unverified users"
                  className="border-amber-200 text-amber-700 hover:bg-amber-50 hover:text-amber-800 active:bg-amber-100 disabled:border-border disabled:text-muted-foreground"
                >
                  <UserX className="size-[18px]" />
                </Button>
              </span>
            }
          />
          <TooltipContent>{deleteUnverifiedTooltip}</TooltipContent>
        </Tooltip>
      </div>

      <span className="px-1 text-xs font-medium text-muted-foreground tabular-nums sm:px-2 sm:text-sm">
        {hasSelection ? `${selectedCount} selected` : 'No users selected'}
      </span>
    </div>
  )
}