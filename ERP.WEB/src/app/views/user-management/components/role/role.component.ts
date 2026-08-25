import { Component, Input, ViewChild, ChangeDetectorRef, ChangeDetectionStrategy, OnDestroy, Injector } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ModuleResponse } from 'src/app/core/models/module.response';
import '../../../shared/helpers/array-extension';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';
import { BasePageComponent } from '@app/components/base-component/base-page.component';
import { Role } from '../../types/role';
import { ModulePermission } from '../../types/module-permission.model';
import { TreeNode } from '@core/models/tree-node';
import { AlertService } from '@core/services/alert.service';
import { RoleService } from '../../services/role.service';
import { ModuleService } from '../../services/module.service';
import { ModuleSearchOption } from '../../types/module.model';

@Component({
    selector: 'app-role',
    templateUrl: './role.component.html',
    styleUrls: ['./role.component.sass'],
    changeDetection: ChangeDetectionStrategy.Default,
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        FormsModule,
        DynamicFormComponent,
    ],
})
export class RoleComponent extends BasePageComponent implements OnDestroy {
    @Input() Role!: Role;
    isActive = true;
    imageUrl: string = "/assets/images/Role/admin.jpg";
    fileToUpload?: File;

    roleId = '';
    hide = true;
    @ViewChild("roles") shoes: any = [];
    roleList: any[] = [];
    selected: any;
    selectedList: any = [];
    rolesSet = new Map();

    allModuleList: ModuleResponse[] = [];
    treeColumns: any[] = [
        { field: 'Title', type: 'label', header: 'Menu' },
        { field: 'AllowedToAdd', type: 'checkbox', header: 'Add' },  // Checkbox column
        { field: 'AllowedToEdit', type: 'checkbox', header: 'Edit' },  // Checkbox column
        { field: 'AllowedToDelete', type: 'checkbox', header: 'Delete' },  // Checkbox column
        { field: 'AdditionalFeatures', type: 'dropdown', header: 'Additional' }  // Checkbox column
    ];
    treeNodeList: any[] = [];
    selectedNodes: TreeNode<ModulePermission>[] = [];
    allNodeExpanded = false;
    isRoleLoaded = false;
    isPermissionLoaded = false;

    constructor(
        injector: Injector,
        private readonly alertService: AlertService,
        private readonly service: RoleService,
        // private readonly organizationService: OrganizationService,
        private readonly moduleService: ModuleService,
        private readonly cd: ChangeDetectorRef,
    ) {
        super(injector);

        this.formFields = [
            // {
            //     row: 1, column: 1, colSpan: 12, label: 'Organization', name: 'OrganizationId', type: 'autoComplete',
            //     loadOptions: this.getAllOrganizations.bind(this),
            //     lazyOptions$: new BehaviorSubject<any[]>([]), // Reactive options
            //     //valueChanges
            // },
            { row: 2, rowSpan: 1, column: 1, colSpan: 6, label: 'Role Name', name: 'Name', type: 'text', placeholder: 'Enter role name', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
        ];
    }

    ngOnInit(): void {
        this.initialize();
        this.loadAvailableModules('');
    }

    override loadData() {
        if (this.roleId && this.roleId.length > 0) {
            this.service.getRole(this.roleId)
                .subscribe((response) => {
                    this.loadDataSuccess(response.Result);
                });
        }
        else
            this.loadDataSuccess(new Role());
    }

    loadDataSuccess(response: Role) {
        this.Role = response;
        this.form.patchValue(response);
        this.isRoleLoaded = true;
        this.syncRoleWithPermission();

        // // Subscribe to OrganizationId value changes
        // this.form.get('OrganizationId').valueChanges
        //     .subscribe((organizationId) => {
        //         // Clear RoleId value when OrganizationId changes
        //         this.form.get('RoleId').setValue(null);

        //         // Fetch new roles for the selected organization
        //         this.loadAvailableModules(organizationId)
        //             .then((roles) => {
        //                 // Update the lazyOptions$ for RoleId
        //                 const roleField = this.formFields.find(f => f.name === 'RoleId');
        //                 if (roleField) {
        //                     roleField.lazyOptions$.next(roles);
        //                 }
        //             });
        //     });
    }

    //loadAvailableModules(organizationId: string) {
    //    var moduleSearchOption = new ModuleSearchOption(null, null);
    //    moduleSearchOption.OrganizationId = organizationId;
    //    this.moduleService.getAvailableModules(moduleSearchOption)
    //        .subscribe((response) => {
    //            this.allModuleList = response.Records;
    //            this.isPermissionLoaded = true;
    //            this.syncRoleWithPermission();
    //        });
    //}

    async loadAvailableModules(organizationId: string): Promise<any[]> {
        const moduleSearchOption = new ModuleSearchOption(null, null);
        moduleSearchOption.OrganizationId = organizationId;

        try {
            const response = await this.moduleService.getAvailableModules(moduleSearchOption).toPromise();
            this.allModuleList = response.Records;
            this.isPermissionLoaded = true;
            this.syncRoleWithPermission();

            return this.allModuleList; // Return the module list
        } catch (error) {
            console.error("Error loading available modules:", error);
            throw error; // Propagate the error if needed
        }
    }

    syncRoleWithPermission() {
        if (this.isRoleLoaded && this.isPermissionLoaded) {
            this.makeTreeNode();
            //this.loadPermissions();
            // this.loading = false
        }
    }

    makeTreeNode() {
        this.selectedNodes = [];
        this.treeNodeList = this.makeChildNode(this.allModuleList.filter(f => !f.ParentModuleId));
        this.cd.detectChanges();
    }

    makeChildNode(permissions: ModuleResponse[]): TreeNode<ModulePermission>[] {
        if (!permissions || permissions.length == 0) {
            return [];
        }

        const treeNodes: TreeNode<ModulePermission>[] = [];

        permissions.sortBy('Order')
            .forEach((p: ModuleResponse) => {
                p.ChildModules = this.allModuleList.filter(f => f.ParentModuleId === p.ModuleId);

                let rowData = { ...p } as ModulePermission;

                const treeNode: TreeNode<ModulePermission> = {
                    ... new TreeNode<ModulePermission>(),
                    data: rowData,
                    key: p.ModuleId.toString()
                };

                treeNode.children = this.makeChildNode(p.ChildModules.filter(f => f.IsMenuItem));

                //AllowedToAdd
                let addFeatureId = rowData.ModuleId + "/Add"; // roleTreeTableSource.Features.find(f => f.endsWith('/Add'));
                rowData.HasAddPermission = rowData.Features.some(f => f === addFeatureId);

                //AllowedToEdit
                let editFeatureId = rowData.ModuleId + "/Edit"; // roleTreeTableSource.Features.find(f => f.endsWith('/Add'));
                rowData.HasEditPermission = rowData.Features.some(f => f === editFeatureId);

                let deleteFeatureId = rowData.ModuleId + "/Delete"; // roleTreeTableSource.Features.find(f => f.endsWith('/Add'));
                rowData.HasDeletePermission = rowData.Features.some(f => f === deleteFeatureId);

                //preparing selected nodes.
                if (this.Role?.Features?.some(x => x === rowData.ModuleId)) {

                    //AllowedToAdd
                    rowData.AllowedToAdd = this.Role.Features.some(f => f === addFeatureId);

                    //AllowedToEdit
                    rowData.AllowedToEdit = this.Role.Features.some(f => f === editFeatureId);

                    //AllowedToEdit
                    rowData.AllowedToDelete = this.Role.Features.some(f => f === deleteFeatureId);

                    let additionalAvailableFeatures = rowData.Features
                        .filter(f => f.includes(rowData.ModuleId + "/"))
                        .filter(f => f !== addFeatureId && f !== editFeatureId && f !== deleteFeatureId)
                        .map(m => m.replace(rowData.ModuleId + "/", ""));
                    rowData.AdditionalAvailableFeatures = additionalAvailableFeatures;

                    let additionalSelectedFeatures = this.Role.Features
                        .filter(f => f.includes(rowData.ModuleId + "/"))
                        .filter(f => f !== addFeatureId && f !== editFeatureId && f !== deleteFeatureId)
                        .map(m => m.replace(rowData.ModuleId + "/", ""));
                    rowData.AdditionalSelectedFeatures = additionalSelectedFeatures;

                    const totalChildNodeCount = treeNode.children ? treeNode.children.length : 0;

                    const selectedNodeCount = treeNode.children.filter(f => this.selectedNodes.some(x => x.data.ModuleId === f.data.ModuleId)).length;

                    if (selectedNodeCount === totalChildNodeCount)
                        this.selectedNodes.push(treeNode);
                    else
                        treeNode.selectionIndeterminate = true;
                }
                treeNodes.push(treeNode);
            });

        return treeNodes;
    }

    toggleExpandCollapse() {
        this.allNodeExpanded = !this.allNodeExpanded;
        //this.treeNodeList.forEach((n) => {
        //	n.expanded = this.allNodeExpanded;
        //});
        this.toggleExpandCollapseChild(this.treeNodeList);
        //this.cd.detectChanges();
    }

    toggleExpandCollapseChild(nodes: TreeNode<ModulePermission>[]) {
        nodes.forEach((n) => {
            if (n.children && n.children.length > 0) {
                n.expanded = this.allNodeExpanded;
                this.toggleExpandCollapseChild(n.children);
            }
        });
    }
    nodeSelect(event: any) {
        //console.log('nodeSelect()' + JSON.stringify(event));
        //console.log('SelectedNodes:' + JSON.stringify(this.selectedNodes));
        //this.msgs = [];
        //this.msgs.push({ severity: 'info', summary: 'Node Selected', detail: event.node.data.name });
    }

    nodeUnselect(event: any) {
        //console.log('nodeUnselect()' + event);
        //this.msgs = [];
        //this.msgs.push({ severity: 'info', summary: 'Node Unselected', detail: event.node.data.name });
    }

    onRowDblclick(event: any) {
        //console.log('onRowDblclick()' + event);
        //this.msgs = [];
        //this.msgs.push({ severity: 'info', summary: 'Node Selected', detail: "The TreeTable row double click is invoked" });
    }

    toggleNode(node: any) {
        node.expanded = !node.expanded;
    }
    viewNode(node: TreeNode<ModulePermission>) {
        //console.log('viewNode()' + event);
        //this.msgs = [];
        //this.msgs.push({ severity: 'info', summary: 'Node Selected', detail: node.data.name });
    }

    deleteNode(node: TreeNode<ModulePermission>) {
        //console.log('deleteNode()' + event);
        //node.parent.children = node.parent.children.filter(n => n.data !== node.data);
        //this.msgs = [];
        //this.msgs.push({ severity: 'info', summary: 'Node Deleted', detail: node.data.name });
    }

    // Method to handle checkbox changes
    onCheckboxChange(event: any, rowData: any, propertyPath: string) {
        rowData[propertyPath] = event.checked;; // event.target.checked;
        if (event.checked) {
            console.log('Checked:', rowData);
        } else {
            console.log('Unchecked:', rowData);
        }
    }

    prepareFeatueIds(): string[] {
        let selectedFeatures: any[] = [];
        this.selectedNodes.forEach(f => {
            selectedFeatures.push(f.data.ModuleId);
            if (f.data.AllowedToAdd)
                selectedFeatures.push(f.data.ModuleId + "/Add");
            if (f.data.AllowedToEdit)
                selectedFeatures.push(f.data.ModuleId + "/Edit");
            if (f.data.AllowedToDelete)
                selectedFeatures.push(f.data.ModuleId + "/Delete");
            if (f.data.AdditionalSelectedFeatures && f.data.AdditionalSelectedFeatures.length != 0) {
                f.data.AdditionalSelectedFeatures.forEach(ad => {
                    selectedFeatures.push(f.data.ModuleId + "/" + ad);
                })
            }
        });
        return selectedFeatures;
    }

    onFormSubmit() {
        if (!this.form.valid) {
            //Swal.fire('Form is invalid!!');
            this.alertService.showErrorAlert('Error', 'Form is invalid!!');
        }

        let _model = { ...this.form.value, Id: this.roleId } as Role;

        _model.Features = this.prepareFeatueIds();

        if (this.roleId && this.roleId.length > 0) {
            this.service.updateRole(_model)
                .subscribe((val: any) => {
                    this.close(true);
                });
        } else {
            this.service.addNewRole(_model)
                .subscribe((val: any) => {
                    this.close(true);
                });
        }
    }

    ngOnDestroy(): void {
        this.cleanup(); // Cleanup subscriptions
    }
}
