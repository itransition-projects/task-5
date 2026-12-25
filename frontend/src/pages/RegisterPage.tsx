import { Link } from 'react-router-dom'
import { Users } from 'lucide-react'
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'
import { RegisterForm } from '@/features/auth/components/RegisterForm'

export function RegisterPage() {
  return (
    <main className="flex min-h-screen items-center justify-center bg-background p-4 sm:p-6">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader className="space-y-3 p-6 pb-4 sm:p-8 sm:pb-4">
          <div className="flex size-11 items-center justify-center rounded-xl bg-primary text-primary-foreground">
            <Users className="size-5" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-semibold tracking-tight">
              Create account
            </CardTitle>
            <CardDescription className="text-[15px]">
              Fill in your details to register. A confirmation email will be sent.
            </CardDescription>
          </div>
        </CardHeader>

        <CardContent className="px-6 pb-6 sm:px-8">
          <RegisterForm />
        </CardContent>

        <CardFooter className="justify-center px-6 py-5 text-sm text-muted-foreground sm:px-8">
          <span>
            Already have an account?{' '}
            <Link
              to="/login"
              className="font-medium text-primary underline underline-offset-4 hover:text-primary/80"
            >
              Sign in
            </Link>
          </span>
        </CardFooter>
      </Card>
    </main>
  )
}