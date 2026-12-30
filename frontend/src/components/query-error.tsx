import { TriangleAlert } from "lucide-react"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { ApiError } from "@/lib/api"

export function QueryError({ error, onRetry }: { error: unknown; onRetry: () => void }) {
    const message = error instanceof ApiError ? (error.detail ?? error.title) : "Something went wrong."

    return (
        <Alert variant="destructive" role="alert">
            <TriangleAlert />
            <AlertTitle>We could not load this</AlertTitle>
            <AlertDescription>
                <p>{message}</p>
                <Button variant="outline" size="sm" className="mt-3" onClick={onRetry}>
                    Try again
                </Button>
            </AlertDescription>
        </Alert>
    )
}