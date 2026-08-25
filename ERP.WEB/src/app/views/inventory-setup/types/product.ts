import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class ProductSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Product extends BaseEntity {
    BranchId: string = '';
    BranchName: string = '';
    ProductCategoryId: string = '';
    CategoryName: string = '';
    ProductBrandId: string = '';
    BrandName: string = '';
    UnitMeasurementId: string = '';
    MeasurementName: string = '';
    TransactionHeadId: string = '';
    TransactionHeadName: string = '';
    ProductName: string = '';
    ShortName: string = '';
    Code: string = '';
    BuyingPrice: number = 0;
    SellingPrice: number = 0;
    VAT: number = 0;
    Description: string = '';
    ImageURL: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

