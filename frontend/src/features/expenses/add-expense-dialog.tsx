import { useState } from "react"
import { zodResolver } from "@hookform/resolvers/zod"
import { Controller, useForm, useWatch } from "react-hook-form"
import { Link } from "react-router"
import { toast } from "sonner"
import * as z from "zod"
import { Alert, AlertDescription } from "@/components/ui/alert"
import { Button } from "@/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "@/components/ui/dialog"
import {
    Field,
    FieldContent,
    FieldError,
    FieldGroup,
    FieldLabel,
    FieldLegend,
    FieldSet,
    FieldTitle,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import { InputGroup, InputGroupAddon, InputGroupInput, InputGroupText } from "@/components/ui/input-group"
import { RadioGroup, RadioGroupItem } from "@/components/ui/radio-group"
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select"
import { Skeleton } from "@/components/ui/skeleton"
import { Spinner } from "@/components/ui/spinner"
import { useCards } from "@/features/cards/queries"
import { ApiError } from "@/lib/api"
import { categories, categoryLabels, paymentMethodLabels, paymentMethods } from "@/lib/domain"
import { formatMoney, localIsoDateOffset, toLocalIsoDate } from "@/lib/format"
import { estimateCashbackCents, fromCents, moneyAmountSchema, parseMoney, toCents } from "@/lib/money"
import { useCreateExpense } from "./queries"

// The same rules the API enforces, so most mistakes are caught before any request is sent.
const schema = z
    .object({
        amount: moneyAmountSchema,
        paymentMethod: z.enum(paymentMethods),
        cardId: z.string(),
        category: z.enum(categories),
        spentOn: z.string().regex(/^\d{4}-\d{2}-\d{2}$/, "Choose a date."),
        description: z.string().max(200, "Use 200 characters or fewer."),
    })
    .refine((v) => v.paymentMethod !== "Credit" || v.cardId !== "", {
        message: "Choose a card.",
        path: ["cardId"],
    })
    // ISO dates compare correctly as plain strings. The window matches the API: 2 years back, 1 day ahead.
    .refine((v) => v.spentOn >= localIsoDateOffset(-730) && v.spentOn <= localIsoDateOffset(1), {
        message: "Choose a date within the last 2 years.",
        path: ["spentOn"],
    })

type Values = z.infer<typeof schema>

// A function (not a constant), so "today" is recalculated every time the form opens.
const emptyValues = (): Values => ({
    amount: "",
    paymentMethod: "Credit",
    cardId: "",
    category: "Other",
    spentOn: toLocalIsoDate(),
    description: "",
})

function ExpenseForm({ onClose }: { onClose: () => void }) {
    const [error, setError] = useState<string | null>(null)
    const create = useCreateExpense()
    const cards = useCards()

    const form = useForm<Values>({ resolver: zodResolver(schema), defaultValues: emptyValues() })
    const [method, cardId, category, amount] = useWatch({
        control: form.control,
        name: ["paymentMethod", "cardId", "category", "amount"],
    })

    const activeCards = (cards.data ?? []).filter((card) => !card.isArchived)

    // Cashback preview. Only for credit, with a chosen card and a valid amount.
    const selectedCard = method === "Credit" ? cards.data?.find((card) => card.id === cardId) : undefined
    let estimate: { cents: number; rate: number } | null = null
    if (selectedCard && moneyAmountSchema.safeParse(amount).success) {
        const rule =
            selectedCard.rules.find((r) => r.category === category) ?? selectedCard.rules.find((r) => r.category === "Other")
        const rate = rule?.ratePercent ?? 0
        estimate = { cents: estimateCashbackCents(toCents(parseMoney(amount)), rate), rate }
    }

    async function save(values: Values, keepOpen: boolean) {
        setError(null)
        try {
            const saved = await create.mutateAsync({
                amount: parseMoney(values.amount),
                paymentMethod: values.paymentMethod,
                category: values.category,
                spentOn: values.spentOn,
                description: values.description.trim() || undefined,
                cardId: values.paymentMethod === "Credit" ? values.cardId : undefined,
            })

            toast.success("Expense added", {
                description: `${formatMoney(saved.amount)} on ${categoryLabels[saved.category]}`,
            })

            if (keepOpen) {
                // Keep the date, payment method, and card, which rarely change between entries.
                form.reset({ ...values, amount: "", description: "" })
                form.setFocus("amount")
            } else {
                onClose()
            }
        } catch (caught) {
            setError(caught instanceof ApiError ? (caught.detail ?? caught.title) : "Something went wrong. Please try again.")
        }
    }

    const busy = form.formState.isSubmitting

    return (
        <form onSubmit={form.handleSubmit((values) => save(values, false))} noValidate>
            <FieldGroup>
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
                            <FieldLabel htmlFor="expense-amount">Amount</FieldLabel>
                            <InputGroup>
                                <InputGroupAddon>
                                    <InputGroupText>$</InputGroupText>
                                </InputGroupAddon>
                                <InputGroupInput
                                    {...field}
                                    id="expense-amount"
                                    inputMode="decimal"
                                    autoComplete="off"
                                    placeholder="0.00"
                                    aria-invalid={fieldState.invalid}
                                />
                            </InputGroup>
                            {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                        </Field>
                    )}
                />

                <Controller
                    name="paymentMethod"
                    control={form.control}
                    render={({ field, fieldState }) => (
                        <FieldSet>
                            <FieldLegend variant="label">Paid with</FieldLegend>
                            <RadioGroup
                                name={field.name}
                                value={field.value}
                                onValueChange={(value) => {
                                    field.onChange(value)
                                    // A card only makes sense for credit, so clear it when switching away.
                                    if (value !== "Credit") form.setValue("cardId", "")
                                }}
                                className="grid grid-cols-1 gap-2 sm:grid-cols-3"
                            >
                                {paymentMethods.map((value) => (
                                    <FieldLabel key={value} htmlFor={`expense-method-${value}`}>
                                        <Field orientation="horizontal" data-invalid={fieldState.invalid}>
                                            <FieldContent>
                                                <FieldTitle>{paymentMethodLabels[value]}</FieldTitle>
                                            </FieldContent>
                                            <RadioGroupItem
                                                value={value}
                                                id={`expense-method-${value}`}
                                                aria-invalid={fieldState.invalid}
                                            />
                                        </Field>
                                    </FieldLabel>
                                ))}
                            </RadioGroup>
                        </FieldSet>
                    )}
                />

                {method === "Credit" && (
                    <Controller
                        name="cardId"
                        control={form.control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="expense-card">Card</FieldLabel>

                                {cards.isPending ? (
                                    <Skeleton className="h-9 w-full" />
                                ) : activeCards.length === 0 ? (
                                    <Alert>
                                        <AlertDescription>
                                            You have no active cards.{" "}
                                            <Link to="/cards" className="font-medium underline underline-offset-4">
                                                Add a card
                                            </Link>{" "}
                                            first.
                                        </AlertDescription>
                                    </Alert>
                                ) : (
                                    <Select name={field.name} value={field.value} onValueChange={field.onChange}>
                                        <SelectTrigger id="expense-card" aria-invalid={fieldState.invalid} className="w-full">
                                            <SelectValue placeholder="Choose a card" />
                                        </SelectTrigger>
                                        <SelectContent>
                                            {activeCards.map((card) => (
                                                <SelectItem key={card.id} value={card.id}>
                                                    {card.nickname}
                                                </SelectItem>
                                            ))}
                                        </SelectContent>
                                    </Select>
                                )}

                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />
                )}

                <Controller
                    name="category"
                    control={form.control}
                    render={({ field, fieldState }) => (
                        <Field data-invalid={fieldState.invalid}>
                            <FieldLabel htmlFor="expense-category">Category</FieldLabel>
                            <Select name={field.name} value={field.value} onValueChange={field.onChange}>
                                <SelectTrigger id="expense-category" aria-invalid={fieldState.invalid} className="w-full">
                                    <SelectValue />
                                </SelectTrigger>
                                <SelectContent>
                                    {categories.map((value) => (
                                        <SelectItem key={value} value={value}>
                                            {categoryLabels[value]}
                                        </SelectItem>
                                    ))}
                                </SelectContent>
                            </Select>
                        </Field>
                    )}
                />

                {estimate && (
                    <p className="text-sm text-muted-foreground">
                        Estimated cashback:{" "}
                        <span className="font-medium text-emerald-600 dark:text-emerald-400">
                            {formatMoney(fromCents(estimate.cents))}
                        </span>{" "}
                        ({estimate.rate}%)
                    </p>
                )}

                <Controller
                    name="spentOn"
                    control={form.control}
                    render={({ field, fieldState }) => (
                        <Field data-invalid={fieldState.invalid}>
                            <FieldLabel htmlFor="expense-date">Date</FieldLabel>
                            {/* A native date input gives a local YYYY-MM-DD string with no time zone conversion. */}
                            <Input
                                {...field}
                                id="expense-date"
                                type="date"
                                min={localIsoDateOffset(-730)}
                                max={localIsoDateOffset(1)}
                                aria-invalid={fieldState.invalid}
                            />
                            {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                        </Field>
                    )}
                />

                <Controller
                    name="description"
                    control={form.control}
                    render={({ field, fieldState }) => (
                        <Field data-invalid={fieldState.invalid}>
                            <FieldLabel htmlFor="expense-description">Description (optional)</FieldLabel>
                            <Input
                                {...field}
                                id="expense-description"
                                autoComplete="off"
                                placeholder="Coffee beans"
                                aria-invalid={fieldState.invalid}
                            />
                            {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                        </Field>
                    )}
                />

                {/* Disabled while saving, so a double click cannot create two expenses. */}
                <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
                    <Button type="button" variant="outline" disabled={busy} onClick={form.handleSubmit((v) => save(v, true))}>
                        Save and add another
                    </Button>
                    <Button type="submit" disabled={busy}>
                        {busy && <Spinner />}
                        Add expense
                    </Button>
                </div>
            </FieldGroup>
        </form>
    )
}

export function AddExpenseDialog({ open, onOpenChange }: { open: boolean; onOpenChange: (open: boolean) => void }) {
    return (
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="max-h-[90svh] overflow-y-auto sm:max-w-lg">
                <DialogHeader>
                    <DialogTitle>Add expense</DialogTitle>
                    <DialogDescription>Log a purchase. Cashback for credit cards is calculated for you.</DialogDescription>
                </DialogHeader>
                {/* Closed dialog content is unmounted, so every open starts with a fresh form and today's date. */}
                <ExpenseForm onClose={() => onOpenChange(false)} />
            </DialogContent>
        </Dialog>
    )
}