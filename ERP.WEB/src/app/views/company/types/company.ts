import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class CompanySearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Company extends BaseEntity {
    CompanyName: string = '';
    Address: string = '';
    PhoneNumber: string = '';
    OptionalPhoneNumber: string = '';
    Email: string = '';
    Website: string = '';
    LogoPath: string = '';
    TaxId: string = '';
    IsActive: boolean = false;
    
    constructor() {
        super();
    }
}

