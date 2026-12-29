// A thin wrapper around fetch for our own API. Every request goes to a relative URL
// (/api/...). In development the Vite proxy forwards it to ASP.NET Core, so the browser
// sees one origin and the HttpOnly session cookie is sent automatically.

export class ApiError extends Error {
    readonly status: number
    readonly title: string
    readonly detail?: string
    readonly fieldErrors?: Record<string, string[]>

    constructor(status: number, title: string, detail?: string, fieldErrors?: Record<string, string[]>) {
        super(detail ?? title)
        this.name = "ApiError"
        this.status = status
        this.title = title
        this.detail = detail
        this.fieldErrors = fieldErrors
    }
}

let onUnauthorized: (() => void) | undefined

// Registered once at startup. Called when a normal API call comes back 401 (session ended).
export function setUnauthorizedHandler(handler: () => void) {
    onUnauthorized = handler
}

// Turns the API's standard error body (ProblemDetails) into an ApiError.
function toApiError(status: number, data: unknown): ApiError {
    const problem = (typeof data === "object" && data !== null ? data : {}) as {
        title?: string
        detail?: string
        errors?: Record<string, string[]>
    }
    return new ApiError(status, problem.title ?? `Request failed (${status})`, problem.detail, problem.errors)
}

async function request<T>(method: string, path: string, body?: unknown): Promise<T> {
    let response: Response
    try {
        response = await fetch(path, {
            method,
            credentials: "same-origin",
            headers: {
                Accept: "application/json",
                ...(body !== undefined ? { "Content-Type": "application/json" } : {}),
            },
            body: body !== undefined ? JSON.stringify(body) : undefined,
        })
    } catch {
        // fetch only throws when the request could not be made at all (server down, offline).
        throw new ApiError(0, "Network error", "Cannot reach the server. Check your connection and try again.")
    }

    if (response.status === 204) return undefined as T

    let data: unknown
    try {
        data = await response.json()
    } catch {
        data = undefined // empty or non-JSON body
    }

    if (!response.ok) {
        // A 401 from login or /me is a normal answer. A 401 from anything else means the session ended.
        if (response.status === 401 && !path.startsWith("/api/auth/")) onUnauthorized?.()
        throw toApiError(response.status, data)
    }

    return data as T
}

export const api = {
    get: <T>(path: string) => request<T>("GET", path),
    post: <T>(path: string, body?: unknown) => request<T>("POST", path, body),
    put: <T>(path: string, body?: unknown) => request<T>("PUT", path, body),
    delete: <T>(path: string) => request<T>("DELETE", path),
}