import { ChangeDetectionStrategy, Component, ElementRef, Injector, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from 'src/app/core/services/auth.service';
import { AlertService } from 'src/app/core/services/alert.service';
import { CommonModule, Location } from '@angular/common';
import { BasePageComponent } from '@app/components/base-component/base-page.component';
import { CurrentUser } from '@core/models/currentUser';
import { UserService } from '../../../services/user.service';
import { DynamicFormFieldConfig } from '@app/components/dynamic-form/dynamic-form-field.config';
import { ChangePassword } from '../../../types/change-password';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';

@Component({
    selector: 'app-user-profile-page',
    templateUrl: './user-profile.component.html',
    styleUrls: ['./user-profile.component.scss'],
    changeDetection: ChangeDetectionStrategy.Default,
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        DynamicFormComponent
    ],
})
export class UserProfilePageComponent extends BasePageComponent implements OnInit {
    profileForm: FormGroup;
    profileImage: string = ''; // Default image path
    profileFormFields: DynamicFormFieldConfig[] = [];
    profileUpdatedValues = {};

    user: CurrentUser;
    @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;

    resetPasswordForm: FormGroup;
    resetPasswordFormFields: DynamicFormFieldConfig[] = [];
    resetPasswordUpdatedValues = {};

    constructor(
        injector: Injector,
        public authService: AuthService,
        private service: UserService,
        private notificationService: AlertService
    ) {
        super(injector);

        this.profileForm = this.fb.group({
        });

        this.profileFormFields = [
            { row: 1, rowSpan: 1, column: 1, colSpan: 12, label: 'Profile Information', name: '', type: 'label', placeholder: '', validations: [] },
            { row: 2, rowSpan: 1, column: 1, colSpan: 6, label: 'First Name', name: 'FirstName', type: 'text', placeholder: 'Enter your first name', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
            { row: 2, rowSpan: 1, column: 7, colSpan: 6, label: 'Last Name', name: 'LastName', type: 'text', placeholder: 'Enter your last name' },
            { row: 3, rowSpan: 1, column: 1, colSpan: 6, label: 'User name', name: 'UserName', type: 'text', disabled: true, placeholder: 'Enter your user name' },
            { row: 3, rowSpan: 1, column: 7, colSpan: 6, label: 'Email', name: 'Email', type: 'email', disabled: true, placeholder: 'Enter your email' },
            { row: 4, rowSpan: 1, column: 1, colSpan: 6, label: 'Phone Number', name: 'PhoneNumber', type: 'text', placeholder: 'Enter your phone number' },
        ] as DynamicFormFieldConfig[];

        this.resetPasswordFormFields = [
            { row: 1, rowSpan: 1, column: 1, colSpan: 12, label: 'Old Password', name: 'OldPassword', type: 'password', placeholder: '********', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
            { row: 2, rowSpan: 1, column: 1, colSpan: 12, label: 'Password', name: 'NewPassword', type: 'password', placeholder: '********', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
            { row: 3, rowSpan: 1, column: 1, colSpan: 12, label: 'Confirm Password', name: 'ConfirmPassword', type: 'password', placeholder: '********', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
        ] as DynamicFormFieldConfig[];

        this.resetPasswordForm = this.fb.group({
        });

        this.user = new CurrentUser();
        this.profileUpdatedValues = this.user;
    }

    ngOnInit(): void {
        this.initialize();
    }

    override loadData() {
        setTimeout(() => {
            this.authService.currentUser$
                .subscribe(cuser => {
                    if (cuser) {
                        this.user = cuser;
                        this.profileUpdatedValues = Object.assign({}, this.user);
                        this.profileImage = this.user.Avatar;
                    }
                });
        }, 100);
    }

    // Triggers the hidden file input
    triggerFileInput(): void {
        if (this.fileInput) {
            this.fileInput.nativeElement.click();
        }
    }

    onFileSelected(event: any) {
        const file = event.target.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = (e: any) => (this.profileImage = e.target.result);
            reader.readAsDataURL(file);
        }
    }

    uploadPhoto(event: any): void {
        const file = event.target.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = (e: any) => {
                this.profileImage = e.target.result; // Update profile image preview
            };
            reader.readAsDataURL(file);
        }
    }

    // Removes the uploaded photo (resets to default)
    removePhoto(): void {
        this.profileImage = '';
    }

    changePassword() {
        if (!this.resetPasswordForm.valid) {
            this.notificationService.showErrorAlert('Error', 'Invalid input.');
            return;
        }

        let _model = { ...this.resetPasswordForm.value } as ChangePassword;
        this.service.changeLoggedInUserPassword(_model)
            .subscribe((val: any) => {
                if (val) {
                    this.notificationService.showSuccessAlert('Success', 'Password changed successfully.');
                    this.resetPasswordUpdatedValues = new ChangePassword();
                    this.resetPasswordForm.reset(this.resetPasswordUpdatedValues);
                }
            });
    }

    onFormSubmit() {
        if (!this.profileForm.valid) {
            this.notificationService.showErrorAlert('Error', 'Invalid input.');
            return;
        }

        let _model = { ...this.profileForm.value } as CurrentUser;
        this.service.updateCurrentUser(_model)
            .subscribe((val: any) => {
                if (val) {
                    this.notificationService.showSuccessAlert('Success', 'Profile updated successfully.');
                }
            });
    }
}
