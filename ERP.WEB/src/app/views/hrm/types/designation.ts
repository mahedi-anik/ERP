import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class DesignationSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Designation extends BaseEntity {
    DepartmentId: string = '';
    DepartmentName: string = '';
    DesignationName: string = '';
    Remarks: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

