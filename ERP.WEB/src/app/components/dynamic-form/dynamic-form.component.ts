import {
    AfterViewInit,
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
    DynamicFormFieldConfig,
    LazyLoadEventParam,
    ValidationConfig,
} from './dynamic-form-field.config';
import { debounceTime, distinctUntilChanged, filter, takeUntil } from 'rxjs';
import { UtcDatePickerComponent } from '../utc-date-picker/utc-date-picker';
import { AppAutoCompleteComponent } from '../auto-complete/app-auto-complete.component';
import { ImageUploaderComponent } from '../image-uploader/image-uploader.component';
import { MultiFileUploaderComponent } from '../multi-file-uploader/multi-file-uploader.component';
import { ImageConverter } from '../image-uploader/image-converter';

@Component({
    selector: 'app-dynamic-form',
    styleUrls: ['./dynamic-form.component.scss'],
    templateUrl: './dynamic-form.component.html',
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
export class DynamicFormComponent implements OnInit, OnChanges, AfterViewInit {
    @Input() form!: FormGroup; // Receive FormGroup from the parent
    @Input() fields: DynamicFormFieldConfig[] = [];
    @Input() updatedValues: { [key: string]: any } = {}; // New input for updated values
    selectedUser: any;

    isLoading: boolean = true;
    ProfileImageUrl?: string;

    constructor(
        private fb: FormBuilder,
        private readonly cd: ChangeDetectorRef
    ) { }

    async ngOnInit(): Promise<void> {
        this.fields
            .filter((f) => f.name)
            .forEach((field) => {
                var controlValue = field.value ? field.value : (field.type == 'text' ? '' : null);

                const control = this.fb.control(
                    { value: controlValue, disabled: field.disabled }, // default value
                    this.bindValidations(field.validations || []) // custom validations
                );
                this.form?.addControl(field.name, control);
            });

        this.loadDynamicOptions();
        this.isLoading = false; // Allow rendering after data is loaded
    }

    ngAfterViewInit() {
        this.subscribeToValueChange();
    }

    ngOnChanges(changes: SimpleChanges) {
        if (changes['updatedValues'] && !changes['updatedValues'].firstChange) {
            this.updateFormValues(changes['updatedValues'].currentValue);
        }
    }

    loadDynamicOptions() {
        this.fields.forEach(async (field) => {
            //load dynamic options, only if loadOptions are provided and not dependent on other control.
            if (field.loadOptions) {
                //&& (!field.dependsOnControl || field.dependsOnControl.length == 0)) {
                this.form!.get(field.name)!
                    .valueChanges
                    .subscribe(async (controlValue) => {
                        const options = await field.loadOptions!({
                            id: controlValue,
                            searchText: '',
                        } as LazyLoadEventParam); // Fetch options asynchronously

                        field.options = options;
                        field.lazyOptions$?.next(options);
                    });
            }
        });
    }

    subscribeToValueChange() {
        this.fields.forEach((field) => {
            if (field.valueChange && typeof field.valueChange === 'function') {
                const control = this.form!.get(field.name);
                if (control) {
                    // control.valueChanges.subscribe((value) => {
                    //     field.valueChange!(value, field);
                    // });
                    control.valueChanges
                        .pipe(
                            debounceTime(400),                         // prevent too frequent triggers
                            distinctUntilChanged(),                    // only emit if value actually changes
                            filter(value => value !== undefined),      // optionally ignore undefined
                            //takeUntil(this.destroy$)                   // unsubscribe when component is destroyed
                        )
                        .subscribe((value) => {
                            field.valueChange!(value, field);
                        });
                }
            }
        });

        this.fields.forEach(async (field) => {
            if (field.dependsOnControl && field.dependsOnControl.length > 0) {
                // Check if dependent controls are present.

                field.dependsOnControl.forEach((controlName) => {
                    // Subscribe to OrganizationId value changes
                    this.form!.get(controlName)!
                        .valueChanges.subscribe(async (controlValue) => {
                            const searchParams: LazyLoadEventParam = {
                                id: '',
                                searchText: '',
                                [controlName]: controlValue
                            };

                            const options = await field?.loadOptions?.(searchParams); // Fetch options asynchronously

                            field.lazyOptions$?.next(options || []);
                        });
                });
            }
        });
    }

    onFileChange(event: any, controlName: string) {
        const file = event.target.files[0];
        if (file) {
            this.form!.get(controlName)?.setValue(file);
        }
    }

    togglePasswordVisibility(field: any): void {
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

                this.form!.get(controlName)?.setValue(imageInfo);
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
            if (this.form!.controls[field]) {
                this.form!.get(field)?.setValue(updatedValues[field]);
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
