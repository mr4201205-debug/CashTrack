import { StrictMode } from "react"
import { createRoot } from "react-dom/client"
import { QueryClientProvider } from "@tanstack/react-query"
import { TooltipProvider } from "@/components/ui/tooltip"
import { RouterProvider } from "react-router/dom"
import { queryClient } from "@/lib/query-client"
import { router } from "@/router"
import "./index.css"
import { Toaster } from "@/components/ui/sonner"

// With React Router's data mode, createBrowserRouter comes from "react-router"
// and RouterProvider comes from "react-router/dom".
createRoot(document.getElementById("root")!).render(
    <StrictMode>
        <QueryClientProvider client={queryClient}>
            <TooltipProvider>
                <RouterProvider router={router} />
                <Toaster richColors position="bottom-right" />
            </TooltipProvider>
        </QueryClientProvider>
    </StrictMode>,
)