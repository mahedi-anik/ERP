import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class CustomerCategorySearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class CustomerCategory extends BaseEntity {
    CategoryName: string = '';
    Description: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

