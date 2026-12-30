import { useQuery } from "@tanstack/react-query"
import { api } from "@/lib/api"
import type { CardResponse } from "@/lib/types"

export const cardsKey = ["cards"] as const

// Includes archived cards, so old expenses can still show their card's name.
export function useCards() {
    return useQuery({
        queryKey: cardsKey,
        queryFn: () => api.get<CardResponse[]>("/api/cards?includeArchived=true"),
        staleTime: 60_000,
    })
}