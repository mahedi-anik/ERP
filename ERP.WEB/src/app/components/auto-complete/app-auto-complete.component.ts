import { Component, Input, OnInit, forwardRef } from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { LazyLoadEventParam } from '../dynamic-form/dynamic-form-field.config';
import { BehaviorSubject, Observable } from 'rxjs';
import { DropDownItem } from '@core/models/dropdownItem';

interface AutoCompleteCompleteEvent {
    originalEvent: Event;
    query: string;
}

@Component({
    selector: 'app-auto-complete',
    template: `
    <div class="position-relative">
        <input
            type="text"
            class="form-control"
            [(ngModel)]="searchText"
            (input)="onInput($event)"
            (blur)="onTouched()"
            [attr.placeholder]="placeholder"
        />

        <ul
            *ngIf="showSuggestions && suggestionsList.length > 0"
            class="list-group position-absolute w-100 shadow"
            style="z-index: 1000; max-height: 220px; overflow-y: auto;"
        >
            <li
                class="list-group-item list-group-item-action"
                *ngFor="let option of suggestionsList"
                (mousedown)="selectItem(option)"
            >
                {{ option.name }}
            </li>
        </ul>
    </div>
    `,
    standalone: true,
    imports: [CommonModule, FormsModule],
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: forwardRef(() => AppAutoCompleteComponent),
            multi: true,
        },
    ],
})
export class AppAutoCompleteComponent implements OnInit, ControlValueAccessor {
    @Input() optionsMethod?: ($event: LazyLoadEventParam) => Promise<any[]>; // Function to fetch filtered options
    @Input() suggestions$: BehaviorSubject<any[]> | undefined; // Reactive options
    @Input() placeholder: string = '';

    value: any;
    searchText: string = '';
    showSuggestions = false;
    suggestionsList: DropDownItem[] = [];

    onChange: (value: any) => void = () => { };
    onTouched: () => void = () => { };

    ngOnInit() {
        this.suggestions$?.subscribe((response: DropDownItem[]) => {
            this.suggestionsList = response || [];

            if (this.value !== undefined && this.value !== null) {
                const selectedItem = this.suggestionsList.find(
                    (option) => option.value === this.value
                );
                if (selectedItem) {
                    this.searchText = selectedItem.name;
                }
            }
        });
    }

    onInput(event: Event) {
        const target = event.target as HTMLInputElement;
        this.searchText = target.value;
        this.showSuggestions = true;
        this.filterItems({ originalEvent: event, query: this.searchText });
    }

    selectItem(option: DropDownItem) {
        this.value = option.value;
        this.searchText = option.name;
        this.showSuggestions = false;
        this.onChange(this.value);
    }

    writeValue(value: any): void {
        this.value = value;
    }

    registerOnChange(fn: any): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: any): void {
        this.onTouched = fn;
    }

    async filterItems(event: AutoCompleteCompleteEvent): Promise<void> {
        const searchOption = { id: '', searchText: event.query };
        const filteredSuggestions = await this.optionsMethod?.(searchOption);

        this.suggestions$?.next(filteredSuggestions || []);
    }
}

