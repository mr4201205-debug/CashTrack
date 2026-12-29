import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { useSession } from "@/features/auth/session"

const kpis = [
    { title: "Monthly budget", hint: "Set your budget on Day 12" },
    { title: "Spent this month", hint: "Totals come from the server" },
    { title: "Remaining", hint: "Budget minus spending" },
    { title: "Cashback earned", hint: "Across all your cards" },
]

export function DashboardPage() {
    const session = useSession()
    const name = session.data?.email.split("@")[0]

    return (
        <div className="space-y-6">
            <div className="space-y-1">
                <h2 className="text-2xl font-semibold tracking-tight">Welcome, {name}</h2>
                <p className="text-sm text-muted-foreground">Here is where your monthly picture will appear.</p>
            </div>

            <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
                {kpis.map((kpi) => (
                    <Card key={kpi.title}>
                        <CardHeader>
                            <CardDescription>{kpi.title}</CardDescription>
                            <CardTitle className="text-2xl tabular-nums">
                                <Skeleton className="h-8 w-28" />
                            </CardTitle>
                        </CardHeader>
                        <CardContent>
                            <p className="text-xs text-muted-foreground">{kpi.hint}</p>
                        </CardContent>
                    </Card>
                ))}
            </div>
        </div>
    )
}