import { useEffect, useState } from 'react'
import axios from 'axios'
import { Mail } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { getApiErrorMessage } from '@/lib/errors'
import { resendVerification } from '../api/api'

const COOLDOWN_KEY = 'resend_verification_until'

function getRemainingSeconds(): number {
  const raw = localStorage.getItem(COOLDOWN_KEY)
  if (!raw) return 0
  const remainingMs = Number(raw) - Date.now()
  return remainingMs > 0 ? Math.ceil(remainingMs / 1000) : 0
}

function saveCooldown(seconds: number): void {
  localStorage.setItem(COOLDOWN_KEY, String(Date.now() + seconds * 1000))
}

export function ResendVerificationButton() {
  const [secondsLeft, setSecondsLeft] = useState<number>(() =>
    getRemainingSeconds(),
  )
  const [isSending, setIsSending] = useState(false)

  useEffect(() => {
    if (secondsLeft <= 0) return

    const timer = window.setInterval(() => {
      const next = getRemainingSeconds()
      setSecondsLeft(next)
      if (next <= 0) {
        localStorage.removeItem(COOLDOWN_KEY)
      }
    }, 1000)

    return () => {
      window.clearInterval(timer)
    }
  }, [secondsLeft])

  async function handleResend() {
    setIsSending(true)
    try {
      const result = await resendVerification()
      saveCooldown(result.retryAfterSeconds)
      setSecondsLeft(result.retryAfterSeconds)
      toast.success(result.message)
    } catch (err) {
      if (axios.isAxiosError(err) && err.response?.status === 401) {
        return
      }
      if (axios.isAxiosError<{ retryAfterSeconds?: number }>(err)) {
        const retry = err.response?.data?.retryAfterSeconds
        if (
          err.response?.status === 429 &&
          typeof retry === 'number' &&
          retry > 0
        ) {
          saveCooldown(retry)
          setSecondsLeft(retry)
        }
      }
      toast.error(
        getApiErrorMessage(err, 'Failed to resend verification email.'),
      )
    } finally {
      setIsSending(false)
    }
  }

  const disabled = isSending || secondsLeft > 0

  return (
    <Button
      type="button"
      variant="outline"
      size="lg"
      onClick={() => void handleResend()}
      disabled={disabled}
      className="border-amber-200 text-amber-800 hover:bg-amber-50 active:bg-amber-100 disabled:border-border disabled:text-muted-foreground"
    >
      <Mail className="size-4" />
      {secondsLeft > 0
        ? `Resend email (${secondsLeft}s)`
        : isSending
          ? 'Sending...'
          : 'Resend email'}
    </Button>
  )
}
