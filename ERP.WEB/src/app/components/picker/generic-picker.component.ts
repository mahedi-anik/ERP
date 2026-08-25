import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { DynamicTableColumnConfig } from '../dynamic-form/dynamic-table-column.config';
import { GenericPickerService } from './generic-picker.service';
import { DynamicFormFieldConfig } from '../dynamic-form/dynamic-form-field.config';

// interface FieldConfig {
//     key: string;
//     label: string;
//     type: 'text' | 'number' | 'select';
//     options?: { label: string; value: any }[];
// }

@Component({
    selector: 'app-generic-picker',
    templateUrl: './generic-picker.component.html',
    styleUrls: ['./generic-picker.component.scss'],
})
export class GenericPickerComponent {
    @Input() entityType: string = '';
    @Input() apiEndpoint: string = '';
    @Input() fieldConfig: DynamicFormFieldConfig[] = [];
    @Input() tableConfig: DynamicTableColumnConfig[] = [];
    @Input() multiSelect: boolean = false;
    @Output() selectionChange = new EventEmitter<any>();

    form: FormGroup;
    data: any[] = [];
    selectedItems: any[] = [];

    constructor(
        public _dialogRef: DynamicDialogRef,
        public config: DynamicDialogConfig,
        private fb: FormBuilder,
        private pickerService: GenericPickerService
    ) {
        this.form = this.fb.group({});

        // If opened from a modal, set properties dynamically
        if (this.config.data) {
            this.entityType = this.config.data.entityType || this.entityType;
            this.apiEndpoint = this.config.data.apiEndpoint || this.apiEndpoint;
            this.fieldConfig = this.config.data.fieldConfig || this.fieldConfig;
            this.tableConfig = this.config.data.tableConfig || this.tableConfig;
            this.multiSelect = this.config.data.multiSelect || this.multiSelect;
        }
    }

    ngOnInit(): void {
        this.initializeForm();
    }

    initializeForm() {
        // this.fieldConfig.forEach(field => {
        //   this.form.addControl(field.key, this.fb.control(''));
        // });
    }

    fetchData() {
        const searchParams = { ...this.form.value, pageSize: 1000 };
        this.pickerService
            .getList(searchParams, this.apiEndpoint)
            .subscribe((response) => {
                this.data = response.Records;
            });
    }

    selectItems() {
        this.selectionChange.emit(this.selectedItems);

        this.close();
    }

    close() {
        this._dialogRef?.close(this.selectedItems);
    }
}
