
// This component renders a credit cards overview section displaying per-card monthly spending, 
//cashback totals, and category - level breakdown tables, or an empty prompt to add a card.
import { Link } from "react-router"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { categoryLabels } from "@/lib/domain"
import { formatMoney } from "@/lib/format"
import type { CardSummary } from "@/lib/types"

export function CreditCardsSection({ cards }: { cards: CardSummary[] }) {
    if (cards.length === 0) {
        return (
            <Card>
                <CardHeader>
                    <CardTitle>Credit cards</CardTitle>
                    <CardDescription>Add a card to track your cashback by category.</CardDescription>
                </CardHeader>
                <CardContent>
                    <Button asChild variant="outline" size="sm">
                        <Link to="/cards">Add a card</Link>
                    </Button>
                </CardContent>
            </Card>
        )
    }

    return (
        <section className="space-y-3" aria-labelledby="credit-cards-heading">
            <h3 id="credit-cards-heading" className="text-lg font-semibold tracking-tight">
                Credit cards
            </h3>

            <div className="grid gap-4 lg:grid-cols-2">
                {cards.map((card) => (
                    <Card key={card.cardId}>
                        <CardHeader>
                            <div className="flex items-center justify-between gap-2">
                                <CardTitle className="truncate">{card.nickname}</CardTitle>
                                {card.isArchived && <Badge variant="secondary">Archived</Badge>}
                            </div>
                            <CardDescription>
                                {card.count} {card.count === 1 ? "purchase" : "purchases"} this month
                            </CardDescription>
                        </CardHeader>

                        <CardContent className="space-y-4">
                            <div className="grid grid-cols-2 gap-4">
                                <div>
                                    <p className="text-xs text-muted-foreground">Spent</p>
                                    <p className="text-lg font-semibold tabular-nums">{formatMoney(card.spent)}</p>
                                </div>
                                <div>
                                    <p className="text-xs text-muted-foreground">Cashback</p>
                                    <p className="text-lg font-semibold tabular-nums text-emerald-600 dark:text-emerald-400">
                                        {formatMoney(card.cashback)}
                                    </p>
                                </div>
                            </div>

                            {card.categories.length > 0 ? (
                                <Table>
                                    <TableHeader>
                                        <TableRow>
                                            <TableHead>Category</TableHead>
                                            <TableHead className="text-right">Spent</TableHead>
                                            <TableHead className="text-right">Cashback</TableHead>
                                        </TableRow>
                                    </TableHeader>
                                    <TableBody>
                                        {card.categories.map((row) => (
                                            <TableRow key={row.category}>
                                                <TableCell>{categoryLabels[row.category]}</TableCell>
                                                <TableCell className="text-right tabular-nums">{formatMoney(row.spent)}</TableCell>
                                                <TableCell className="text-right tabular-nums">{formatMoney(row.cashback)}</TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>
                            ) : (
                                <p className="text-sm text-muted-foreground">No purchases on this card this month.</p>
                            )}
                        </CardContent>
                    </Card>
                ))}
            </div>
        </section>
    )
}