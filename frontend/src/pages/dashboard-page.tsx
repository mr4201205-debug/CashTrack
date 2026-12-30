import { QueryError } from "@/components/query-error"
import { Card, CardContent, CardHeader } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { CreditCardsSection } from "@/features/dashboard/credit-cards-section"
import { MonthPicker } from "@/features/dashboard/month-picker"
import { useDashboard } from "@/features/dashboard/queries"
import { CategoryChartCard, EmptyMonthCard, PaymentMethodsCard } from "@/features/dashboard/spending-sections"
import { SummaryCards } from "@/features/dashboard/summary-cards"
import { cn } from "@/lib/utils"
import { useSelectedMonth } from "@/features/dashboard/use-selected-month"

function DashboardSkeleton() {
    return (
        <div className="space-y-6" aria-busy="true" aria-label="Loading dashboard">
            <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
                {Array.from({ length: 4 }).map((_, index) => (
                    <Card key={index}>
                        <CardHeader>
                            <Skeleton className="h-4 w-24" />
                            <Skeleton className="mt-2 h-8 w-32" />
                        </CardHeader>
                        <CardContent>
                            <Skeleton className="h-8 w-24" />
                        </CardContent>
                    </Card>
                ))}
            </div>
            <div className="grid gap-4 lg:grid-cols-3">
                <Skeleton className="h-72 lg:col-span-2" />
                <Skeleton className="h-72" />
            </div>
        </div>
    )
}

export function DashboardPage() {

    // The month comes from the URL. With none, we use the user's own clock (never the server's).
    const { selected, select: selectMonth } = useSelectedMonth()

    const dashboard = useDashboard(selected)

    
    const data = dashboard.data

    return (
        <div className="space-y-6">
            <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                <div className="space-y-1">
                    <h2 className="text-2xl font-semibold tracking-tight">Dashboard</h2>
                    <p className="text-sm text-muted-foreground">Your budget, spending, and cashback for the month.</p>
                </div>
                <MonthPicker value={selected} onChange={selectMonth} />
            </div>

            {dashboard.isError ? (
                <QueryError error={dashboard.error} onRetry={() => dashboard.refetch()} />
            ) : dashboard.isPending || !data ? (
                <DashboardSkeleton />
            ) : (
                // While the next month loads, the old numbers stay visible but dimmed.
                <div className={cn("space-y-6 transition-opacity", dashboard.isPlaceholderData && "opacity-60")}>
                    <SummaryCards data={data} period={selected} />

                    <div className="grid gap-4 lg:grid-cols-3">
                        {data.byCategory.length > 0 ? (
                            <>
                                <CategoryChartCard data={data} />
                                <PaymentMethodsCard data={data} />
                            </>
                        ) : (
                            <EmptyMonthCard period={selected} />
                        )}
                    </div>

                    <CreditCardsSection cards={data.creditCards} />
                </div>
            )}
        </div>
    )
}