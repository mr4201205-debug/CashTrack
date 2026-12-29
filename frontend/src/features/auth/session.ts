import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"
import { api, ApiError } from "@/lib/api"
import { sessionKey } from "@/lib/query-client"
import type { SessionUser } from "@/lib/types"

export interface Credentials {
    email: string
    password: string
}

// Asks the server who we are. A 401 simply means "nobody is logged in", which is not an error.
async function fetchSession(): Promise<SessionUser | null> {
    try {
        return await api.get<SessionUser>("/api/auth/me")
    } catch (error) {
        if (error instanceof ApiError && error.status === 401) return null
        throw error
    }
}

// The session cookie is HttpOnly, so JavaScript cannot read it. This query is how the app
// finds out whether it is logged in, on every page load. The result is kept until we change it ourselves.
export function useSession() {
    return useQuery({ queryKey: sessionKey, queryFn: fetchSession, staleTime: Infinity })
}

export function useLogin() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: (credentials: Credentials) => api.post<SessionUser>("/api/auth/login", credentials),
        onSuccess: (user) => queryClient.setQueryData(sessionKey, user),
    })
}

// The API's register endpoint does not log you in, so we log in right after it succeeds.
export function useRegister() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: async (credentials: Credentials) => {
            await api.post("/api/auth/register", credentials)
            return api.post<SessionUser>("/api/auth/login", credentials)
        },
        onSuccess: (user) => queryClient.setQueryData(sessionKey, user),
    })
}

export function useLogout() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: () => api.post<void>("/api/auth/logout"),
        onSettled: () => {
            // Clear everything cached, so the next person on a shared computer never sees old data.
            queryClient.clear()
            queryClient.setQueryData(sessionKey, null)
        },
    })
}