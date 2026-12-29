// What the API returns for "who is logged in" (/api/auth/me and /api/auth/login).
export interface SessionUser {
    userId: string
    email: string
}