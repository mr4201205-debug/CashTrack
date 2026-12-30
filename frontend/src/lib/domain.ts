export const paymentMethods = ["Cash", "Credit"] as const
export type PaymentMethod = (typeof paymentMethods)[number]

export const categories = [
    "Other",
    "Gas",
    "Restaurant",
    "Groceries",
    
] as const
export type Category = (typeof categories)[number]

// The API sends the enum names. These are the labels people see.
export const categoryLabels: Record<Category, string> = {
    Other: "Other",
    Gas: "Gas",
    Restaurant: "Restaurant",
    Groceries: "Groceries",
    
}

export const paymentMethodLabels: Record<PaymentMethod, string> = {
    Cash: "Cash",
    Credit: "Credit card",
}