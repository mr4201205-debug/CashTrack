import { useState } from "react"
import { Plus, Receipt } from "lucide-react"
import { toast } from "sonner"
import { QueryError } from "@/components/query-error"
import { Button } from "@/components/ui/button"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useCards } from "@/features/cards/queries"
import { formatMonthLabel } from "@/features/dashboard/month"
import { MonthPicker } from "@/features/dashboard/month-picker"
import { useSelectedMonth } from "@/features/dashboard/use-selected-month"
import { AddExpenseDialog } from "@/features/expenses/add-expense-dialog"
import { ExpenseTable } from "@/features/expenses/expense-table"
import { useDeleteExpense, useExpenses, useRestoreExpense } from "@/features/expenses/queries"
import { ApiError } from "@/lib/api"
import { categoryLabels } from "@/lib/domain"
import { formatMoney } from "@/lib/format"
import { fromCents, sumCents } from "@/lib/money"
import type { ExpenseResponse } from "@/lib/types"
import { cn } from "@/lib/utils"

const messageOf = (error: unknown) =>
    error instanceof ApiError ? (error.detail ?? error.title) : "Something went wrong. Please try again."

function TableSkeleton() {
    return (
        <div className="space-y-2" aria-busy="true" aria-label="Loading expenses">
            {Array.from({ length: 6 }).map((_, index) => (
                <Skeleton key={index} className="h-10 w-full" />
            ))}
        </div>
    )
}

export function ExpensesPage() {
    const { selected, select } = useSelectedMonth()
    const [addOpen, setAddOpen] = useState(false)

    const expenses = useExpenses(selected)
    const cards = useCards()
    const remove = useDeleteExpense()
    const restore = useRestoreExpense()

    const cardNames = new Map<string, string>((cards.data ?? []).map((card) => [card.id, card.nickname]))
    const list = expenses.data ?? []

    function handleDelete(expense: ExpenseResponse) {
        remove.mutate(expense, {
            onSuccess: () =>
                // Delete first, then offer Undo. The API keeps the row for 7 days, so this is safe.
                toast("Expense deleted", {
                    description: `${formatMoney(expense.amount)} on ${categoryLabels[expense.category]}`,
                    duration: 8000,
                    action: {
                        label: "Undo",
                        onClick: () => restore.mutate(expense, { onError: (error) => toast.error(messageOf(error)) }),
                    },
                }),
            onError: (error) => toast.error(messageOf(error)),
        })
    }

    return (
        <div className="space-y-6">
            <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
                <div className="space-y-1">
                    <h2 className="text-2xl font-semibold tracking-tight">Expenses</h2>
                    {expenses.data && (
                        <p className="text-sm text-muted-foreground">
                            {list.length} {list.length === 1 ? "expense" : "expenses"},{" "}
                            <span className="tabular-nums">{formatMoney(fromCents(sumCents(list.map((e) => e.amount))))}</span> total
                        </p>
                    )}
                </div>
                <div className="flex flex-wrap items-center gap-2">
                    <MonthPicker value={selected} onChange={select} />
                    <Button onClick={() => setAddOpen(true)}>
                        <Plus />
                        Add expense
                    </Button>
                </div>
            </div>

            {expenses.isError ? (
                <QueryError error={expenses.error} onRetry={() => expenses.refetch()} />
            ) : expenses.isPending || !expenses.data ? (
                <TableSkeleton />
            ) : list.length === 0 ? (
                <Card>
                    <CardContent className="flex flex-col items-center gap-3 py-12 text-center">
                        <span className="flex size-12 items-center justify-center rounded-full bg-muted">
                            <Receipt className="size-5 text-muted-foreground" />
                        </span>
                        <div className="space-y-1">
                            <p className="font-medium">No expenses in {formatMonthLabel(selected)}</p>
                            <p className="text-sm text-muted-foreground">Add your first expense to see it here.</p>
                        </div>
                        <Button variant="outline" size="sm" onClick={() => setAddOpen(true)}>
                            Add an expense
                        </Button>
                    </CardContent>
                </Card>
            ) : (
                <div className={cn("rounded-lg border transition-opacity", expenses.isPlaceholderData && "opacity-60")}>
                    <ExpenseTable
                        expenses={list}
                        cardNames={cardNames}
                        deletingId={remove.isPending ? remove.variables?.id : undefined}
                        onDelete={handleDelete}
                    />
                </div>
            )}

            <AddExpenseDialog open={addOpen} onOpenChange={setAddOpen} />
        </div>
    )
}