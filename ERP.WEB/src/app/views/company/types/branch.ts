import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class BranchSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Branch extends BaseEntity {
    SequenceId: number = 0;
    CompanyId: string = '';
    CompanyName: string = '';
    BranchName: string = '';
    Address: string = '';
    PhoneNumber: string = '';
    OptionalPhoneNumber: string = '';
    Email: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

