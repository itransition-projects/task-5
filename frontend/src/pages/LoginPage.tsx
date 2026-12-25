import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { Users } from 'lucide-react'
import { Alert, AlertDescription } from '@/components/ui/alert'
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { LoginForm } from '@/features/auth/components/LoginForm'

interface LocationState {
  notice?: string
  noticeType?: 'default' | 'destructive'
}

export function LoginPage() {
  const location = useLocation()
  const navigate = useNavigate()
  const [notice] = useState<string | undefined>(
    () => (location.state as LocationState | null)?.notice,
  )
  const [noticeType] = useState<'default' | 'destructive'>(
    () => (location.state as LocationState | null)?.noticeType ?? 'destructive',
  )

  useEffect(() => {
    if ((location.state as LocationState | null)?.notice) {
      navigate(location.pathname, { replace: true, state: null })
    }
  }, [location.pathname, location.state, navigate])

  return (
    <main className="flex min-h-screen items-center justify-center bg-background p-4 sm:p-6">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader className="space-y-3 p-6 pb-4 sm:p-8 sm:pb-4">
          <div className="flex size-11 items-center justify-center rounded-xl bg-primary text-primary-foreground">
            <Users className="size-5" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-semibold tracking-tight">
              Sign in
            </CardTitle>
            <CardDescription className="text-[15px]">
              Enter your email and password to access the user management panel.
            </CardDescription>
          </div>
        </CardHeader>

        <CardContent className="space-y-5 px-6 pb-6 sm:px-8">
          {notice && (
            <Alert variant={noticeType}>
              <AlertDescription>{notice}</AlertDescription>
            </Alert>
          )}
          <LoginForm />
        </CardContent>

        <CardFooter className="flex flex-wrap items-center justify-between gap-2 px-6 py-5 text-sm text-muted-foreground sm:px-8">
          <span>
            Don&apos;t have an account?{' '}
            <Link
              to="/register"
              className="font-medium text-primary underline underline-offset-4 hover:text-primary/80"
            >
              Sign up
            </Link>
          </span>
          <Link
            to="/forgot-password"
            className="font-medium text-primary underline underline-offset-4 hover:text-primary/80"
          >
            Forgot password?
          </Link>
        </CardFooter>
      </Card>
    </main>
  )
}