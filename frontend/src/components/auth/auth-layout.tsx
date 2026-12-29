import type { ReactNode } from "react"
import { CreditCard, PiggyBank, ShieldCheck, Wallet } from "lucide-react"

const highlights = [
    { icon: PiggyBank, title: "Budget with clarity", text: "Set a monthly budget and see what is left at a glance." },
    { icon: CreditCard, title: "Cashback per card", text: "Track rewards by card and category, calculated for you." },
    { icon: ShieldCheck, title: "Private by design", text: "We never store card info." },
]

interface AuthLayoutProps {
    title: string
    subtitle: string
    footer: ReactNode
    children: ReactNode
}

// Split screen: a brand panel on large screens, the form everywhere.
export function AuthLayout({ title, subtitle, footer, children }: AuthLayoutProps) {
    return (
        <div className="grid min-h-svh lg:grid-cols-2">
            <div className="hidden flex-col justify-between bg-primary p-10 text-primary-foreground lg:flex">
                <div className="flex items-center gap-2 text-lg font-semibold">
                    <span className="flex size-8 items-center justify-center rounded-lg bg-primary-foreground/15">
                        <Wallet className="size-4" />
                    </span>
                    CashTrack
                </div>

                <div className="space-y-8">
                    <h2 className="text-3xl font-semibold leading-tight">Know where every dollar goes.</h2>
                    <ul className="space-y-5">
                        {highlights.map(({ icon: Icon, title: itemTitle, text }) => (
                            <li key={itemTitle} className="flex gap-3">
                                <Icon className="mt-0.5 size-5 shrink-0" />
                                <div>
                                    <p className="font-medium">{itemTitle}</p>
                                    <p className="text-sm text-primary-foreground/70">{text}</p>
                                </div>
                            </li>
                        ))}
                    </ul>
                </div>

                <p className="text-sm text-primary-foreground/70">A personal finance tracker.</p>
            </div>

            <div className="flex flex-col justify-center p-6 md:p-10">
                <div className="mx-auto w-full max-w-sm space-y-6">
                    <div className="space-y-1.5">
                        <h1 className="text-2xl font-semibold tracking-tight">{title}</h1>
                        <p className="text-sm text-muted-foreground">{subtitle}</p>
                    </div>
                    {children}
                    <p className="text-center text-sm text-muted-foreground">{footer}</p>
                </div>
            </div>
        </div>
    )
}