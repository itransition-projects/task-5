import { useState, type KeyboardEvent } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { KeyRound } from 'lucide-react'
import { Alert, AlertDescription } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { resetPassword } from '@/features/auth/api/api'
import { PasswordHints } from '@/features/auth/components/PasswordHints'
import {
  resetPasswordSchema,
  type ResetPasswordFormValues,
} from '@/features/auth/validation/authSchemas'
import { getApiErrorMessage, getApiFieldErrors } from '@/lib/errors'

export function ResetPasswordPage() {
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const token = searchParams.get('token')

  const [formError, setFormError] = useState<string | null>(
    token ? null : 'Password reset token is missing.',
  )
  const [capsLockOn, setCapsLockOn] = useState(false)

  const {
    register,
    handleSubmit,
    watch,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<ResetPasswordFormValues>({
    resolver: zodResolver(resetPasswordSchema),
    defaultValues: {
      newPassword: '',
      confirmPassword: '',
    },
  })

  const newPasswordValue = watch('newPassword')

  function handleCapsLock(event: KeyboardEvent<HTMLInputElement>) {
    setCapsLockOn(event.getModifierState('CapsLock'))
  }

  async function onSubmit(values: ResetPasswordFormValues) {
    if (!token) return

    setFormError(null)
    try {
      const response = await resetPassword({
        token,
        newPassword: values.newPassword,
      })
      navigate('/reset-password/success', {
        replace: true,
        state: {
          message: response.message,
        },
      })
    } catch (err) {
      const fieldErrors = getApiFieldErrors(err)
      if (fieldErrors.newPassword) {
        setError('newPassword', { message: fieldErrors.newPassword })
        return
      }

      setFormError(
        getApiErrorMessage(err, 'Invalid or expired password reset token.'),
      )
    }
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-background p-4 sm:p-6">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader className="space-y-3 p-6 pb-4 sm:p-8 sm:pb-4">
          <div className="flex size-11 items-center justify-center rounded-xl bg-primary text-primary-foreground">
            <KeyRound className="size-5" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-semibold tracking-tight">
              Reset password
            </CardTitle>
            <CardDescription className="text-[15px]">
              Enter a new password for your account.
            </CardDescription>
          </div>
        </CardHeader>

        <CardContent className="px-6 pb-6 sm:px-8">
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-5" noValidate>
            {formError && (
              <Alert variant="destructive">
                <AlertDescription>{formError}</AlertDescription>
              </Alert>
            )}

            <div className="space-y-2">
              <Label htmlFor="reset-new-password">New password</Label>
              <Input
                id="reset-new-password"
                type="password"
                autoComplete="new-password"
                placeholder="Any non-empty password"
                aria-invalid={Boolean(errors.newPassword)}
                disabled={isSubmitting || !token}
                onKeyUp={handleCapsLock}
                onKeyDown={handleCapsLock}
                {...register('newPassword')}
              />
              {errors.newPassword && (
                <p className="text-xs text-destructive">
                  {errors.newPassword.message}
                </p>
              )}
              <PasswordHints value={newPasswordValue} capsLockOn={capsLockOn} />
            </div>

            <div className="space-y-2">
              <Label htmlFor="reset-confirm-password">Confirm password</Label>
              <Input
                id="reset-confirm-password"
                type="password"
                autoComplete="new-password"
                placeholder="Repeat new password"
                aria-invalid={Boolean(errors.confirmPassword)}
                disabled={isSubmitting || !token}
                onKeyUp={handleCapsLock}
                onKeyDown={handleCapsLock}
                {...register('confirmPassword')}
              />
              {errors.confirmPassword && (
                <p className="text-xs text-destructive">
                  {errors.confirmPassword.message}
                </p>
              )}
            </div>

            <Button
              type="submit"
              size="lg"
              className="w-full text-[15px]"
              disabled={isSubmitting || !token}
            >
              {isSubmitting ? 'Resetting...' : 'Reset password'}
            </Button>
          </form>
        </CardContent>

        <CardFooter className="justify-center px-6 py-5 text-sm text-muted-foreground sm:px-8">
          <Link
            to="/login"
            className="font-medium text-primary underline underline-offset-4 hover:text-primary/80"
          >
            Back to sign in
          </Link>
        </CardFooter>
      </Card>
    </main>
  )
}
