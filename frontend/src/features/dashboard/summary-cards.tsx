// This feature renders a responsive four-card summary grid displaying the monthly budget, 
//total spending with a progress bar, remaining balance status, and cashback earned.

import { Badge } from "@/components/ui/badge"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { formatMoney } from "@/lib/format"
import { cn } from "@/lib/utils"
import type { DashboardResponse } from "@/lib/types"
import { BudgetDialog } from "./budget-dialog"
import type { YearMonth } from "./month"

export function SummaryCards({ data, period }: { data: DashboardResponse; period: YearMonth }) {
    const percent = data.percentUsed ?? 0
    const barWidth = Math.min(percent, 100) // a bar cannot be wider than its track
    const creditPurchases = data.byPaymentMethod.find((m) => m.paymentMethod === "Credit")?.count ?? 0
    const negative = data.remaining !== null && data.remaining < 0

    return (
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
            <Card>
                <CardHeader>
                    <CardDescription>Monthly budget</CardDescription>
                    <CardTitle className="text-2xl tabular-nums">
                        {data.budget === null ? "Not set" : formatMoney(data.budget)}
                    </CardTitle>
                </CardHeader>
                <CardContent>
                    <BudgetDialog period={period} currentBudget={data.budget} />
                </CardContent>
            </Card>

            <Card>
                <CardHeader>
                    <CardDescription>Spent this month</CardDescription>
                    <CardTitle className="text-2xl tabular-nums">{formatMoney(data.totalSpent)}</CardTitle>
                </CardHeader>
                <CardContent>
                    {data.budget === null ? (
                        <p className="text-xs text-muted-foreground">Set a budget to track your progress.</p>
                    ) : (
                        <div className="space-y-2">
                            <div
                                role="progressbar"
                                aria-label="Budget used"
                                aria-valuemin={0}
                                aria-valuemax={100}
                                aria-valuenow={Math.round(barWidth)}
                                className="h-2 overflow-hidden rounded-full bg-muted"
                            >
                                <div
                                    className={cn("h-full rounded-full transition-all", data.isOverBudget ? "bg-destructive" : "bg-primary")}
                                    style={{ width: `${barWidth}%` }}
                                />
                            </div>
                            <p className="text-xs text-muted-foreground">
                                {percent.toLocaleString("en-US", { maximumFractionDigits: 1 })}% of budget used
                            </p>
                        </div>
                    )}
                </CardContent>
            </Card>

            <Card>
                <CardHeader>
                    <CardDescription>Remaining</CardDescription>
                    <CardTitle className={cn("text-2xl tabular-nums", negative && "text-destructive")}>
                        {data.remaining === null ? "Not set" : formatMoney(data.remaining)}
                    </CardTitle>
                </CardHeader>
                <CardContent>
                    {data.budget === null ? (
                        <p className="text-xs text-muted-foreground">Needs a budget.</p>
                    ) : data.isOverBudget ? (
                        <Badge variant="destructive">Over budget</Badge>
                    ) : (
                        <Badge variant="secondary">On track</Badge>
                    )}
                </CardContent>
            </Card>

            <Card>
                <CardHeader>
                    <CardDescription>Cashback earned</CardDescription>
                    <CardTitle className="text-2xl tabular-nums text-emerald-600 dark:text-emerald-400">
                        {formatMoney(data.cashbackTotal)}
                    </CardTitle>
                </CardHeader>
                <CardContent>
                    <p className="text-xs text-muted-foreground">
                        From {creditPurchases} credit card {creditPurchases === 1 ? "purchase" : "purchases"}
                    </p>
                </CardContent>
            </Card>
        </div>
    )
}