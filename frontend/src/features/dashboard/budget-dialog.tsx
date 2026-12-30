// This feature renders a modal dialog with form validation that lets users set or edit their 
//spending budget for a selected month.

import { useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm } from "react-hook-form"
import * as z from "zod"
import { Alert, AlertDescription } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import {
    Dialog,
    DialogClose,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
    DialogTrigger,
} from "@/components/ui/dialog"
import { Field, FieldDescription, FieldError, FieldLabel } from "@/components/ui/field"
import { InputGroup, InputGroupAddon, InputGroupInput, InputGroupText } from "@/components/ui/input-group"
import { Spinner } from "@/components/ui/spinner"
import { ApiError } from "@/lib/api"
import { formatMonthLabel, type YearMonth } from "./month"
import { useSetBudget } from "./queries"

const clean = (value: string) => value.replace(/,/g, "")

// The same limits as the API: at most 7 whole digits and 2 decimals (up to 9,999,999.99), above zero.
const schema = z.object({
    amount: z
        .string()
        .trim()
        .min(1, "Enter an amount.")
        .refine((value) => /^\d{1,7}(\.\d{1,2})?$/.test(clean(value)), "Use a number like 1500 or 1500.50.")
        .refine((value) => Number(clean(value)) > 0, "The amount must be greater than zero."),
})

type Values = z.infer<typeof schema>

export function BudgetDialog({ period, currentBudget }: { period: YearMonth; currentBudget: number | null }) {
    const [open, setOpen] = useState(false)
    const [error, setError] = useState<string | null>(null)
    const setBudget = useSetBudget()

    const form = useForm<Values>({ resolver: zodResolver(schema), defaultValues: { amount: "" } })

    // Each time the dialog opens, start from the current budget with no leftover errors.
    function handleOpenChange(next: boolean) {
        if (next) {
            form.reset({ amount: currentBudget === null ? "" : currentBudget.toFixed(2) })
            setError(null)
        }
        setOpen(next)
    }

    async function onSubmit(values: Values) {
        setError(null)
        try {
            await setBudget.mutateAsync({ ...period, amount: Number(clean(values.amount)) })
            setOpen(false)
        } catch (caught) {
            setError(caught instanceof ApiError ? (caught.detail ?? caught.title) : "Something went wrong. Please try again.")
        }
    }

    return (
        <Dialog open={open} onOpenChange={handleOpenChange}>
            <DialogTrigger asChild>
                <Button variant="outline" size="sm">
                    {currentBudget === null ? "Set budget" : "Edit budget"}
                </Button>
            </DialogTrigger>

            <DialogContent className="sm:max-w-sm">
                <DialogHeader>
                    <DialogTitle>Budget for {formatMonthLabel(period)}</DialogTitle>
                    <DialogDescription>How much do you plan to spend this month?</DialogDescription>
                </DialogHeader>

                <form id="budget-form" onSubmit={form.handleSubmit(onSubmit)} noValidate className="space-y-4">
                    {error && (
                        <Alert variant="destructive" role="alert">
                            <AlertDescription>{error}</AlertDescription>
                        </Alert>
                    )}

                    <Controller
                        name="amount"
                        control={form.control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="budget-amount">Monthly budget</FieldLabel>
                                <InputGroup>
                                    <InputGroupAddon>
                                        <InputGroupText>$</InputGroupText>
                                    </InputGroupAddon>
                                    <InputGroupInput
                                        {...field}
                                        id="budget-amount"
                                        inputMode="decimal"
                                        autoComplete="off"
                                        placeholder="2000.00"
                                        aria-invalid={fieldState.invalid}
                                    />
                                </InputGroup>
                                <FieldDescription>Up to two decimal places.</FieldDescription>
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />
                </form>

                <DialogFooter>
                    <DialogClose asChild>
                        <Button type="button" variant="outline">
                            Cancel
                        </Button>
                    </DialogClose>
                    <Button type="submit" form="budget-form" disabled={form.formState.isSubmitting}>
                        {form.formState.isSubmitting && <Spinner />}
                        Save budget
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    )
}