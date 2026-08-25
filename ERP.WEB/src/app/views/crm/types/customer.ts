import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class CustomerSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Customer extends BaseEntity {
    BranchId: string = '';
    BranchName: string = '';
    CustomerCategoryId: string = '';
    CategoryName: string = '';
    CustomerName: string = '';
    TransactionHeadId: string = '';
    TransactionHeadName: string = '';
    Mobile: string = '';
    Email: string = '';
    Address: string = '';
    CreditLimit: number = 0;
    IsCreditHold: boolean = false;
    PrimaryContactName: string = '';
    PrimaryContactPhone: string = '';
    PrimaryContactEmail: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

