import { Component, Input, ChangeDetectorRef, ChangeDetectionStrategy, OnDestroy, Injector } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Role, RoleSearchOption } from '../../types/role';
import { UserService } from '../../services/user.service';
import { RoleService } from '../../services/role.service';
import { User } from '../../types/user';
import { NgbModal, NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { BaseModalComponent } from '@app/components/base-component/base-modal.component';

@Component({
    selector: 'app-user',
    templateUrl: './user.component.html',
    styleUrls: ['./user.component.scss'],
    changeDetection: ChangeDetectionStrategy.Default,
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
    ],
})
export class UserComponent extends BaseModalComponent implements OnDestroy {
    @Input() user?: User;
    isActive = true;
    imageUrl: string = "/assets/images/user/admin.jpg";
    fileToUpload?: File | null;
    roleList: string[] = [];

    constructor(
        injector: Injector,
        public override activeModal: NgbActiveModal,
        public override _fb: FormBuilder,
        private service: UserService,
        private roleService: RoleService,
        private cd: ChangeDetectorRef
    ) {
        super(activeModal, _fb, injector);

        this.form = this._fb.group({
            OrganizationId: ['', Validators.required],
            MemberId: ['', Validators.required],
            FirstName: ['', Validators.required],
            LastName: ['', Validators.required],
            Email: ['', Validators.required],
            PhoneNumber: ['', Validators.required],
            Roles: ['', Validators.required],
            //UserType: ['', Validators.required],
            //Password: [null, Validators.required],
            //ConfirmPassword: [null, Validators.required],
        });
    }

    ngOnInit(): void {
        this.initialize();
        this.getAllRoles();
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

    loadDataSuccess(response: User) {
        this.updatedValues = response;
        // Set the roles from the response
        if (response.Roles && Array.isArray(response.Roles)) {
            this.form.patchValue({
                Roles: response.Roles
            });
        }
    }

    getAllRoles() {
        this.roleService.getRoles(new RoleSearchOption('Name', 'asc'))
            .subscribe(data => {
                this.roleList = data.Records.map((o: Role) => o.Name);
            });
    }

    onRoleChange(event: any, role: string) {
        const currentRoles = this.form.get('Roles')?.value || [];
        if (event.target.checked) {
            this.form.get('Roles')?.setValue([...currentRoles, role]);
        } else {
            this.form.get('Roles')?.setValue(currentRoles.filter((r: string) => r !== role));
        }
    }

    isRoleSelected(role: string): boolean {
        const currentRoles = this.form.get('Roles')?.value || [];
        return currentRoles.includes(role);
    }

    handleFileInput(file: FileList) {
        this.fileToUpload = file.item(0);
        //Preview upload image
        var reader = new FileReader();
        reader.onload = (event: any) => {
            this.imageUrl = event.target.result;
        }

        if (this.fileToUpload) {
            reader.readAsDataURL(this.fileToUpload);
        }
    }

    onFormSubmit() {
        if (!this.form.valid) {
            // Show validation error - could use Bootstrap alert or toast here
            alert("Form is invalid!");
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
