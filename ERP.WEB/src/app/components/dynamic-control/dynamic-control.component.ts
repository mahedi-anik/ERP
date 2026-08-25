import {
    ChangeDetectionStrategy,
    ChangeDetectorRef,
    Component,
    Input,
    OnChanges,
    OnInit,
    SimpleChanges,
} from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import {
    LazyLoadEventParam,
    ValidationConfig,
} from './dynamic-form-field.config';
import { ImageConverter } from '../image-uploader/image-converter';
import { UtcDatePickerComponent } from '../utc-date-picker/utc-date-picker';
import { AppAutoCompleteComponent } from '../auto-complete/app-auto-complete.component';
import { ImageUploaderComponent } from '../image-uploader/image-uploader.component';
import { MultiFileUploaderComponent } from '../multi-file-uploader/multi-file-uploader.component';
import { DynamicFormFieldConfig } from '../dynamic-form/dynamic-form-field.config';

@Component({
    selector: 'app-dynamic-control',
    styleUrls: ['./dynamic-control.component.scss'],
    templateUrl: './dynamic-control.component.html',
    changeDetection: ChangeDetectionStrategy.Default,
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        UtcDatePickerComponent,
        AppAutoCompleteComponent,
        ImageUploaderComponent,
        MultiFileUploaderComponent,
    ],
})
export class DynamicControlComponent implements OnInit, OnChanges {
    @Input() form!: FormGroup; // Receive FormGroup from the parent
    @Input() field!: DynamicFormFieldConfig;
    @Input() updatedValues: { [key: string]: any } = {}; // New input for updated values

    isLoading: boolean = true;
    ProfileImageUrl?: string;

    constructor(
        private fb: FormBuilder,
        private readonly cd: ChangeDetectorRef
    ) { }

    async ngOnInit(): Promise<void> {
        if (this.field && this.field.name) {
            const control = this.fb.control(
                { value: this.field.value || null, disabled: this.field.disabled }, // default value
                this.bindValidations(this.field.validations || []) // custom validations
            );
            this.form.addControl(this.field.name, control);
        }

        this.loadDynamicOptions();
        this.subscribeToValueChange();
        this.isLoading = false; // Allow rendering after data is loaded
    }

    ngOnChanges(changes: SimpleChanges) {
        if (changes['updatedValues'] && !changes['updatedValues'].firstChange) {
            this.updateFormValues(changes['updatedValues'].currentValue);
        }
    }

    loadDynamicOptions() {
        if (this.field && this.field.loadOptions) {
            // Check if async options loader is provided

            //If there are dynamic load options then that control has dependency on his own value or other controls value.
            let dependentControlNames =
                this.field.dependsOnControl && this.field.dependsOnControl.length > 0
                    ? this.field.dependsOnControl
                    : [this.field.name];

            dependentControlNames.forEach((control) => {
                // Subscribe to OrganizationId value changes
                this.form.get(control)!
                    .valueChanges.subscribe(async (controlValue) => {
                        const options = await this.field.loadOptions!({
                            id: controlValue,
                            searchText: '',
                        } as LazyLoadEventParam); // Fetch options asynchronously

                        this.field.lazyOptions$!.next(options);
                    });
            });

            //this.form.get(field.name).setValue(this.form.get(field.name).value);
        }
    }

    subscribeToValueChange() {
        if (this.field && this.field.dependsOnControl && this.field.dependsOnControl.length > 0) {
            // Check if dependent controls are present.

            this.field.dependsOnControl.forEach((control) => {
                // Subscribe to OrganizationId value changes
                this.form.get(control)!
                    .valueChanges.subscribe(async (controlValue) => {
                        const options = await this.field.loadOptions!({
                            id: controlValue,
                            searchText: '',
                        } as LazyLoadEventParam); // Fetch options asynchronously

                        this.field.lazyOptions$!.next(options);
                    });
            });
        }
    }

    onFileChange(event: any, controlName: string) {
        const file = event.target.files[0];
        if (file) {
            this.form.get(controlName)?.setValue(file);
        }
    }

    togglePasswordVisibility(field: DynamicFormFieldConfig): void {
        field.isPasswordVisible = !field.isPasswordVisible;
    }

    handleFileInput(event: any, controlName: string) {
        const file = event.target.files[0] as File; // file.item(0);
        // Upload image size check
        if (file) {
            if (file.size > 15000 * 1024) {
                // 1500KB in bytes
                alert(
                    'File size exceeds the limit (1500KB). Please select a smaller file.'
                );
                return;
            }
            //this.form.get(controlName)?.setValue(image);

            //Preview upload image
            var reader = new FileReader();
            // reader.onload = (event: any) => {
            //   this.ProfileImageUrl = event.target.result;
            // }
            reader.onloadend = (e) => {
                const data = reader.result as string; // reader.result.toString();
                //this.ProfileImageUrl = data; //.substring(data.indexOf(',') + 1);

                let imageInfo = ImageConverter.dataURLToBase64(data, file.name);

                this.form.get(controlName)?.setValue(imageInfo);
                this.cd.detectChanges();
            };
            reader.readAsDataURL(file);
        }
    }

    //fileToBase64String(file: File) {
    //    const reader = new FileReader();
    //    reader.readAsDataURL(file);
    //    reader.onload = () => {
    //        // The result will be a base64 string
    //        const base64String = reader.result as string;
    //        var Converter.dataURLToBase64(base64String, fileName)
    //        this.addFilestreamToList(file.name, base64String);
    //    };
    //}

    updateFormValues(updatedValues: { [key: string]: any }) {
        Object.keys(updatedValues).forEach((field) => {
            if (this.form.controls[field]) {
                this.form.get(field)?.setValue(updatedValues[field]);
            }
        });

        //this.loadDynamicOptions();
    }

    bindValidations(validations: ValidationConfig[]) {
        if (validations.length > 0) {
            const validList: any[] = [];
            validations.forEach((valid) => {
                if (valid.name === 'required') {
                    validList.push(Validators.required);
                } else if (valid.name === 'minlength') {
                    validList.push(Validators.minLength(valid.validator));
                } else if (valid.name === 'maxlength') {
                    validList.push(Validators.maxLength(valid.validator));
                } else if (valid.name === 'pattern') {
                    validList.push(Validators.pattern(valid.validator));
                }
            });
            return Validators.compose(validList);
        }
        return null;
    }

    //onSubmit() {
    //    if (this.form.valid) {
    //        console.log('Form Data:', this.form.value);
    //    }
    //}
}
