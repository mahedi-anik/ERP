import { BehaviorSubject } from "rxjs";

export interface DynamicFormFieldConfig {
    label: string;
    name: string;
    type: 'label' | 'button' | 'text' | 'textarea' | 'number' | 'email' | 'dropdown' | 'checkbox' | 'date'
    | 'password' | 'ListBox' | 'file' | 'image-uploader' | 'passport-image-uploader' | 'multi-file-uploader'
    | 'autoComplete' | 'table';
    placeholder?: string;
    disabled?: boolean;
    readonly?: boolean;
    validations?: ValidationConfig[];
    options?: any[]; // for dropdowns or other selectable inputs ; { label: string; value: any }
    lazyOptions$?: BehaviorSubject<any[]>; // Reactive options
    loadOptions?: ($event: any) => Promise<any[]>; // Async loader function { label: string; value: any }
    dependsOnControl?: string[];
    accept?: string; // For file types (e.g., 'image/*'),
    row: number; // Row position in grid
    column: number; // Column position in grid
    rowSpan?: number; // Optional: number of rows to span
    colSpan?: number; // Optional: number of columns to span
    handleClick?: () => void;
    config?: any; //used for p-table

    value?: any; // Initial value for the field
    isPasswordVisible?: boolean; // For password fields, to toggle visibility
    // 👇 Add this
    valueChange?: (value: any, field: DynamicFormFieldConfig) => void;
}
export interface ValidationConfig {
    name: string;
    validator: any; // Validator function or pattern
    message: string;
}

export interface LazyLoadEventParam {
    id?: string;
    searchText?: string;
}
