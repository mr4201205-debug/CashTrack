import { createBrowserRouter } from "react-router"
import { GuestOnly, RequireAuth } from "@/components/auth/route-guards"
import { AppShell } from "@/components/app-shell/app-shell"
import { LoginPage } from "@/pages/login-page"
import { NotFoundPage } from "@/pages/not-found-page"
import { PlaceholderPage } from "@/pages/placeholder-page"
import { RegisterPage } from "@/pages/register-page"
import { LandingPage } from "@/pages/landing-page"
import { lazy, Suspense } from "react"

const DashboardPage = lazy(() =>
    import("@/pages/dashboard-page").then((m) => ({ default: m.DashboardPage })),
)

const ExpensesPage = lazy(() =>
    import("@/pages/expenses-page").then((m) => ({ default: m.ExpensesPage })),
)



// Routes without a path are "layout routes": they wrap their children without adding to the URL.
export const router = createBrowserRouter([
    {
        element: <GuestOnly />,
        children: [
            { path: "/", element: <LandingPage /> },
            { path: "/login", element: <LoginPage /> },
            { path: "/register", element: <RegisterPage /> },
        ],
    },
    {
        element: <RequireAuth />,
        children: [
            {
                element: <AppShell />,
                children: [
                    {
                        path: "/dashboard", element: (
                            <Suspense fallback={<div className="p-6 text-sm text-muted-foreground">Loading dashboard...</div>}>
                                <DashboardPage />
                            </Suspense>
                        ),
                    },
                    {
                        path: "/expenses",
                        element: (
                            <Suspense fallback={<div className="p-6 text-sm text-muted-foreground">Loading expenses...</div>}>
                                <ExpensesPage />
                            </Suspense>),
                    },
                    {
                        path: "/cards",
                        element: <PlaceholderPage title="Cards" text="Manage cards and per-category cashback rates." />,
                    },
                    {
                        path: "/history",
                        element: <PlaceholderPage title="History" text="Monthly summaries." />,
                    },
                ],
            },
        ],
    },
    { path: "*", element: <NotFoundPage /> },

])


