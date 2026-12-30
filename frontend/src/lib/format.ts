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

// Today plus or minus whole days, as a local "YYYY-MM-DD" string.
export function localIsoDateOffset(days: number): string {
    const date = new Date()
    date.setDate(date.getDate() + days)
    return toLocalIsoDate(date)
}

// "2026-12-29" becomes a Date at LOCAL midnight. We never call new Date("2026-12-29"),
// because that string means UTC midnight and shows the previous day somewhere else.
export function parseIsoDate(iso: string): Date {
    const [year, month, day] = iso.split("-").map(Number)
    return new Date(year, month - 1, day)
}

// "Tue, Dec 29"
export const formatDayLabel = (iso: string) =>
    new Intl.DateTimeFormat("en-US", { weekday: "short", month: "short", day: "numeric" }).format(parseIsoDate(iso))