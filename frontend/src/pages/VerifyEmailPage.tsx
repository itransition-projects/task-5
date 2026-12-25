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
    <main className="flex min-h-screen items-center justify-center bg-background p-4">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader>
          <CardTitle className="text-xl">Email verification</CardTitle>
        </CardHeader>

        <CardContent>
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

        <CardFooter>
          <Button
            variant="outline"
            className="w-full"
            render={<Link to={isAuthenticated ? '/users' : '/login'} />}
          >
            {isAuthenticated ? 'Back to users' : 'Go to sign in'}
          </Button>
        </CardFooter>
      </Card>
    </main>
  )
}