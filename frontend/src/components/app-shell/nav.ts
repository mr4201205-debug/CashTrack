import { CreditCard, History, LayoutDashboard, Receipt } from "lucide-react"

// One list drives the sidebar and the page titles.
export const navItems = [
    { title: "Dashboard", to: "/dashboard", icon: LayoutDashboard },
    { title: "Expenses", to: "/expenses", icon: Receipt },
    { title: "Cards", to: "/cards", icon: CreditCard },
    { title: "History", to: "/history", icon: History },
] as const