import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class ProductCategorySearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class ProductCategory extends BaseEntity {
    SequenceId: number = 0;
    CategoryName: string = '';
    Description: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

