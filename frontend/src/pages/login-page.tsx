import { useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
import { Link } from "react-router"
import * as z from "zod"
import { AuthLayout } from "@/components/auth/auth-layout"
import { PasswordInput } from "@/components/auth/password-input"
import { Alert, AlertDescription } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Field, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { Spinner } from "@/components/ui/spinner"
import { describeAuthError } from "@/features/auth/errors"
import { useLogin } from "@/features/auth/session"

const schema = z.object({
    email: z.string().min(1, "Enter your email address.").email("Enter a valid email address."),
    password: z.string().min(1, "Enter your password."),
})

type Values = z.infer<typeof schema>

export function LoginPage() {
    const login = useLogin()
    const [formError, setFormError] = useState<string | null>(null)

    const form = useForm<Values>({
        resolver: zodResolver(schema),
        defaultValues: { email: "", password: "" },
    })

    async function onSubmit(values: Values) {
        setFormError(null)
        try {
            await login.mutateAsync(values)
            // No redirect code: once the session is stored, GuestOnly sends the user onward.
        } catch (error) {
            const messages = describeAuthError(error)
            setFormError(messages.form ?? messages.email ?? messages.password ?? "Incorrect email or password.")
        }
    }

    return (
        <AuthLayout
            title="Welcome!"
            subtitle="Log in to see your budget and cashback."
            footer={
                <>
                    New to CashTrack?{" "}
                    <Link to="/register" className="font-medium text-foreground underline underline-offset-4">
                        Create an account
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
                                <FieldLabel htmlFor="login-email">Email</FieldLabel>
                                <Input
                                    {...field}
                                    id="login-email"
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
                                <FieldLabel htmlFor="login-password">Password</FieldLabel>
                                <PasswordInput
                                    {...field}
                                    id="login-password"
                                    autoComplete="current-password"
                                    aria-invalid={fieldState.invalid}
                                />
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    {/* Disabled while submitting, so a double click cannot send two requests. */}
                    <Button type="submit" className="w-full" disabled={form.formState.isSubmitting}>
                        {form.formState.isSubmitting && <Spinner />}
                        Log in
                    </Button>
                </FieldGroup>
            </form>
        </AuthLayout>
    )
}