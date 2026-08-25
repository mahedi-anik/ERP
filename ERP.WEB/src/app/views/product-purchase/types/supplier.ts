import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class SupplierSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Supplier extends BaseEntity {

    BranchId: string = '';
    BranchName: string = '';
    TransactionHeadId: string = '';
    TransactionHeadName: string = '';
    SupplierName: string = '';
    Mobile: string = '';
    Email: string = '';
    ContactPersonName: string = '';
    ContactPersonMobile: string = '';
    Address: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

