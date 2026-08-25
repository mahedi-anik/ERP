import { Component, Inject, OnInit, Input, ViewChild, Injector } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';
import { BaseModalComponent } from '@app/components/base-component/base-modal.component';
import { UserService } from '../../../services/user.service';
import { PasswordReset } from '../../../types/password-reset';
import { AlertService } from '@core/services/alert.service';

@Component({
    selector: 'app-user',
    templateUrl: './password-reset.component.html',
    styleUrls: ['./password-reset.component.sass'],
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        DynamicFormComponent
    ]
})
export class PasswordResetComponent extends BaseModalComponent {
    isActive = true;

    constructor(
        injector: Injector,
        public override activeModal: NgbActiveModal,
        public override _fb: FormBuilder,
        private service: UserService,
        public readonly alertService: AlertService,
    ) {
        super(activeModal, _fb, injector);
    }

    ngOnInit(): void {
        this.initialize();

        this.formFields = [
            { row: 1, rowSpan: 1, column: 1, colSpan: 12, label: 'Password', name: 'Password', type: 'password', placeholder: '', validations: [] },
            { row: 2, rowSpan: 1, column: 1, colSpan: 12, label: 'Confirm Password', name: 'ConfirmPassword', type: 'password', placeholder: '', validations: [] },
        ];
    }

    override loadData() { }

    onFormSubmit() {
        if (!this.form.valid) {
            this.alertService.showErrorAlert("Please fill all required fields and correct the errors.", "Form is invalid!!");
            return;
        }

        let _model = { ...this.form.value, UserId: this.id } as PasswordReset;
        this.service.resetUserPassword(_model)
            .subscribe((val: any) => {
                this.close();
            });
    }
}
