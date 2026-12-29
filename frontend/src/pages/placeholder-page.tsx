import { Card, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"

export function PlaceholderPage({ title, text }: { title: string; text: string }) {
    return (
        <Card className="max-w-xl">
            <CardHeader>
                <CardTitle>{title}</CardTitle>
                <CardDescription>{text}</CardDescription>
            </CardHeader>
        </Card>
    )
}