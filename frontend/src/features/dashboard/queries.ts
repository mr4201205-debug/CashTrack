// This file defines React Query hooks to fetch monthly dashboard data and update monthly budgets 
//while keeping cached metrics in sync.

import { keepPreviousData, useMutation, useQuery, useQueryClient } from "@tanstack/react-query"
import { api } from "@/lib/api"
import type { BudgetResponse, DashboardResponse } from "@/lib/types"
import type { YearMonth } from "./month"

export const dashboardKey = (year: number, month: number) => ["dashboard", year, month] as const

export function useDashboard({ year, month }: YearMonth) {
    return useQuery({
        queryKey: dashboardKey(year, month),
        queryFn: () => api.get<DashboardResponse>(`/api/dashboard/${year}/${month}`),
        staleTime: 30_000,
        // While the next month loads, keep showing the previous one instead of flashing skeletons.
        placeholderData: keepPreviousData,
    })
}

export function useSetBudget() {
    const queryClient = useQueryClient()

    return useMutation({
        mutationFn: ({ year, month, amount }: YearMonth & { amount: number }) =>
            api.put<BudgetResponse>(`/api/budgets/${year}/${month}`, { amount }),

        // Only the month that changed needs refreshing. Returning the promise makes the
        // mutation wait for fresh data, so the dialog closes on the new numbers.
        onSuccess: (_saved, { year, month }) =>
            queryClient.invalidateQueries({ queryKey: dashboardKey(year, month) }),
    })
}