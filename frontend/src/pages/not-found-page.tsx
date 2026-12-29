import { Link } from "react-router"
import { Button } from "@/components/ui/button"

export function NotFoundPage() {
    return (
        <div className="flex min-h-svh flex-col items-center justify-center gap-3 p-6 text-center">
            <p className="text-sm font-medium text-muted-foreground">404</p>
            <h1 className="text-2xl font-semibold">Page not found</h1>
            <p className="text-sm text-muted-foreground">That page does not exist or has moved.</p>
            <Button asChild>
                <Link to="/dashboard">Back to dashboard</Link>
            </Button>
        </div>
    )
}