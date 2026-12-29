import { useState, type ComponentProps } from "react"
import { Eye, EyeOff } from "lucide-react"
import { InputGroup, InputGroupAddon, InputGroupButton, InputGroupInput } from "@/components/ui/input-group"

// A password box with a show/hide button. Letting people see what they typed
// replaces the old "type it twice" confirmation field.
export function PasswordInput(props: Omit<ComponentProps<typeof InputGroupInput>, "type">) {
    const [visible, setVisible] = useState(false)

    return (
        <InputGroup>
            <InputGroupInput {...props} type={visible ? "text" : "password"} />
            <InputGroupAddon align="inline-end">
                <InputGroupButton
                    type="button"
                    variant="ghost"
                    size="icon-xs"
                    aria-label={visible ? "Hide password" : "Show password"}
                    aria-pressed={visible}
                    onClick={() => setVisible((value) => !value)}
                >
                    {visible ? <EyeOff /> : <Eye />}
                </InputGroupButton>
            </InputGroupAddon>
        </InputGroup>
    )
}