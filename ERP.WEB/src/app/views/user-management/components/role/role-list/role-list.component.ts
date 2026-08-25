import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { BehaviorSubject, firstValueFrom, Subject } from 'rxjs';
import { CommonModule } from '@angular/common';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';
import { BasePageListComponent } from '@app/components/base-component/base-page-list.component';
import { Role, RoleSearchOption } from '../../../types/role';
import { RoleService } from '../../../services/role.service';
import { ButtonPermissionType, EntityType } from '@core/models/enums';
import { QueryRecordsResponse } from '@core/models/query-response';
import Swal from 'sweetalert2';
import { AppTableComponent } from '@app/components/app-table/app-table.component';

@Component({
    selector: 'app-role-list',
    templateUrl: './role-list.component.html',
    styleUrls: ['./role-list.component.sass'],
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        DynamicFormComponent,
        AppTableComponent
    ]
})
export class RoleListComponent extends BasePageListComponent implements OnInit {
    searchOption: RoleSearchOption;
    //roleDataSource!: MatTableDataSource<Role>;
    displayedColumns: string[] = ['Name', 'actions']; //'Id',

    roleList: Role[] = []; // Load this list dynamically
    selectedRole: any;


    updatedValues = {};
    reloadSubject = new Subject<void>();

    constructor(
        //public dialog: MatDialog,
        public override injector: Injector,
        private service: RoleService,
        private router: Router
    ) {
        super(injector);

        this.moduleId = 'UserManagement.Role';
        this.entityType = EntityType.Role;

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
            { label: 'New', icon: 'pi pi-plus', class: 'p-button-success', visible: this.hasFeaturePermission(this.moduleId + '/' + 'Add'), action: () => this.addNew() },
            //{ label: 'Import', icon: 'pi pi-upload', class: 'p-button-help', fileUpload: true },
            //{ label: 'Export', icon: 'pi pi-upload', class: 'p-button-help', action: () => this.exportCSV() }
        ];

        this.searchOption = new RoleSearchOption("Id", "asc");
        // Define table columns
        this.cols = [
            { field: 'OrganizationName', sortField: 'Organization.Name', header: 'Organization Name', sortable: true, width: '30%' },
            { field: 'Name', header: 'Role Name', sortable: true, width: '40%' },
            // { field: 'Status', header: 'Status', valuePipe: (item) => 'Active', sortable: true, width: '20%' },
            {
                field: 'actions',
                header: 'Actions',
                type: 'action',
                width: '10%',
                actions: [
                    {
                        icon: 'pi pi-pencil',
                        class: 'p-button-rounded p-button-success mr-2',
                        style: {},
                        click: (user) => this.edit(user)
                    },
                    {
                        icon: 'pi pi-trash',
                        class: 'p-button-rounded p-button-danger',
                        style: {},
                        visible: this.hasButtonPermission(ButtonPermissionType.Delete),
                        click: (user) => this.delete(user)
                    }
                ]
            }
        ];
    }

    ngOnInit(): void {
        // this.refreshList();
    }

    applyFilter(value: any, field: any) {
        // this.refreshList();

        // Trigger to reload app-table.
        this.reloadSubject.next();
    }

    async refreshListAsync(event: any): Promise<QueryRecordsResponse<any>> {
        const _searchOption: RoleSearchOption = {
            ...this.searchOption,
            ...this.form.value,
            ...event
        };

        return firstValueFrom(this.service.getRoles(_searchOption));
    }

    refreshList() {
        let _searchOption = {
            ...this.searchOption,
            ...this.form.value
        };
        this.service.getRoles(_searchOption)
            .subscribe({
                next: (response) => {
                    this.roleList = response.Records;
                    //this.roleDataSource = new MatTableDataSource(response.Records);
                    //this.roleDataSource.sort = this.sort;
                    //this.roleDataSource.paginator = this.paginator;
                },
                error: console.log,
            });
    }

    addNew() {
        //const dialogRef = this.dialogService.open(RoleComponent, {
        //    data: new Role()
        //});
        //dialogRef.onClose.subscribe({
        //    next: (val) => {
        //        if (val) {
        //            this.refreshList();
        //        }
        //    },
        //});

        this.router.navigate(['/uam/role/add']);
    }

    edit(data: Role) {
        let queryParam = { Id: data.Id };
        this.router.navigate(['/uam/role/edit'], { queryParams: queryParam });

        /*const dialogRef = this.dialogService.open(RoleComponent, {
            data,
            //maxHeight: '100vh',  // Override max width
        });
    
        dialogRef.onClose
            .subscribe({
                next: (val) => {
                    if (val) {
                        this.refreshList();
                    }
                },
            });*/
    }

    delete(data: Role) {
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
                this.service.deleteRole(data.Id)
                    .subscribe((val: any) => {
                        this.refreshList();
                    });
            }
        });

        //this.confirmationService.confirm({
        //    message: 'Are you sure you want to delete the selected Role?',
        //    header: 'Confirm',
        //    icon: 'pi pi-exclamation-triangle',
        //    accept: () => {
        //        //this.products = this.products.filter(val => !this.selectedProducts.includes(val));
        //        //this.selectedProducts = null;
        //        this.service.deleteRole(data.Id)
        //            .subscribe((val: any) => {
        //                this.messageService.add({ severity: 'success', summary: 'Successful', detail: 'User Deleted', life: 3000 });
        //                this.refreshList();
        //            });
        //    }
        //});
    }
}
