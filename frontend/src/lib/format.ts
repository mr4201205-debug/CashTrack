const money = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" })

// Formatting only. Never add up money in JavaScript: totals come from the server.
export const formatMoney = (amount: number) => money.format(amount)

// The user's LOCAL calendar date as YYYY-MM-DD. Do NOT use toISOString(): that gives the UTC date,
// which is "tomorrow" for an evening user in New York.
export function toLocalIsoDate(date: Date = new Date()): string {
    const year = date.getFullYear()
    const month = String(date.getMonth() + 1).padStart(2, "0")
    const day = String(date.getDate()).padStart(2, "0")
    return `${year}-${month}-${day}`
}

// The year and month the dashboard should ask for, from the user's own clock.
export function currentYearMonth() {
    const now = new Date()
    return { year: now.getFullYear(), month: now.getMonth() + 1 }
}