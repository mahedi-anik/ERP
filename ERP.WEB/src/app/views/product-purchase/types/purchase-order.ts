import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";

export class PurchaseOrderSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class PurchaseOrder extends BaseEntity {
    BranchId: string = '';
    BranchName: string = '';
    ChallanNo: string = '';
    SupplierId: string = '';
    SupplierName: string = '';
    WarehouseId: string = '';
    WarehouseName: string = '';
    PurchaseType: string = '';
    LCNo: string = '';
    SupplierInvoiceNo: string = '';
    OrderDate: Date | string = new Date().toISOString();
    TotalAmount: number = 0;
    TransactionVoucherId: string = '';
    ExpectedArrivalDate: Date | string = new Date().toISOString();
    PurchaseOrderDetails: PurchaseOrderDetail[] = [];

    constructor() {
        super();
    }
}

export class PurchaseOrderDetail {
    PurchaseOrderId: string = '';
    ProductId: string = '';
    ProductName: string = '';
    Quantity: number = 0;
    UnitPrice: number = 0;
    TotalPrice: number = 0;
    UnitVAT: number = 0;
    TotalVAT: number = 0;
}