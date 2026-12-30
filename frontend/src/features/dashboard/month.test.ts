import { describe, expect, it } from "vitest"
import { compareMonths, formatMonthLabel, parseMonthParam, shiftMonth, toMonthParam } from "./month"

describe("parseMonthParam", () => {
    it("reads a valid month", () => {
        expect(parseMonthParam("2026-12")).toEqual({ year: 2026, month: 12 })
    })

    it.each(["", "abc", "2026-13", "2026-00", "2026-1", "1999-12", "2101-01", "2026-12-01"])(
        "rejects %s",
        (value) => {
            expect(parseMonthParam(value)).toBeNull()
        },
    )

    it("rejects a missing parameter", () => {
        expect(parseMonthParam(null)).toBeNull()
    })
})

describe("shiftMonth", () => {
    it("rolls forward over a year boundary", () => {
        expect(shiftMonth({ year: 2026, month: 12 }, 1)).toEqual({ year: 2027, month: 1 })
    })

    it("rolls back over a year boundary", () => {
        expect(shiftMonth({ year: 2027, month: 1 }, -1)).toEqual({ year: 2026, month: 12 })
    })

    it("handles several months at once", () => {
        expect(shiftMonth({ year: 2026, month: 11 }, 15)).toEqual({ year: 2028, month: 2 })
    })
})

describe("helpers", () => {
    it("compares months", () => {
        expect(compareMonths({ year: 2026, month: 5 }, { year: 2026, month: 5 })).toBe(0)
        expect(compareMonths({ year: 2026, month: 5 }, { year: 2026, month: 6 })).toBeLessThan(0)
        expect(compareMonths({ year: 2027, month: 1 }, { year: 2026, month: 12 })).toBeGreaterThan(0)
    })

    it("round-trips through the URL format", () => {
        expect(toMonthParam({ year: 2026, month: 3 })).toBe("2026-03")
    })

    it("formats a readable label", () => {
        expect(formatMonthLabel({ year: 2026, month: 12 })).toBe("December 2026")
    })
})