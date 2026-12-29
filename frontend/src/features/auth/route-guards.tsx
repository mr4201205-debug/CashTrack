import { Navigate, Outlet, useLocation } from "react-router"
import { Button } from "@/components/ui/button"
import { Spinner } from "@/components/ui/spinner"
import { useSession } from "@/features/auth/session"

function FullPageSpinner() {
    return (
        <div className= "flex min-h-svh items-center justify-center" >
        <Spinner className="size-6" />
            </div>
  )
}

function SessionError({ onRetry }: { onRetry: () => void }) {
    return (
        <div className= "flex min-h-svh flex-col items-center justify-center gap-3 p-6 text-center" >
        <h1 className="text-lg font-semibold" > We could not reach CashTrack </h1>
            < p className = "max-w-sm text-sm text-muted-foreground" >
                The server did not respond. Check that the API is running, then try again.
      </p>
                    < Button onClick = { onRetry } > Try again </Button>
                        </div>
  )
}

// Wraps every page that needs a logged-in user.
export function RequireAuth() {
    const session = useSession()
    const location = useLocation()

    if (session.isPending) return <FullPageSpinner />
    if (session.isError) return <SessionError onRetry={ () => session.refetch() } />
    if (!session.data) return <Navigate to="/login" replace state = {{ from: location.pathname }
} />

return <Outlet />
}

//Wraps the login and register pages. Logged-in users are sent onward, back to where they came from.
export function GuestOnly() {
    const session = useSession()
    const location = useLocation()

    if (session.isPending) return <FullPageSpinner />
    if (session.isError) return <SessionError onRetry={ () => session.refetch() } />
    if (session.data) {
        const from = (location.state as { from?: string } | null)?.from
        return <Navigate to={ from ?? "/" } replace />
  }

    return <Outlet />
}