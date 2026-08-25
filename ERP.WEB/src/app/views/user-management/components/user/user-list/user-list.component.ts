import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PasswordResetComponent } from '../password-reset/password-reset.component';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import Swal from 'sweetalert2';
import { UserEditComponent } from '../user-edit/user-edit.component';
import { BehaviorSubject, firstValueFrom, lastValueFrom, Subject } from 'rxjs';
import { EnumToStringPipe } from '@/app/utils/enum-to-string-pipe';
import { BasePageListComponent } from '@app/components/base-component/base-page-list.component';
import { User, UserSearchOption } from '@core/models/user';
import { UserService } from '../../../services/user.service';
import { ActiveStatus, ButtonPermissionType, EntityType, UserTypeEnum } from '@core/models/enums';
import { QueryRecordsResponse } from '@core/models/query-response';
import { DynamicTableColumnConfig } from '@app/components/dynamic-form/dynamic-table-column.config';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';
import { ReactiveFormsModule } from '@angular/forms';
import { AppTableComponent } from '@app/components/app-table/app-table.component';

@Component({
    selector: 'app-user-list',
    templateUrl: './user-list.component.html',
    styleUrls: ['./user-list.component.scss'],
    standalone: true,
    imports: [CommonModule, DynamicFormComponent, ReactiveFormsModule, AppTableComponent],
    providers: [EnumToStringPipe]
})
export class UserListComponent extends BasePageListComponent implements OnInit {
    selectedUser?: User;
    // userForm: FormGroup;
    searchOption?: UserSearchOption;
    //userDataSource!: MatTableDataSource<User>;
    userList: any[] = []; // Load this list dynamically
    //displayedColumns: string[] = ['FirstName', 'LastName', 'DisplayName', 'Email', 'Status']; //'Id', , 'actions'
    totalRecords = 0;
    first = 0;
    last = 0;
    pageIndex = 0;
    pageSize = 10;
    loading = false;
    reloadSubject = new Subject<void>();

    activeMenuItems = [];

    updatedValues = {};

    constructor(
        public override injector: Injector,
        private modalService: NgbModal,
        private enumToStringPipe: EnumToStringPipe,
        private service: UserService
    ) {
        super(injector);

        this.moduleId = 'UserManagement.User';
        this.entityType = EntityType.User;

        this.breadscrums = [
            {
                title: 'SetUp',
                items: [],
                active: 'Users',
            },
        ];

        this.toolBarFilterConfig = [
            { row: 1, rowSpan: 1, column: 1, colSpan: 6, label: '', name: 'SearchTerm', type: 'text', placeholder: 'Search', validations: [], valueChange: (value, field) => this.applyFilter(value, field) },
            // {
            //     row: 1, column: 7, colSpan: 6, label: '', name: 'OrganizationId', type: 'autoComplete', placeholder: 'Organization',
            //     loadOptions: this.getAllOrganizations.bind(this),
            //     lazyOptions$: new BehaviorSubject<any[]>([]), // Reactive options
            //     value: 'All', valueChange: (value, field) => this.applyFilter(value, field)
            // },
        ];

        // Define toolbar actions
        this.toolbarActionConfig = [
            { label: 'New', icon: 'pi pi-plus', class: 'p-button-success', visible: this.hasButtonPermission(ButtonPermissionType.Add), action: () => this.addNew() },
            //{ label: 'Import', icon: 'pi pi-upload', class: 'p-button-help', fileUpload: true },
            //{ label: 'Export', icon: 'pi pi-upload', class: 'p-button-help', action: () => this.exportCSV() }
        ];

        //not using dynamic table. will integrate later.
        this.cols = [
            //sorting in navigation property doesn't work in EF dynamic, have to implement later.
            { field: 'OrganizationName', sortField: 'Organization.Name', header: 'Organization', sortable: true, width: '20%' },
            { field: 'FirstName', header: 'First Name', sortable: true, width: '15%' },
            { field: 'LastName', header: 'Last Name', sortable: true, width: '15%' },
            { field: 'UserName', header: 'User Name', sortable: true, width: '10%' },
            { field: 'Email', header: 'Email', sortable: true, width: '20%' },
            { field: 'UserType', sortField: 'UserType', header: 'User Type', valuePipe: (item: User) => this.enumToStringPipe.transform(item.UserType, UserTypeEnum), sortable: true, width: '10%' },
            {
                field: 'UserStatus', header: 'Status', class: (item) => 'user-badge status-' + this.getTableValue(item).toLowerCase(),
                valuePipe: (item) => this.getTableValue(item), sortable: false, width: '10%'
            },
            {
                field: '',
                header: 'Actions',
                type: 'action',
                width: '20%',
                actions: [
                    {
                        icon: 'pi pi-pencil',
                        class: 'p-button-rounded p-button-success mr-2',
                        click: (user) => this.editUser(user)
                    }
                    // {
                    //     icon: 'pi pi-trash',
                    //     class: 'p-button-rounded p-button-danger',
                    //     click: (user) => this.deleteUser(user),
                    //     // visibility: this.hasButtonPermission(ButtonPermissionType.Delete)
                    // }
                ],
                getMenuItems: (rowData: any) => [
                    // {
                    //     label: 'Edit',
                    //     icon: 'pi pi-pencil',
                    //     click: () => this.editUser(rowData)
                    // },
                    {
                        label: rowData.IsActive ? 'Deactivate' : 'Activate',
                        icon: 'pi pi-user-edit',
                        click: () => this.updateUserStatus(rowData),
                        visible: this.hasButtonPermission(ButtonPermissionType.Delete)
                    },
                    {
                        label: 'Reset Password',
                        icon: 'pi pi-key',
                        click: () => this.resetPassword(rowData),
                        visible: this.hasButtonPermission(ButtonPermissionType.Delete)
                    },

                    {
                        label: 'Delete',
                        icon: 'pi pi-trash',
                        click: () => this.deleteUser(rowData),
                        visible: this.hasButtonPermission(ButtonPermissionType.Delete)
                    }
                ]
            }
        ];
    }

    ngOnInit(): void {
        this.searchOption = new UserSearchOption("CreatedDate", "desc");
        // this.userForm = this.fb.group({
        //     SearchText: '',
        // });
        // this.refreshList();
    }

    applyFilter(value: any, field: any) {
        // this.pageIndex = 0;
        // this.refreshList();

        // Trigger to reload app-table.
        this.reloadSubject.next();
    }

    async refreshListAsync(event: any): Promise<QueryRecordsResponse<any>> {
        const _searchOption: UserSearchOption = {
            ...this.searchOption,
            ...this.form.value,
            ...event
        };

        return firstValueFrom(this.service.getUsers(_searchOption));
    }

    refreshList() {
        this.reloadSubject.next();

        // let _searchOption = {
        //     ...this.searchOption,
        //     ...this.form.value,
        //     PageIndex: this.pageIndex,
        //     PageSize: this.pageSize
        // } as UserSearchOption;

        // this.service.getUsers(_searchOption)
        //     .subscribe({
        //         next: (response) => {
        //             this.userList = response.Records;
        //             this.totalRecords = response.Count;
        //             //this.userDataSource = new MatTableDataSource(response.Records);
        //             //this.userDataSource.sort = this.sort;
        //             //this.userDataSource.paginator = this.paginator;
        //             this.loading = false;
        //         },
        //         error: (err) => { console.log(err); this.loading = false; }
        //     });
    }

    getTableValue(item: User) {
        return item.IsActive == true ? 'Active' : 'InActive';
    }

    getMenuItems(rowData: any, col: DynamicTableColumnConfig) {
        if (col.getMenuItems) {
            return col.getMenuItems(rowData) || [];
        }
        return [];
    }

    addNew() {
        const modalRef = this.modalService.open(UserEditComponent, {
            size: 'lg',
            centered: true
        });
        modalRef.componentInstance.user = new User();

        modalRef.result.then((result) => {
            if (result) {
                this.refreshList();
            }
        }).catch(() => {
            // Modal dismissed
        });
    }

    editUser(data: any) {
        const modalRef = this.modalService.open(UserEditComponent, {
            size: 'lg',
            centered: true
        });
        modalRef.componentInstance.user = data;

        modalRef.result.then((result) => {
            if (result) {
                this.refreshList();
            }
        }).catch(() => {
            // Modal dismissed
        });
    }

    resetPassword(data: User) {
        const modalRef = this.modalService.open(PasswordResetComponent, {
            size: 'md',
            centered: true
        });
        modalRef.componentInstance.user = data;

        modalRef.result.then((result) => {
            if (result) {
                this.refreshList();
            }
        }).catch(() => {
            // Modal dismissed
        });
    }

    updateUserStatus(data: User) {
        let updateStatus = ActiveStatus.Active;

        if (data.IsActive)
            updateStatus = ActiveStatus.Inactive;

        Swal.fire({
            title: 'Are you sure?',
            text: `This will set User as ${updateStatus}`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, update it!',
        }).then((result) => {
            if (result.value) {
                this.service.updateUserStatus(data.Id, updateStatus)
                    .subscribe((val: any) => {
                        this.refreshList();
                    });
            }
        });
    }

    deleteUser(data: any) {
        Swal.fire({
            title: 'Are you sure?',
            text: "You won't be able to revert this!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'Yes, delete it!',
        }).then((result) => {
            if (result.value) {
                // Swal.fire('Deleted!', 'Your file has been deleted.', 'success');
                this.service.deleteUser(data.Id)
                    .subscribe((val: any) => {
                        this.refreshList();
                    });
            }
        });

        //this.confirmationService.confirm({
        //    message: 'Are you sure you want to delete the selected user?',
        //    header: 'Confirm',
        //    icon: 'pi pi-exclamation-triangle',
        //    accept: () => {
        //        //this.products = this.products.filter(val => !this.selectedProducts.includes(val));
        //        //this.selectedProducts = null;
        //        this.service.deleteUser(data.Id)
        //            .subscribe((val: any) => {
        //                this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'User Deleted', life: 3000 });
        //                this.refreshList();
        //            });
        //    }
        //});
    }
}
