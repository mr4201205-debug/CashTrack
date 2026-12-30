import { Fragment } from "react"
import { Banknote, CreditCard, Landmark, Trash2 } from "lucide-react"
import { Button } from "@/components/ui/button"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { categoryLabels, paymentMethodLabels } from "@/lib/domain"
import { formatDayLabel, formatMoney } from "@/lib/format"
import { fromCents, sumCents } from "@/lib/money"
import type { ExpenseResponse } from "@/lib/types"

const methodIcons = { Cash: Banknote, Debit: Landmark, Credit: CreditCard } as const

// The API returns expenses newest first. A Map keeps that order while grouping by day.
function groupByDay(expenses: ExpenseResponse[]) {
    const groups = new Map<string, ExpenseResponse[]>()
    for (const expense of expenses) {
        const list = groups.get(expense.spentOn)
        if (list) list.push(expense)
        else groups.set(expense.spentOn, [expense])
    }
    return [...groups]
}

interface ExpenseTableProps {
    expenses: ExpenseResponse[]
    cardNames: Map<string, string>
    deletingId?: string
    onDelete: (expense: ExpenseResponse) => void
}

export function ExpenseTable({ expenses, cardNames, deletingId, onDelete }: ExpenseTableProps) {
    return (
        <Table>
            <TableHeader>
                <TableRow>
                    <TableHead>Description</TableHead>
                    <TableHead>Category</TableHead>
                    <TableHead>Paid with</TableHead>
                    <TableHead className="text-right">Amount</TableHead>
                    <TableHead className="text-right">Cashback</TableHead>
                    <TableHead className="w-10">
                        <span className="sr-only">Actions</span>
                    </TableHead>
                </TableRow>
            </TableHeader>

            <TableBody>
                {groupByDay(expenses).map(([day, items]) => (
                    <Fragment key={day}>
                        {/* One header row per day, with that day's subtotal (added in whole cents). */}
                        <TableRow className="bg-muted/40 hover:bg-muted/40">
                            <TableCell colSpan={3} className="font-medium">
                                {formatDayLabel(day)}
                            </TableCell>
                            <TableCell className="text-right font-medium tabular-nums">
                                {formatMoney(fromCents(sumCents(items.map((item) => item.amount))))}
                            </TableCell>
                            <TableCell colSpan={2} />
                        </TableRow>

                        {items.map((expense) => {
                            const Icon = methodIcons[expense.paymentMethod]
                            const card = expense.cardId ? (cardNames.get(expense.cardId) ?? "Unknown card") : null
                            const label = expense.description ?? categoryLabels[expense.category]

                            return (
                                <TableRow key={expense.id}>
                                    <TableCell className="max-w-48 truncate">
                                        {expense.description ?? <span className="text-muted-foreground">No description</span>}
                                    </TableCell>
                                    <TableCell>{categoryLabels[expense.category]}</TableCell>
                                    <TableCell>
                                        <div className="flex items-center gap-2">
                                            <Icon className="size-4 shrink-0 text-muted-foreground" />
                                            <span>{card ?? paymentMethodLabels[expense.paymentMethod]}</span>
                                        </div>
                                    </TableCell>
                                    <TableCell className="text-right tabular-nums">{formatMoney(expense.amount)}</TableCell>
                                    <TableCell className="text-right tabular-nums">
                                        {expense.cashbackAmount > 0 ? (
                                            <span className="text-emerald-600 dark:text-emerald-400">{formatMoney(expense.cashbackAmount)}</span>
                                        ) : (
                                            <span className="text-muted-foreground">-</span>
                                        )}
                                    </TableCell>
                                    <TableCell>
                                        <Button
                                            variant="ghost"
                                            size="icon"
                                            aria-label={`Delete ${label}`}
                                            disabled={deletingId === expense.id}
                                            onClick={() => onDelete(expense)}
                                        >
                                            <Trash2 />
                                        </Button>
                                    </TableCell>
                                </TableRow>
                            )
                        })}
                    </Fragment>
                ))}
            </TableBody>
        </Table>
    )
}