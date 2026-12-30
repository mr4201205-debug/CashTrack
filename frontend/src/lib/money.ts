import * as z from "zod"

export const stripCommas = (value: string) => value.replace(/,/g, "")

// The same limits as the API: up to 7 whole digits and 2 decimals, above zero.
export const moneyAmountSchema = z
    .string()
    .trim()
    .min(1, "Enter an amount.")
    .refine((value) => /^\d{1,7}(\.\d{1,2})?$/.test(stripCommas(value)), "Use a number like 12 or 12.50.")
    .refine((value) => Number(stripCommas(value)) > 0, "The amount must be greater than zero.")

export const parseMoney = (value: string) => Number(stripCommas(value))

// Money math in whole cents avoids floating point drift (0.1 + 0.2 is not 0.3).
export const toCents = (amount: number) => Math.round(amount * 100)
export const fromCents = (cents: number) => cents / 100
export const sumCents = (amounts: number[]) => amounts.reduce((total, amount) => total + toCents(amount), 0)

// An ESTIMATE of cashback in cents, for the form preview only. The server calculates the real
// amount. It uses integer math and rounds halves up, like the server's "away from zero" rounding.
export function estimateCashbackCents(amountCents: number, ratePercent: number): number {
    const hundredthsOfPercent = Math.round(ratePercent * 100)
    return Math.floor((amountCents * hundredthsOfPercent + 5000) / 10000)
}