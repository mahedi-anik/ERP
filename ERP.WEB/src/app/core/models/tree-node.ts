export class TreeNode<T = any> {
	key: string = '';
	data!: T;
	name: string = '';
	level: number = 0;
	expandable: boolean = false;
	expanded: boolean = false;
	selected: boolean = false;
	selectionIndeterminate: boolean = false;
	canAdd: boolean = false;
	addIndeterminate: boolean = false;
	canEdit: boolean = false;
	editIndeterminate: boolean = false;
	canView: boolean = false;
	viewIndeterminate: boolean = false;
	canDelete: boolean = false;
	deleteIndeterminate: boolean = false;
	canAll: boolean = false;
	allIndeterminate: boolean = false;
	specialPermissions: string = '';
	statusKeys: string = '';
	parent: TreeNode<T> | null = null;
	children: TreeNode<T>[] = [];
}
