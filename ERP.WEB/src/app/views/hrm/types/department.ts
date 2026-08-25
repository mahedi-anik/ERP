import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class DepartmentSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Department extends BaseEntity {
    DepartmentName: string = '';
    Remarks: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

