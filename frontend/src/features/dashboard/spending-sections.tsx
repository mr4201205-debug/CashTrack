// This file defines the dashboard's horizontal category spending bar chart, 
//payment method progress breakdown, and empty month fallback card.

import { Banknote, CreditCard, Landmark, Receipt } from "lucide-react"
import { Link } from "react-router"
import { Bar, BarChart, CartesianGrid, LabelList, XAxis, YAxis } from "recharts"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { type ChartConfig, ChartContainer } from "@/components/ui/chart"
import { categoryLabels, paymentMethodLabels } from "@/lib/domain"
import { formatMoney } from "@/lib/format"
import type { DashboardResponse } from "@/lib/types"
import { formatMonthLabel, type YearMonth } from "./month"

const chartConfig = {
    spent: { label: "Spent", color: "var(--chart-1)" },
} satisfies ChartConfig

export function CategoryChartCard({ data }: { data: DashboardResponse }) {
    const rows = data.byCategory.map((c) => ({ label: categoryLabels[c.category], spent: c.spent }))
    // One bar every 44 pixels, with a sensible minimum so a single bar does not look tiny.
    const height = Math.max(160, rows.length * 44)

    return (
        <Card className="lg:col-span-2">
            <CardHeader>
                <CardTitle>Spending by category</CardTitle>
                <CardDescription>All payment methods, largest first.</CardDescription>
            </CardHeader>
            <CardContent>
                <ChartContainer config={chartConfig} className="w-full" style={{ height }} aria-label="Spending by category">
                    <BarChart accessibilityLayer data={rows} layout="vertical" margin={{ left: 0, right: 80 }}>
                        <CartesianGrid horizontal={false} />
                        <YAxis dataKey="label" type="category" tickLine={false} axisLine={false} width={100} />
                        <XAxis type="number" hide />
                        <Bar dataKey="spent" fill="var(--color-spent)" radius={4}>
                            <LabelList
                                dataKey="spent"
                                position="right"
                                className="fill-foreground text-xs"
                                formatter={(value: unknown) => formatMoney(Number(value))}
                            />
                        </Bar>
                    </BarChart>
                </ChartContainer>
            </CardContent>
        </Card>
    )
}

const methodIcons = { Cash: Banknote, Debit: Landmark, Credit: CreditCard } as const

export function PaymentMethodsCard({ data }: { data: DashboardResponse }) {
    return (
        <Card>
            <CardHeader>
                <CardTitle>By payment method</CardTitle>
                <CardDescription>How you paid this month.</CardDescription>
            </CardHeader>
            <CardContent>
                <ul className="space-y-4">
                    {data.byPaymentMethod.map((row) => {
                        const Icon = methodIcons[row.paymentMethod]
                        // Only used to size the bar. The money totals themselves come from the server.
                        const share = data.totalSpent > 0 ? (row.spent / data.totalSpent) * 100 : 0

                        return (
                            <li key={row.paymentMethod}>
                                <div className="flex items-center gap-3">
                                    <span className="flex size-8 shrink-0 items-center justify-center rounded-lg bg-muted">
                                        <Icon className="size-4" />
                                    </span>
                                    <div className="min-w-0 flex-1">
                                        <p className="text-sm font-medium">{paymentMethodLabels[row.paymentMethod]}</p>
                                        <p className="text-xs text-muted-foreground">
                                            {row.count} {row.count === 1 ? "purchase" : "purchases"}
                                        </p>
                                    </div>
                                    <p className="text-sm font-medium tabular-nums">{formatMoney(row.spent)}</p>
                                </div>
                                <div className="mt-2 h-1.5 overflow-hidden rounded-full bg-muted" aria-hidden="true">
                                    <div className="h-full rounded-full bg-primary/70" style={{ width: `${share}%` }} />
                                </div>
                            </li>
                        )
                    })}
                </ul>
            </CardContent>
        </Card>
    )
}

// Shown in place of the chart and payment methods when the month has no spending.
export function EmptyMonthCard({ period }: { period: YearMonth }) {
    return (
        <Card className="lg:col-span-3">
            <CardContent className="flex flex-col items-center gap-3 py-12 text-center">
                <span className="flex size-12 items-center justify-center rounded-full bg-muted">
                    <Receipt className="size-5 text-muted-foreground" />
                </span>
                <div className="space-y-1">
                    <p className="font-medium">No expenses in {formatMonthLabel(period)} yet</p>
                    <p className="text-sm text-muted-foreground">Add an expense and your spending breakdown will show up here.</p>
                </div>
                <Button asChild variant="outline" size="sm">
                    <Link to="/expenses">Go to expenses</Link>
                </Button>
            </CardContent>
        </Card>
    )
}