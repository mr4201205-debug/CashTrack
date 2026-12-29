import { ApiError } from "@/lib/api"

export interface AuthErrorMessages {
    email?: string
    password?: string
    form?: string
}

// Converts an API error into messages for specific form fields.
// The server's validation keys vary ("Email", "Password", "DuplicateEmail", "PasswordTooShort").
export function describeAuthError(error: unknown): AuthErrorMessages {
    if (!(error instanceof ApiError)) return { form: "Something went wrong. Please try again." }

    if (error.status === 400 && error.fieldErrors) {
        const messages: AuthErrorMessages = {}
        for (const [key, list] of Object.entries(error.fieldErrors)) {
            const text = list[0]
            const name = key.toLowerCase()
            if (name.startsWith("duplicate")) messages.email = "An account with this email already exists."
            else if (name.includes("email")) messages.email ??= text
            else if (name.includes("password")) messages.password ??= text
            else messages.form ??= text
        }
        return messages
    }

    // 401 ("Invalid email or password."), 429 (lockout), and network errors carry a ready-to-show sentence.
    return { form: error.detail ?? error.title }
}