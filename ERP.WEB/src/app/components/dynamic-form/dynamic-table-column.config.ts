import { BehaviorSubject } from "rxjs";

export class DynamicTableColumnConfig {
    header: string = '';
    field: string = '';
    sortField?: string = '';
    type?: 'text' | 'date' | 'number' | 'action' | 'menu' = 'text';
    format?: string;
    valuePipe?: (item: any) => string;
    sortable?: boolean;
    width?: string;
    actions?: DynamicTableActionColumnConfig[];
    class?: (item: any) => string;
    getMenuItems?: (item: any) => DynamicTableActionColumnConfig[];
    showFooter?: boolean;
    footerLabel?: string;
    footerLabelLoad?: (data: any[], col: DynamicTableColumnConfig) => string;
    footerLabelLazy?: BehaviorSubject<string>;
    footerLabelLazyLoad?: (event: any, col: DynamicTableColumnConfig) => void;
}

export interface DynamicTableActionColumnConfig {
    label?: string;
    tooltip?: string;
    icon: string;
    class?: string;
    style?: any;
    click: (item: any) => void;
    visible?: boolean;
}