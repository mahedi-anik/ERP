import { Component, Input, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { DatePipe, CommonModule } from '@angular/common';

@Component({
    selector: 'utc-date-picker',
    template: `
    <input
      type="date"
      class="form-control"
      [value]="dateValue"
      (input)="onDateInput($event)"
      [placeholder]="placeholder"
    />
  `,
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: forwardRef(() => UtcDatePickerComponent),
            multi: true,
        },
        DatePipe,
    ],
})
export class UtcDatePickerComponent implements ControlValueAccessor {
    @Input() showIcon = true;
    @Input() placeholder: string | undefined = '';
    @Input() dateFormat = 'yy-mm-dd';

    innerValue: Date | null = null;
    dateValue: string = '';

    constructor(private datePipe: DatePipe) { }

    private onChange: (value: string | null) => void = () => { };
    private onTouched: () => void = () => { };

    // FORM → COMPONENT
    writeValue(value: string | Date | null): void {
        if (!value) {
            this.onChange(null);
            this.innerValue = null;
            this.dateValue = '';
            return;
        }

        // ✅ If already a Date
        if (value instanceof Date) {
            this.innerValue = new Date(
                value.getFullYear(),
                value.getMonth(),
                value.getDate()
            );
            this.dateValue = this.datePipe.transform(this.innerValue, 'yyyy-MM-dd') || '';
            this.onChange(this.formatDate(this.innerValue));
            return;
        }

        // ✅ If string (yyyy-MM-dd)
        if (typeof value === 'string') {
            // handle ISO string like 2026-02-21T00:00:00Z
            if (value.includes('T')) {
                const d = new Date(value);
                this.innerValue = new Date(
                    d.getFullYear(),
                    d.getMonth(),
                    d.getDate()
                );
                this.dateValue = this.datePipe.transform(this.innerValue, 'yyyy-MM-dd') || '';
                this.onChange(this.innerValue ? this.formatDate(this.innerValue) : null);
                return;
            }

            // handle yyyy-MM-dd
            const [year, month, day] = value.split('-').map(Number);
            if (!isNaN(year) && !isNaN(month) && !isNaN(day)) {
                this.innerValue = new Date(year, month - 1, day);
                this.dateValue = value;
                this.onChange(this.innerValue ? this.formatDate(this.innerValue) : null);
                return;
            }
        }

        // fallback
        this.innerValue = null;
        this.dateValue = '';
    }

    registerOnChange(fn: any): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }

    // COMPONENT → FORM
    onDateInput(event: any): void {
        const value = event.target.value;
        this.dateValue = value;
        if (!value) {
            this.onChange(null);
            this.innerValue = null;
            return;
        }

        const [year, month, day] = value.split('-').map(Number);
        const date = new Date(year, month - 1, day);
        this.innerValue = date;
        this.onChange(this.formatDate(date));
    }

    // helper: always return YYYY-MM-DD
    private formatDate(date: Date): string {
        const y = date.getFullYear();
        const m = (date.getMonth() + 1).toString().padStart(2, '0');
        const d = date.getDate().toString().padStart(2, '0');
        return `${y}-${m}-${d}`;
    }
}
