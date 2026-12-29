import { Outlet, useLocation } from "react-router"
import { Separator } from "@/components/ui/separator"
import { SidebarInset, SidebarProvider, SidebarTrigger } from "@/components/ui/sidebar"
import { useSession } from "@/features/auth/session"
import { AppSidebar } from "./app-sidebar"
import { navItems } from "./nav"

export function AppShell() {
    const session = useSession()
    const { pathname } = useLocation()

    // RequireAuth guarantees a user exists, but TypeScript does not know that.
    const user = session.data
    if (!user) return null

    const current = navItems.find((item) => (item.to === "/" ? pathname === "/" : pathname.startsWith(item.to)))

    return (
        <SidebarProvider>
            <AppSidebar user={user} />
            <SidebarInset>
                <header className="flex h-14 shrink-0 items-center gap-2 border-b px-4">
                    <SidebarTrigger className="-ml-1" />
                    <Separator orientation="vertical" className="mr-2 data-[orientation=vertical]:h-4" />
                    <h1 className="text-sm font-medium">{current?.title ?? "CashTrack"}</h1>
                </header>
                <main className="flex-1 p-4 md:p-6">
                    <Outlet />
                </main>
            </SidebarInset>
        </SidebarProvider>
    )
}