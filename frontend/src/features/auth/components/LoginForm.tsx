import { useState, type KeyboardEvent } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { useNavigate } from 'react-router-dom'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { getApiErrorMessage, getApiFieldErrors } from '@/lib/errors'
import { login } from '../api/api'
import { useAuth } from '../context/AuthContext'
import { loginSchema, type LoginFormValues } from '../validation/authSchemas'
import { PasswordHints } from './PasswordHints'

export function LoginForm() {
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
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: '',
      password: '',
    },
  })

  const passwordValue = watch('password')

  function handleCapsLock(event: KeyboardEvent<HTMLInputElement>) {
    setCapsLockOn(event.getModifierState('CapsLock'))
  }

  async function onSubmit(values: LoginFormValues) {
    setFormError(null)
    try {
      const response = await login({
        email: values.email,
        password: values.password,
      })
      setSession(response)
      navigate('/users', { replace: true })
    } catch (err) {
      const fieldErrors = getApiFieldErrors(err)
      const entries = Object.entries(fieldErrors)
      if (entries.length > 0) {
        for (const [field, message] of entries) {
          if (field === 'email' || field === 'password') {
            setError(field, { message })
          }
        }
        return
      }

      setFormError(getApiErrorMessage(err, 'Invalid email or password.'))
    }
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4" noValidate>
      <div className="space-y-2">
        <Label htmlFor="login-email">E-mail</Label>
        <Input
          id="login-email"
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
        <Label htmlFor="login-password">Password</Label>
        <Input
          id="login-password"
          type="password"
          autoComplete="current-password"
          placeholder="Enter password"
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
        {isSubmitting ? 'Signing in...' : 'Sign in'}
      </Button>
    </form>
  )
}
