import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class ProductBrandSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class ProductBrand extends BaseEntity {
    SequenceId: number = 0;
    BrandName: string = '';
    Description: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

