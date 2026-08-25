import { LucideIconData } from 'lucide-angular';

export type LayoutSkinType = 'default' | 'material' | 'modern' | 'saas' | 'flat' | 'minimal' | 'galaxy';

export type LayoutThemeType = 'light' | 'dark' | 'system';

export type LayoutOrientationType = 'vertical' | 'horizontal'

export type LayoutWidthType = 'fluid' | 'boxed';

export type TopBarType = {
    color: 'light' | 'dark' | 'gray' | 'gradient';
};

export type SideNavType = {
    size: 'default' | 'compact' | 'condensed' | 'on-hover' | 'on-hover-active' | 'offcanvas';
    color: 'light' | 'dark' | 'gray' | 'gradient' | 'image';
    user: boolean;
};

export type LayoutPositionType = 'fixed' | 'scrollable'

export interface LayoutState {
    skin: LayoutSkinType;
    theme: LayoutThemeType;
    orientation: LayoutOrientationType;
    position: LayoutPositionType;
    width: LayoutWidthType;
    topbar: TopBarType;
    sidenav: SideNavType;
    isLoading: boolean
    monochrome: boolean
}

export type LanguageOptionType = {
    code: string;
    name: string;
    nativeName: string;
    flag: string;
}
