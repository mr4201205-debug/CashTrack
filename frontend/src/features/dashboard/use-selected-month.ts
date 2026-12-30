import { useSearchParams } from "react-router"
import { currentYearMonth } from "@/lib/format"
import { compareMonths, parseMonthParam, toMonthParam, type YearMonth } from "./month"

// The month on screen lives in the URL (?month=2026-12). With none, we use the user's own clock.
export function useSelectedMonth() {
    const [params, setParams] = useSearchParams()
    const current = currentYearMonth()
    const selected = parseMonthParam(params.get("month")) ?? current

    function select(next: YearMonth) {
        // The current month needs no parameter, which keeps the default URL clean.
        setParams(compareMonths(next, current) === 0 ? {} : { month: toMonthParam(next) }, { replace: true })
    }

    return { selected, select }
}