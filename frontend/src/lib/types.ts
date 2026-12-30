// What the API returns for "who is logged in" (/api/auth/me and /api/auth/login).
import type { Category, PaymentMethod } from "@/lib/domain"

// What the API returns for "who is logged in" (/api/auth/me and /api/auth/login).
//interface is a blueprint that describes the exact shape (property names and data types) of a JSON object.
export interface SessionUser {
    userId: string
    email: string
}

export interface PaymentMethodTotal {
    paymentMethod: PaymentMethod
    spent: number
    count: number
}

export interface CategoryTotal {
    category: Category
    spent: number
    cashback: number
}

export interface CardSummary {
    cardId: string
    nickname: string
    isArchived: boolean
    spent: number
    cashback: number
    count: number
    categories: CategoryTotal[]
}

// Mirrors GET /api/dashboard/{year}/{month}. Null means "no budget set for this month".
export interface DashboardResponse {
    year: number
    month: number
    budget: number | null
    totalSpent: number
    remaining: number | null
    percentUsed: number | null
    isOverBudget: boolean
    cashbackTotal: number
    byPaymentMethod: PaymentMethodTotal[]
    byCategory: CategoryTotal[]
    creditCards: CardSummary[]
}

export interface BudgetResponse {
    year: number
    month: number
    amount: number
}

export interface CashbackRule {
    category: Category
    ratePercent: number
}

// Mirrors the API's card response.
export interface CardResponse {
    id: string
    nickname: string
    isArchived: boolean
    rules: CashbackRule[]
}

// Mirrors the API's expense response. spentOn is a plain "YYYY-MM-DD" string.
export interface ExpenseResponse {
    id: string
    amount: number
    paymentMethod: PaymentMethod
    cardId: string | null
    category: Category
    description: string | null
    spentOn: string
    cashbackRatePercent: number
    cashbackAmount: number
}export interface CashbackRule {
  category: Category
  ratePercent: number
}

// Mirrors the API's card response.
export interface CardResponse {
  id: string
  nickname: string
  isArchived: boolean
  rules: CashbackRule[]
}

// Mirrors the API's expense response. spentOn is a plain "YYYY-MM-DD" string.
export interface ExpenseResponse {
  id: string
  amount: number
  paymentMethod: PaymentMethod
  cardId: string | null
  category: Category
  description: string | null
  spentOn: string
  cashbackRatePercent: number
  cashbackAmount: number
}