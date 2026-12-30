// Helpers to parse, format, compare, and navigate YYYY-MM year/month values in the browser's local timezone.

export interface YearMonth {
    year: number
    month: number // 1 to 12
}

const PARAM = /^(\d{4})-(0[1-9]|1[0-2])$/

// Reads "2026-12" from the URL. Anything invalid returns null, and the page falls back to this month.
export function parseMonthParam(value: string | null): YearMonth | null {
    if (!value) return null
    const match = PARAM.exec(value)
    if (!match) return null

    const year = Number(match[1])
    if (year < 2000 || year > 2100) return null // the API only accepts these years

    return { year, month: Number(match[2]) }
}

export const toMonthParam = ({ year, month }: YearMonth) => `${year}-${String(month).padStart(2, "0")}`

// Moves forward or back by whole months, rolling over the year correctly.
export function shiftMonth({ year, month }: YearMonth, delta: number): YearMonth {
    const index = year * 12 + (month - 1) + delta
    return { year: Math.floor(index / 12), month: (index % 12) + 1 }
}

// Negative: a is earlier. Zero: same month. Positive: a is later.
export const compareMonths = (a: YearMonth, b: YearMonth) => a.year * 12 + a.month - (b.year * 12 + b.month)

export function formatMonthLabel({ year, month }: YearMonth): string {
    return new Intl.DateTimeFormat("en-US", { month: "long", year: "numeric" }).format(new Date(year, month - 1, 1))
}