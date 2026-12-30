import { describe, expect, it } from "vitest"
import { estimateCashbackCents, moneyAmountSchema, sumCents } from "./money"

describe("sumCents", () => {
    it("adds decimals without floating point drift", () => {
        expect(0.1 + 0.2).not.toBe(0.3) // the problem we are avoiding
        expect(sumCents([0.1, 0.2])).toBe(30)
        expect(sumCents([10.99, 0.01])).toBe(1100)
    })
})

describe("estimateCashbackCents", () => {
    it.each([
        [4000, 5, 200], // $40.00 at 5% is $2.00
        [1099, 3, 33], // $10.99 at 3% is 32.97 cents, rounds to 33
        [1000, 0, 0], // no cashback
        [1050, 1.5, 16], // 15.75 cents rounds to 16
        [50, 1, 1], // half a cent rounds up
    ])("%i cents at %f percent gives %i cents", (cents, rate, expected) => {
        expect(estimateCashbackCents(cents, rate)).toBe(expected)
    })
})

describe("moneyAmountSchema", () => {
    it.each(["12", "12.5", "1,500.50", "9999999.99"])("accepts %s", (value) => {
        expect(moneyAmountSchema.safeParse(value).success).toBe(true)
    })

    it.each(["", "abc", "0", "-5", "12.345", "10000000"])("rejects %s", (value) => {
        expect(moneyAmountSchema.safeParse(value).success).toBe(false)
    })
})