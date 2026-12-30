import { describe, expect, it } from "vitest"
import { formatDayLabel, localIsoDateOffset, parseIsoDate, toLocalIsoDate } from "./format"

describe("date helpers", () => {
    it("formats a local date without converting to UTC", () => {
        expect(toLocalIsoDate(new Date(2026, 11, 29, 23, 30))).toBe("2026-12-29")
    })

    it("parses an ISO date to the same local calendar day", () => {
        const date = parseIsoDate("2026-12-29")
        expect([date.getFullYear(), date.getMonth(), date.getDate()]).toEqual([2026, 11, 29])
    })

    it("builds a readable day label", () => {
        expect(formatDayLabel("2026-12-29")).toBe("Tue, Dec 29")
    })

    it("offsets from today", () => {
        expect(localIsoDateOffset(0)).toBe(toLocalIsoDate())
    })
})