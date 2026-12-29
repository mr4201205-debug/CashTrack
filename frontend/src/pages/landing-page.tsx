import { ArrowRight, CreditCard, Lock, PieChart, Wallet } from "lucide-react"
import { Link } from "react-router"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"

export function LandingPage() {
    return (
        <div className="relative isolate min-h-screen bg-background text-foreground flex flex-col">

            {/* Decorative radial spotlight (empty self-closing div so it doesn't block clicks) */}
            <div
                aria-hidden="true"
                className="pointer-events-none absolute inset-x-0 top-0 -z-10 h-[900px] bg-[radial-gradient(ellipse_90%_75%_at_50%_-10%,color-mix(in_oklab,var(--primary)_28%,transparent),transparent)]"
            />

            {/* Bottom Teal glow meeting Emerald in the middle */}
            <div
                aria-hidden="true"
                className="pointer-events-none absolute inset-x-0 bottom-0 -z-10 h-[900px] bg-[radial-gradient(ellipse_80%_60%_at_50%_110%,color-mix(in_oklab,var(--color-teal-500)_22%,transparent),transparent_75%)]"
            />

            {/* Top Navigation Bar (Logo left, Log in + Create account right) */}
            <header className="border-b border-border/60">
                <div className="mx-auto flex h-16 max-w-5xl items-center justify-between px-6">
                    <Link to="/" className="flex items-center gap-2 font-semibold tracking-tight">
                        <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-primary text-primary-foreground">
                            <Wallet className="h-4 w-4" />
                        </div>
                        <span className="text-lg">CashTrack</span>
                    </Link>

                    <nav className="flex items-center gap-3">
                        <Button variant="ghost" asChild>
                            <Link to="/login">Log in</Link>
                        </Button>
                        <Button asChild>
                            <Link to="/register">Create account</Link>
                        </Button>
                    </nav>
                </div>
            </header>

            {/* Centered Hero Section */}
            <main className="mx-auto flex w-full max-w-5xl flex-1 flex-col justify-center px-6 py-16">
                <div className="mx-auto max-w-2xl text-center space-y-6">
                    <h1 className="text-4xl font-bold tracking-tight sm:text-5xl">
                        Budget Better, Live Better
                    </h1>
                    <p className="text-base text-muted-foreground sm:text-lg">
                        Track every cash and credit expense, calculate per-category card rewards automatically, and lock in monthly budget snapshots.
                    </p>

                    <div className="flex flex-wrap items-center justify-center gap-3 pt-2">
                        <Button size="lg" asChild>
                            <Link to="/register">
                                Get started
                                <ArrowRight className="ml-2 h-4 w-4" />
                            </Link>
                        </Button>
                        <Button size="lg" variant="outline" asChild>
                            <Link to="/login">Log in to your account</Link>
                        </Button>
                    </div>
                </div>

                {/* 3 Feature Cards matching the CashTrack Domain */}
                <div className="mt-16 grid gap-6 sm:grid-cols-3">
                    <Card>
                        <CardHeader>
                            <CreditCard className="h-5 w-5 text-primary mb-2" />
                            <CardTitle className="text-base">Card Cashback Rules</CardTitle>
                            <CardDescription>
                                Set each card's cashback percentage by category, like dining, groceries, or gas.
                            </CardDescription>
                        </CardHeader>
                        <CardContent className="text-sm text-muted-foreground">
                            CashTrack automatically calculates your rewards on every credit card purchase.
                        </CardContent>
                    </Card>

                    <Card>
                        <CardHeader>
                            <PieChart className="h-5 w-5 text-primary mb-2" />
                            <CardTitle className="text-base">Monthly Budgets</CardTitle>
                            <CardDescription>
                                Set a monthly spending limit and watch how much room you have left in real time.
                            </CardDescription>
                        </CardHeader>
                        <CardContent className="text-sm text-muted-foreground">
                            Deleted an expense by mistake? Bring it back with one click anytime within 7 days.
                        </CardContent>
                    </Card>

                    <Card>
                        <CardHeader>
                            <Lock className="h-5 w-5 text-primary mb-2" />
                            <CardTitle className="text-base">Summaries</CardTitle>
                            <CardDescription>
                                Get an automatic, permanent breakdown of your spending and cashback at the end of every month.
                            </CardDescription>
                        </CardHeader>
                        <CardContent className="text-sm text-muted-foreground">
                            Your account stays private and secure—only you can see your financial data.
                        </CardContent>
                    </Card>
                </div>
            </main>

            {/* Footer */}
            <footer className="border-t border-border/60 py-6 text-center text-xs text-muted-foreground">
                CashTrack Personal Finance &amp; Rewards Tracker
            </footer>
        </div>
    )
}
