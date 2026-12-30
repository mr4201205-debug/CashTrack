import { keepPreviousData, useMutation, useQuery, useQueryClient, type QueryClient } from "@tanstack/react-query"
import { dashboardKey } from "@/features/dashboard/queries"
import type { YearMonth } from "@/features/dashboard/month"
import { api } from "@/lib/api"
import type { Category, PaymentMethod } from "@/lib/domain"
import type { ExpenseResponse } from "@/lib/types"

export const expensesKey = (year: number, month: number) => ["expenses", year, month] as const

export interface NewExpense {
    amount: number
    paymentMethod: PaymentMethod
    category: Category
    spentOn: string
    description?: string
    cardId?: string
}

export function useExpenses({ year, month }: YearMonth) {
    return useQuery({
        queryKey: expensesKey(year, month),
        queryFn: () => api.get<ExpenseResponse[]>(`/api/expenses/${year}/${month}`),
        staleTime: 30_000,
        placeholderData: keepPreviousData,
    })
}

// An expense changes the list AND the dashboard of ITS OWN month, which may not be the month on screen.
function refreshMonthOf(queryClient: QueryClient, spentOn: string) {
    const [year, month] = spentOn.split("-").map(Number)
    return Promise.all([
        queryClient.invalidateQueries({ queryKey: expensesKey(year, month) }),
        queryClient.invalidateQueries({ queryKey: dashboardKey(year, month) }),
    ])
}

export function useCreateExpense() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: (expense: NewExpense) => api.post<ExpenseResponse>("/api/expenses", expense),
        onSuccess: (saved) => refreshMonthOf(queryClient, saved.spentOn),
    })
}

export function useDeleteExpense() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: (expense: ExpenseResponse) => api.delete<void>(`/api/expenses/${expense.id}`),
        onSuccess: (_result, expense) => refreshMonthOf(queryClient, expense.spentOn),
    })
}

// Undo for a delete. The API allows this for 7 days.
export function useRestoreExpense() {
    const queryClient = useQueryClient()
    return useMutation({
        mutationFn: (expense: ExpenseResponse) => api.post<ExpenseResponse>(`/api/expenses/${expense.id}/restore`),
        onSuccess: (_result, expense) => refreshMonthOf(queryClient, expense.spentOn),
    })
}