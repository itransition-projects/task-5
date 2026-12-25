import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { Link, useNavigate } from 'react-router-dom'
import { KeyRound } from 'lucide-react'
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
import { forgotPassword } from '@/features/auth/api/api'
import {
  forgotPasswordSchema,
  type ForgotPasswordFormValues,
} from '@/features/auth/validation/authSchemas'
import { getApiErrorMessage, getApiFieldErrors } from '@/lib/errors'

export function ForgotPasswordPage() {
  const navigate = useNavigate()
  const [formError, setFormError] = useState<string | null>(null)

  const {
    register,
    handleSubmit,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<ForgotPasswordFormValues>({
    resolver: zodResolver(forgotPasswordSchema),
    defaultValues: {
      email: '',
    },
  })

  async function onSubmit(values: ForgotPasswordFormValues) {
    setFormError(null)
    try {
      const response = await forgotPassword({ email: values.email })
      navigate('/forgot-password/sent', {
        replace: true,
        state: {
          email: values.email,
          message: response.message,
        },
      })
    } catch (err) {
      const fieldErrors = getApiFieldErrors(err)
      if (fieldErrors.email) {
        setError('email', { message: fieldErrors.email })
        return
      }

      setFormError(
        getApiErrorMessage(err, 'Failed to process password reset request.'),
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
              Forgot password
            </CardTitle>
            <CardDescription className="text-[15px]">
              Enter your email address and we&apos;ll send you a link to reset
              your password.
            </CardDescription>
          </div>
        </CardHeader>

        <CardContent className="px-6 pb-6 sm:px-8">
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-5" noValidate>
            <div className="space-y-2">
              <Label htmlFor="forgot-email">E-mail</Label>
              <Input
                id="forgot-email"
                type="email"
                autoComplete="email"
                placeholder="user@example.com"
                aria-invalid={Boolean(errors.email)}
                disabled={isSubmitting}
                {...register('email')}
              />
              {errors.email && (
                <p className="text-xs text-destructive">{errors.email.message}</p>
              )}
            </div>

            {formError && (
              <p role="alert" className="text-sm text-destructive">
                {formError}
              </p>
            )}

            <Button
              type="submit"
              size="lg"
              className="w-full text-[15px]"
              disabled={isSubmitting}
            >
              {isSubmitting ? 'Sending...' : 'Send reset link'}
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
