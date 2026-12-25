import { Link, useLocation } from 'react-router-dom'
import { CheckCircle2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'

interface LocationState {
  message?: string
}

export function ResetPasswordSuccessPage() {
  const location = useLocation()
  const state = location.state as LocationState | null

  const message =
    state?.message ??
    'Password has been reset successfully. You can now sign in.'

  return (
    <main className="flex min-h-screen items-center justify-center bg-background p-4 sm:p-6">
      <Card className="w-full max-w-md border-border shadow-sm">
        <CardHeader className="space-y-3 p-6 pb-4 sm:p-8 sm:pb-4">
          <div className="flex size-11 items-center justify-center rounded-xl bg-primary text-primary-foreground">
            <CheckCircle2 className="size-5" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-semibold tracking-tight">
              Password updated
            </CardTitle>
            <CardDescription className="text-[15px]">{message}</CardDescription>
          </div>
        </CardHeader>

        <CardContent className="px-6 pb-6 sm:px-8 sm:pb-8">
          <Button className="w-full" render={<Link to="/login" />}>
            Go to sign in
          </Button>
        </CardContent>
      </Card>
    </main>
  )
}
