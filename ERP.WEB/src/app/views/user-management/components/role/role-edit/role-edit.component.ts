import { Component, Input, ChangeDetectorRef, ChangeDetectionStrategy, OnDestroy, AfterViewInit, OnInit, Injector } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { ModuleResponse } from 'src/app/core/models/module.response';
import { CommonModule } from '@angular/common';
import { DynamicFormComponent } from '@app/components/dynamic-form/dynamic-form.component';
import { BasePageComponent } from '@app/components/base-component/base-page.component';
import { Role } from '../../../types/role';
import { ModulePermission } from '../../../types/module-permission.model';
import { TreeNode } from '@core/models/tree-node';
import { RoleService } from '../../../services/role.service';
import { ModuleService } from '../../../services/module.service';
import { ModuleSearchOption } from '../../../types/module.model';
import { AlertService } from '@core/services/alert.service';

@Component({
    selector: 'app-role-edit',
    templateUrl: './role-edit.component.html',
    styleUrls: ['./role-edit.component.scss'],
    changeDetection: ChangeDetectionStrategy.Default,
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        DynamicFormComponent
    ]
})
export class RoleEditComponent extends BasePageComponent implements OnInit, AfterViewInit, OnDestroy {
    @Input() Role!: Role;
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
    treeNodeList: TreeNode<ModulePermission>[] = [];
    selectedNodes: TreeNode<ModulePermission>[] = [];
    selectionKeys: any = {}; // Tracks selection state
    allNodeExpanded = false;
    isRoleLoaded = false;
    isPermissionLoaded = false;

    constructor(
        injector: Injector,
        private readonly service: RoleService,
        private readonly moduleService: ModuleService,
        private readonly alertService: AlertService,
        private readonly cd: ChangeDetectorRef,
    ) {
        super(injector);

        this.moduleId = 'UserManagement.Role';

        this.formFields = [
            // {
            //     row: 1, column: 1, colSpan: 6, label: 'Organization', name: 'OrganizationId', type: 'autoComplete',
            //     loadOptions: this.getAllOrganizations.bind(this),
            //     lazyOptions$: new BehaviorSubject<any[]>([]), // Reactive options
            //     //valueChanges
            // },
            { row: 2, rowSpan: 1, column: 1, colSpan: 6, label: 'Role Name', name: 'Name', type: 'text', placeholder: 'Enter role name', validations: [{ name: 'required', validator: Validators.required, message: 'Required' }] },
        ];
    }

    ngOnInit(): void {
        this.initialize();
        //this.loadAvailableModules();
    }

    ngAfterViewInit(): void {
        // this.subscribeToValueChange();
    }

    override loadData() {
        if (this.id && this.id.length > 0) {
            this.service.getRole(this.id)
                .subscribe((response) => {
                    this.loadDataSuccess(response.Result);
                });
        }
        else
            this.loadDataSuccess(new Role());
    }

    loadDataSuccess(response: Role) {
        this.Role = response;
        //this.form.patchValue(response);
        this.updatedValues = response;

        this.isRoleLoaded = true;
        this.syncRoleWithPermission();
    }

    loadAvailableModules() {
        this.moduleService.getAvailableModules(new ModuleSearchOption())
            .subscribe((response) => {
                this.allModuleList = response.Records;
                this.isPermissionLoaded = true;
                this.syncRoleWithPermission();
            });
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

        permissions.sort((a, b) => a.Order - b.Order)
            .forEach((p: ModuleResponse) => {
                p.ChildModules = this.allModuleList.filter(f => f.ParentModuleId === p.ModuleId);

                let rowData = { ...p } as ModulePermission;

                const treeNode: TreeNode<ModulePermission> = {
                    ... new TreeNode<ModulePermission>(),
                    data: rowData,
                    key: p.ModuleId.toString()
                };

                treeNode.children = this.makeChildNode(p.ChildModules.filter((f: ModuleResponse) => f.IsMenuItem));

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

                    this.prepareSelectionKeys(treeNode);
                }

                treeNodes.push(treeNode);
            });

        return treeNodes;
    }

    prepareSelectionKeys(node: TreeNode<ModulePermission>) {
        const totalChildNodeCount = node.children ? node.children.length : 0;

        //const selectedNodeCount = childNode.children.filter(f => this.selectedNodes.some(x => x.data.ModuleId === f.data.ModuleId)).length;
        //const selectedNodeCount = childNode.children.filter(f => this.selectionKeys[f.data.ModuleId]); //).length;
        //Object.keys(this.selectionKeys).filter(f => f.)
        //let selectedNode = this.selectionKeys[f.data.ModuleId]

        // Loop through nodes and find matching keys from selectionKeys
        let matchedNodes = [];

        node.children.forEach(node => {
            // Check if node.key exists as a top-level key in selectionKeys
            const topLevelMatch = this.selectionKeys[node.key];
            // Check if node.key exists in any of the nested objects in selectionKeys
            if (topLevelMatch?.checked)
                matchedNodes.push(node.key);
        });

        let selectedNodeCount = matchedNodes.length;

        if (selectedNodeCount === totalChildNodeCount) {
            //this.selectedNodes.push(childNode);
            this.selectionKeys[node.key] = {
                checked: true,
                partialChecked: false
            };
        }
        else {
            //childNode.partialSelected = true;
            this.selectionKeys[node.key] = {
                checked: false,
                partialChecked: true
            };
        }
    }

    toggleExpandCollapse() {
        this.allNodeExpanded = !this.allNodeExpanded;
        //this.treeNodeList.forEach((n) => {
        //	n.expanded = this.allNodeExpanded;
        //});
        this.toggleExpandCollapseChild(this.treeNodeList);
        //this.cd.detectChanges();
    }

    toggleExpandCollapseChild(nodes: TreeNode[]) {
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

    nodeExpand(event: any) {
        //console.log('nodeExpand()' + event);
        //if (event.node) {
        //	//in a real application, make a call to a remote url to load children of the current node and add the new nodes as children
        //	this.nodeService.getTouristPlaces().subscribe(nodes => event.node.children = nodes);
        //}
    }

    viewNode(node: TreeNode) {
        //console.log('viewNode()' + event);
        //this.msgs = [];
        //this.msgs.push({ severity: 'info', summary: 'Node Selected', detail: node.data.name });
    }

    deleteNode(node: TreeNode) {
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

    getPartiallySelectedNodes(): string[] {
        return Object.keys(this.selectionKeys).filter(key => this.selectionKeys[key] === 'partial');
    }

    // Call this method wherever needed to log or use the partially selected nodes
    logPartiallySelectedNodes() {
        const partiallySelected = this.getPartiallySelectedNodes();
        console.log('Partially selected nodes:', partiallySelected);
    }

    prepareFeatueIds(): string[] {
        this.syncSelection();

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

    // Sync selectionKeys to selectedNodes
    syncSelection(): void {
        this.selectedNodes = [];
        Object.keys(this.selectionKeys).forEach(key => {
            const node = this.findNodeByKey(this.treeNodeList, key);
            if (node) {
                this.selectedNodes.push(node);
            }
        });
    }

    // Helper function to find a node by key in the tree structure
    findNodeByKey(nodes: TreeNode[], key: string): TreeNode | null {
        for (const node of nodes) {
            if (node.key === key) {
                return node;
            }
            if (node.children) {
                const childNode = this.findNodeByKey(node.children, key);
                if (childNode) {
                    return childNode;
                }
            }
        }
        return null;
    }

    onFormSubmit() {
        if (!this.form.valid) {
            //Swal.fire('Form is invalid!!');
            this.alertService.showErrorAlert('Error', "Form is invalid!!");
            return;
        }

        let _model = { ...this.form.value, Id: this.id } as Role;

        _model.Features = this.prepareFeatueIds();

        if (this.id && this.id.length > 0) {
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
