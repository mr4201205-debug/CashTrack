import { QueryClient } from "@tanstack/react-query"
import { ApiError, setUnauthorizedHandler } from "@/lib/api"

export const sessionKey = ["session"] as const

export const queryClient = new QueryClient({
    defaultOptions: {
        queries: {
            // Never retry client errors (4xx): repeating a bad request cannot help.
            retry: (failureCount, error) =>
                !(error instanceof ApiError && error.status >= 400 && error.status < 500) && failureCount < 2,
            refetchOnWindowFocus: false,
        },
    },
})

// If any normal API call returns 401, the session is over: forget ALL cached data
// and mark the user as logged out, so the route guard sends them to the login page.
setUnauthorizedHandler(() => {
    queryClient.clear()
    queryClient.setQueryData(sessionKey, null)
})