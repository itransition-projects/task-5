import { useEffect, useRef, useState } from 'react'
import { Link, useSearchParams } from 'react-router-dom'
import { Alert, AlertDescription, AlertTitle } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { verifyEmail } from '@/features/auth/api/api'
import { useAuth } from '@/features/auth/context/AuthContext'
import { getApiErrorMessage } from '@/lib/errors'

type VerifyState = 'loading' | 'success' | 'error'

export function VerifyEmailPage() {
  const [searchParams] = useSearchParams()
  const { isAuthenticated } = useAuth()
  const token = searchParams.get('token')

  const [state, setState] = useState<VerifyState>(token ? 'loading' : 'error')
  const [message, setMessage] = useState<string>(
    token ? 'Verifying your email address...' : 'Verification token is missing.',
  )
  const requestedTokenRef = useRef<string | null>(null)

  useEffect(() => {
    if (!token || requestedTokenRef.current === token) return
    requestedTokenRef.current = token

    async function run() {
      try {
        const res = await verifyEmail(token!)
        setState('success')
        setMessage(res.message || 'Email confirmed successfully.')
      } catch (err) {
        setState('error')
        setMessage(
          getApiErrorMessage(err, 'Invalid or expired verification token.'),
        )
      }
    }

    void run()
  }, [token])

  return (
    <main className="flex min-h-dvh items-center justify-center bg-background p-4 sm:p-6">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader className="p-6 pb-4 sm:p-8 sm:pb-4">
          <CardTitle className="text-2xl font-semibold tracking-tight">
            Email verification
          </CardTitle>
        </CardHeader>

        <CardContent className="px-6 pb-6 sm:px-8">
          {state === 'loading' && (
            <p className="text-sm text-muted-foreground">{message}</p>
          )}
          {state === 'success' && (
            <Alert>
              <AlertTitle>Success</AlertTitle>
              <AlertDescription>{message}</AlertDescription>
            </Alert>
          )}
          {state === 'error' && (
            <Alert variant="destructive">
              <AlertTitle>Verification failed</AlertTitle>
              <AlertDescription>{message}</AlertDescription>
            </Alert>
          )}
        </CardContent>

        <CardFooter className="px-6 pb-6 sm:px-8 sm:pb-8">
          <Button
            variant="outline"
            size="lg"
            className="w-full text-[15px]"
            render={<Link to={isAuthenticated ? '/users' : '/login'} />}
          >
            {isAuthenticated ? 'Back to users' : 'Go to sign in'}
          </Button>
        </CardFooter>
      </Card>
    </main>
  )
}