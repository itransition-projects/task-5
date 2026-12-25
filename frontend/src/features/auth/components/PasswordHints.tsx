import { containsCyrillic } from '../validation/authSchemas'

interface PasswordHintsProps {
  value: string
  capsLockOn: boolean
}

export function PasswordHints({ value, capsLockOn }: PasswordHintsProps) {
  const hasCyrillic = containsCyrillic(value)

  if (!hasCyrillic && !capsLockOn) {
    return null
  }

  return (
    <div className="space-y-1 text-xs text-amber-700 dark:text-amber-400">
      {hasCyrillic && (
        <p>
          Warning: password contains Cyrillic characters. Check your keyboard
          layout.
        </p>
      )}
      {capsLockOn && <p>Warning: Caps Lock is on.</p>}
    </div>
  )
}
