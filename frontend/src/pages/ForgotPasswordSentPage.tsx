import { useEffect, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { Mail, MailCheck } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { forgotPassword } from '@/features/auth/api/api'
import { getApiErrorMessage } from '@/lib/errors'

interface LocationState {
  email?: string
  message?: string
}

const COOLDOWN_KEY = 'resend_password_reset_until'
const RESEND_COOLDOWN_SECONDS = 30

function getRemainingSeconds(): number {
  const raw = localStorage.getItem(COOLDOWN_KEY)
  if (!raw) return 0
  const remainingMs = Number(raw) - Date.now()
  return remainingMs > 0 ? Math.ceil(remainingMs / 1000) : 0
}

function saveCooldown(seconds: number): void {
  localStorage.setItem(COOLDOWN_KEY, String(Date.now() + seconds * 1000))
}

export function ForgotPasswordSentPage() {
  const location = useLocation()
  const state = location.state as LocationState | null
  const email = state?.email

  const [secondsLeft, setSecondsLeft] = useState<number>(() => {
    if (!email) return 0
    const existing = getRemainingSeconds()
    if (existing > 0) return existing
    saveCooldown(RESEND_COOLDOWN_SECONDS)
    return RESEND_COOLDOWN_SECONDS
  })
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
    if (!email) return

    setIsSending(true)
    try {
      const response = await forgotPassword({ email })
      saveCooldown(RESEND_COOLDOWN_SECONDS)
      setSecondsLeft(RESEND_COOLDOWN_SECONDS)
      toast.success(response.message)
    } catch (err) {
      toast.error(
        getApiErrorMessage(err, 'Failed to resend password reset email.'),
      )
    } finally {
      setIsSending(false)
    }
  }

  const message =
    state?.message ??
    'If an account with that email exists, a password reset link has been sent.'

  return (
    <main className="flex min-h-screen items-center justify-center bg-background p-4 sm:p-6">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader className="space-y-3 p-6 pb-4 sm:p-8 sm:pb-4">
          <div className="flex size-11 items-center justify-center rounded-xl bg-primary text-primary-foreground">
            <MailCheck className="size-5" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-semibold tracking-tight">
              Check your email
            </CardTitle>
            <CardDescription className="text-[15px]">{message}</CardDescription>
          </div>
        </CardHeader>

        <CardContent className="space-y-4 px-6 pb-6 sm:px-8">
          {email && (
            <p className="text-sm text-muted-foreground">
              Requested for{' '}
              <span className="font-medium text-foreground">{email}</span>. The
              link is valid for 30 minutes.
            </p>
          )}

          {email && (
            <Button
              type="button"
              variant="outline"
              size="lg"
              className="w-full text-[15px]"
              onClick={() => void handleResend()}
              disabled={isSending || secondsLeft > 0}
            >
              <Mail className="size-4" />
              {secondsLeft > 0
                ? `Resend email (${secondsLeft}s)`
                : isSending
                  ? 'Sending...'
                  : 'Resend email'}
            </Button>
          )}

          <Button
            size="lg"
            className="w-full text-[15px]"
            render={<Link to="/login" />}
          >
            Back to sign in
          </Button>
        </CardContent>

        <CardFooter className="justify-center px-6 py-5 text-sm text-muted-foreground sm:px-8">
          <span>
            Wrong email?{' '}
            <Link
              to="/forgot-password"
              className="font-medium text-primary underline underline-offset-4 hover:text-primary/80"
            >
              Try again
            </Link>
          </span>
        </CardFooter>
      </Card>
    </main>
  )
}
