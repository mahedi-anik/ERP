import { Component, ChangeDetectorRef, ChangeDetectionStrategy, OnDestroy, AfterViewInit, Injector } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { BehaviorSubject, filter, switchMap } from 'rxjs';
import { FeatureSubscriptionService } from 'src/app/core/services/feature-subscription.service';
import { AuthService } from 'src/app/core/services/auth.service';
import { CommonModule } from '@angular/common';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';
import { BaseModalComponent } from '@app/components/base-component/base-modal.component';
import { UserService } from '../../../services/user.service';
import { RoleService } from '../../../services/role.service';
import { UserTypeEnum } from '@core/models/enums';
import { enumToNameValueCollection } from '@/app/utils/enum-NameValueCollection-helper';
import { LazyLoadEventParam } from '@app/components/dynamic-form/dynamic-form-field.config';
import { User } from '@core/models/user';
import { RoleSearchOption } from '../../../types/role';
import { AlertService } from '@core/services/alert.service';

@Component({
    selector: 'app-user-edit',
    templateUrl: './user-edit.component.html',
    styleUrls: ['./user-edit.component.scss'],
    changeDetection: ChangeDetectionStrategy.Default,
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        DynamicFormComponent
    ]
})
export class UserEditComponent extends BaseModalComponent implements OnDestroy, AfterViewInit {
    selectedOrganization = '';
    userTypes: any[] = [];

    constructor(
        injector: Injector,
        public override activeModal: NgbActiveModal,
        public override _fb: FormBuilder,
        public override featureSubscriptionService: FeatureSubscriptionService,
        private readonly service: UserService,
        private readonly roleService: RoleService,
        public readonly authService: AuthService,
        public readonly alertService: AlertService,
        private cd: ChangeDetectorRef
    ) {
        super(activeModal, _fb, injector);

        this.moduleId = 'UserManagement.User';

        authService.currentUser$
            .subscribe(user => {
                if (user) {
                    if (user.UserType == UserTypeEnum.User) {
                        this.userTypes = [
                            ({ name: UserTypeEnum[UserTypeEnum.User], value: UserTypeEnum.User })
                        ];
                    }
                    else if (user.UserType == UserTypeEnum.Admin) {
                        this.userTypes = [
                            { name: UserTypeEnum[UserTypeEnum.Admin], value: UserTypeEnum.Admin },
                            { name: UserTypeEnum[UserTypeEnum.User], value: UserTypeEnum.User }
                        ];
                    }
                    else {
                        this.userTypes = enumToNameValueCollection(UserTypeEnum); //.map(item => ({ name: item.name, value: item.value }));
                    }
                }
            });

        this.formFields = [
            // {
            //     row: 1, column: 1, colSpan: 12, label: 'Organization', name: 'OrganizationId', type: 'autoComplete',
            //     loadOptions: this.getAllOrganizations.bind(this),
            //     lazyOptions$: new BehaviorSubject<any[]>([]), // Reactive options
            // },
            // {
            //     row: 2, rowSpan: 1, column: 1, colSpan: 12, label: 'Member Name/Code', name: 'MemberId', type: 'autoComplete',
            //     loadOptions: this.getAllMembers.bind(this),
            //     lazyOptions$: new BehaviorSubject<any[]>([]),
            //     dependsOnControl: ['OrganizationId'],
            //     //valueChange: this.onMemberValueChange.bind(this)
            // },
            { row: 3, rowSpan: 1, column: 1, colSpan: 6, label: 'First Name', name: 'FirstName', type: 'text', placeholder: 'Enter your first name', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
            { row: 3, rowSpan: 1, column: 7, colSpan: 6, label: 'Last Name', name: 'LastName', type: 'text', placeholder: 'Enter your last name' },
            { row: 4, rowSpan: 1, column: 1, colSpan: 6, label: 'User name', name: 'UserName', type: 'text', placeholder: 'Enter user name' },
            { row: 4, rowSpan: 1, column: 7, colSpan: 6, label: 'Email', name: 'Email', type: 'email', placeholder: 'Enter your email' },
            { row: 5, rowSpan: 1, column: 1, colSpan: 6, label: 'Phone Number', name: 'PhoneNumber', type: 'text', placeholder: 'Enter your phone number' },
            {
                row: 5, rowSpan: 1, column: 7, colSpan: 6, label: 'User Type', name: 'UserType', type: 'dropdown', placeholder: '',
                options: this.userTypes
                // loadOptions: this.getAllUserTypes.bind(this),
                // lazyOptions$: new BehaviorSubject<any[]>([])
            },
            {
                row: 6, rowSpan: 4, column: 1, colSpan: 12, label: 'Roles', name: 'Roles', type: 'ListBox',
                loadOptions: this.getAllRoles.bind(this),
                lazyOptions$: new BehaviorSubject<any[]>([]),
                dependsOnControl: ['OrganizationId']
            },
        ];
    }

    getAllUserTypes($event: LazyLoadEventParam): Promise<any[]> {
        // return this.authService.currentUser
        //     .subscribe(cuser => {
        //         if (cuser)
        //             this.user = cuser;
        //     });

        return this.authService.currentUser$
            .toPromise()
            .then((data: any) => {
                if (data.UserType == UserTypeEnum.User) {
                    return [(UserTypeEnum.User).toString(), (UserTypeEnum.User)];
                }
                else if (data.UserType == UserTypeEnum.Admin) {
                    return [
                        (UserTypeEnum.Admin).toString(), (UserTypeEnum.Admin),
                        (UserTypeEnum.User).toString(), (UserTypeEnum.User)
                    ];
                }
                else {
                    return enumToNameValueCollection(UserTypeEnum); // data.Records.map(deposit => ({ label: deposit.Name, value: deposit.Name }));
                }
            });
    }

    ngOnInit(): void {
        this.initialize();
    }

    override loadData() {
        if (this.id && this.id.length > 0) {
            this.service.getUserByID(this.id)
                .subscribe((response) => {
                    this.loadDataSuccess(response.Result);
                });
        }
        else
            this.loadDataSuccess(new User());
    }

    ngAfterViewInit(): void {
        setTimeout(() => {
            this.subscribeToValueChange();
        }, 1000);
    }

    subscribeToValueChange() {
        // this.form.get('MemberId').valueChanges.pipe(
        //     filter(value => !!value), // ignore null or empty values
        //     switchMap(value => this.memberService.getMemberByID(value))
        // ).subscribe(memberResponse => {
        //     const member = memberResponse.Result;

        //     this.form.patchValue({
        //         FirstName: member.Name,
        //         LastName: '',
        //         Email: member.Email,
        //         UserName: member.Code,
        //         PhoneNumber: member.PhoneNumber
        //     });
        // });
    }

    loadDataSuccess(response: User) {
        //this.form.patchValue(response);
        this.updatedValues = response;

        // this.form.get('MemberId').valueChanges
        //     .subscribe(value => {
        //         this.memberService.getMemberByID(value)
        //             .subscribe(memberResponse => {
        //                 let member = memberResponse.Result;

        //                 this.form.patchValue({
        //                     FirstName: member.Name,
        //                     LastName: '',
        //                     Email: member.Email,
        //                     UserName: member.Code,
        //                     PhoneNumber: member.PhoneNumber
        //                 });
        //             });
        //     });

    }

    getAllRoles($event: LazyLoadEventParam): Promise<string[]> {
        let rolesSearchOption = new RoleSearchOption('Name', 'asc');
        // rolesSearchOption.OrganizationId = this.form.get('OrganizationId').value;
        return this.roleService.getRoles(rolesSearchOption)
            .toPromise()
            .then(data => {
                return data?.Records.map((o: any) => o.Name) ?? [];
            });
    }

    onFormSubmit() {
        if (!this.form.valid) {
            //Swal.fire('Form is invalid!!');
            this.alertService.showErrorAlert("Please fill all required fields and correct the errors.", "Form is invalid!!");
            return;
        }

        if (this.id && this.id.length > 0) {
            let _model = { ...this.form.value, Id: this.id };
            this.service.updateUser(_model)
                .subscribe((val: any) => {
                    this.activeModal.close(true);
                });
        } else {
            this.service.addNewUser(this.form.value)
                .subscribe((val: any) => {
                    this.activeModal.close(true);
                });
        }
    }

    ngOnDestroy(): void {
        this.cleanup(); // Cleanup subscriptions
    }
}
