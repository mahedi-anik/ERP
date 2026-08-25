import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class WarehouseSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Warehouse extends BaseEntity {

    BranchId: string = '';
    BranchName: string = '';
    WarehouseName: string = '';
    Location: string = '';
    ManagerName: string = '';
    ContactNumber: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

