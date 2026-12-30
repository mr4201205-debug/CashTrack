// This feature renders a month navigation bar with previous/next buttons and 
//a "Today" shortcut, bounded between January 2000 and one month ahead.

import { ChevronLeft, ChevronRight } from "lucide-react"
import { Button } from "@/components/ui/button"
import { currentYearMonth } from "@/lib/format"
import { compareMonths, formatMonthLabel, shiftMonth, type YearMonth } from "./month"

const EARLIEST: YearMonth = { year: 2000, month: 1 } // the API's lower limit

export function MonthPicker({ value, onChange }: { value: YearMonth; onChange: (next: YearMonth) => void }) {
    const current = currentYearMonth()
    const latest = shiftMonth(current, 1) // allow planning one month ahead

    const previous = shiftMonth(value, -1)
    const next = shiftMonth(value, 1)
    const isCurrent = compareMonths(value, current) === 0

    return (
        <div className="flex items-center gap-1">
            <Button
                variant="outline"
                size="icon"
                aria-label="Previous month"
                disabled={compareMonths(previous, EARLIEST) < 0}
                onClick={() => onChange(previous)}
            >
                <ChevronLeft />
            </Button>

            {/* aria-live announces the new month to screen readers when it changes */}
            <span className="min-w-36 text-center text-sm font-medium" aria-live="polite">
                {formatMonthLabel(value)}
            </span>

            <Button
                variant="outline"
                size="icon"
                aria-label="Next month"
                disabled={compareMonths(next, latest) > 0}
                onClick={() => onChange(next)}
            >
                <ChevronRight />
            </Button>

            {!isCurrent && (
                <Button variant="ghost" size="sm" onClick={() => onChange(current)}>
                    Today
                </Button>
            )}
        </div>
    )
}