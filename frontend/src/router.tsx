import { createBrowserRouter } from "react-router"
import { GuestOnly, RequireAuth } from "@/components/auth/route-guards"
import { AppShell } from "@/components/app-shell/app-shell"
import { DashboardPage } from "@/pages/dashboard-page"
import { LoginPage } from "@/pages/login-page"
import { NotFoundPage } from "@/pages/not-found-page"
import { PlaceholderPage } from "@/pages/placeholder-page"
import { RegisterPage } from "@/pages/register-page"
import {LandingPage } from "@/pages/landing-page"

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
                    { path: "/dashboard", element: <DashboardPage /> },
                    {
                        path: "/expenses",
                        element: <PlaceholderPage title="Expenses" text="Your daily spending table and the add-expense form." />,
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