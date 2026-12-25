import { useState, type KeyboardEvent } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { useNavigate } from 'react-router-dom'
import { Alert, AlertDescription } from '@/components/ui/alert'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { getApiErrorMessage, getApiFieldErrors } from '@/lib/errors'
import { register as registerUser } from '../api/api'
import { useAuth } from '../context/AuthContext'
import {
  registerSchema,
  type RegisterFormValues,
} from '../validation/authSchemas'
import { PasswordHints } from './PasswordHints'

export function RegisterForm() {
  const navigate = useNavigate()
  const { setSession } = useAuth()
  const [formError, setFormError] = useState<string | null>(null)
  const [capsLockOn, setCapsLockOn] = useState(false)

  const {
    register,
    handleSubmit,
    watch,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    defaultValues: {
      name: '',
      email: '',
      password: '',
      confirmPassword: '',
      jobTitle: '',
      company: '',
    },
  })

  const passwordValue = watch('password')

  function handleCapsLock(event: KeyboardEvent<HTMLInputElement>) {
    setCapsLockOn(event.getModifierState('CapsLock'))
  }

  async function onSubmit(values: RegisterFormValues) {
    setFormError(null)
    try {
      const response = await registerUser({
        name: values.name,
        email: values.email,
        password: values.password,
        jobTitle: values.jobTitle || undefined,
        company: values.company || undefined,
      })
      setSession(response)
      navigate('/users', {
        replace: true,
        state: {
          notice:
            'Registration successful. A confirmation email has been sent to your address.',
        },
      })
    } catch (err) {
      const fieldErrors = getApiFieldErrors(err)
      const entries = Object.entries(fieldErrors)
      if (entries.length > 0) {
        for (const [field, message] of entries) {
          if (
            field === 'name' ||
            field === 'email' ||
            field === 'password' ||
            field === 'jobTitle' ||
            field === 'company'
          ) {
            setError(field, { message })
          }
        }
        return
      }

      setFormError(getApiErrorMessage(err, 'Registration failed.'))
    }
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4" noValidate>
      {formError && (
        <Alert variant="destructive">
          <AlertDescription>{formError}</AlertDescription>
        </Alert>
      )}

      <div className="space-y-2">
        <Label htmlFor="register-name">Name</Label>
        <Input
          id="register-name"
          type="text"
          autoComplete="name"
          placeholder="John Doe"
          aria-invalid={Boolean(errors.name)}
          disabled={isSubmitting}
          {...register('name')}
        />
        {errors.name && (
          <p className="text-xs text-destructive">{errors.name.message}</p>
        )}
      </div>

      <div className="space-y-2">
        <Label htmlFor="register-email">E-mail</Label>
        <Input
          id="register-email"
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

      <div className="space-y-2">
        <Label htmlFor="register-password">Password</Label>
        <Input
          id="register-password"
          type="password"
          autoComplete="new-password"
          placeholder="Any non-empty password"
          aria-invalid={Boolean(errors.password)}
          disabled={isSubmitting}
          onKeyUp={handleCapsLock}
          onKeyDown={handleCapsLock}
          {...register('password')}
        />
        {errors.password && (
          <p className="text-xs text-destructive">{errors.password.message}</p>
        )}
        <PasswordHints value={passwordValue} capsLockOn={capsLockOn} />
      </div>

      <div className="space-y-2">
        <Label htmlFor="register-confirm-password">Confirm password</Label>
        <Input
          id="register-confirm-password"
          type="password"
          autoComplete="new-password"
          placeholder="Repeat your password"
          aria-invalid={Boolean(errors.confirmPassword)}
          disabled={isSubmitting}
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

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="register-job-title">
            Job title <span className="text-xs font-normal text-muted-foreground">(optional)</span>
          </Label>
          <Input
            id="register-job-title"
            type="text"
            placeholder="Developer"
            aria-invalid={Boolean(errors.jobTitle)}
            disabled={isSubmitting}
            {...register('jobTitle')}
          />
          {errors.jobTitle && (
            <p className="text-xs text-destructive">{errors.jobTitle.message}</p>
          )}
        </div>

        <div className="space-y-2">
          <Label htmlFor="register-company">
            Company <span className="text-xs font-normal text-muted-foreground">(optional)</span>
          </Label>
          <Input
            id="register-company"
            type="text"
            placeholder="Acme Inc."
            aria-invalid={Boolean(errors.company)}
            disabled={isSubmitting}
            {...register('company')}
          />
          {errors.company && (
            <p className="text-xs text-destructive">{errors.company.message}</p>
          )}
        </div>
      </div>

      <Button
        type="submit"
        size="lg"
        className="w-full text-[15px]"
        disabled={isSubmitting}
      >
        {isSubmitting ? 'Creating account...' : 'Create account'}
      </Button>
    </form>
  )
}
