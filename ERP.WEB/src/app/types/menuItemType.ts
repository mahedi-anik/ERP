import { LucideIconData } from "lucide-angular"

export type MenuItemType = {
    label: string
    isTitle?: boolean
    icon?: LucideIconData
    url?: string
    badge?: {
        variant: string
        text: string
    }
    target?: string
    isDisabled?: boolean
    isSpecial?: boolean
    children?: MenuItemType[]
    isCollapsed?: boolean
}