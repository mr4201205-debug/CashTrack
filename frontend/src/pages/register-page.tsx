import { useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
import { Link } from "react-router"
import * as z from "zod"
import { AuthLayout } from "@/components/auth/auth-layout"
import { PasswordInput } from "@/components/auth/password-input"
import { Alert, AlertDescription } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Field, FieldDescription, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { Spinner } from "@/components/ui/spinner"
import { describeAuthError } from "@/features/auth/errors"
import { useRegister } from "@/features/auth/session"

// The same limits the API enforces. The server stays the real gatekeeper.
const schema = z.object({
    email: z.string().min(1, "Enter your email address.").email("Enter a valid email address.").max(254),
    password: z
        .string()
        .min(12, "Use at least 12 characters. A short phrase works well.")
        .max(128, "Use 128 characters or fewer."),
})

type Values = z.infer<typeof schema>

export function RegisterPage() {
    const register = useRegister()
    const [formError, setFormError] = useState<string | null>(null)

    const form = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: { email: "", password: "" },
    })

    async function onSubmit(values: Values) {
        setFormError(null)
        try {
            await register.mutateAsync(values)
        } catch (error) {
            // Show server messages next to the field they belong to.
            const messages = describeAuthError(error)
            if (messages.email) form.setError("email", { message: messages.email })
            if (messages.password) form.setError("password", { message: messages.password })
            if (messages.form) setFormError(messages.form)
        }
    }

    return (
        <AuthLayout
            title="Create your account"
            subtitle="Free, and you never enter a card number."
            footer={
                <>
                    Already have an account?{" "}
                    <Link to="/login" className="font-medium text-foreground underline underline-offset-4">
                        Log in
                    </Link>
                </>
            }
        >
            <form onSubmit={form.handleSubmit(onSubmit)} noValidate>
                <FieldGroup>
                    {formError && (
                        <Alert variant="destructive" role="alert">
                            <AlertDescription>{formError}</AlertDescription>
                        </Alert>
                    )}

                    <Controller
                        name="email"
                        control={form.control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="register-email">Email</FieldLabel>
                                <Input
                                    {...field}
                                    id="register-email"
                                    type="email"
                                    autoComplete="email"
                                    placeholder="you@example.com"
                                    aria-invalid={fieldState.invalid}
                                />
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    <Controller
                        name="password"
                        control={form.control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="register-password">Password</FieldLabel>
                                <PasswordInput
                                    {...field}
                                    id="register-password"
                                    autoComplete="new-password"
                                    aria-invalid={fieldState.invalid}
                                />
                                <FieldDescription>At least 12 characters. Longer is stronger than complicated.</FieldDescription>
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    <Button type="submit" className="w-full" disabled={form.formState.isSubmitting}>
                        {form.formState.isSubmitting && <Spinner />}
                        Create account
                    </Button>
                </FieldGroup>
            </form>
        </AuthLayout>
    )
}