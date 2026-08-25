import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";

export class SalesOrderSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class SalesOrder extends BaseEntity {
    BranchId: string = '';
    BranchName: string = '';
    InvoiceNo: string = '';
    CustomerId: string = '';
    CustomerName: string = '';
    EmployeeId: string = '';
    EmployeeName: string = '';
    OrderDate: Date | string = new Date().toISOString();
    TotalAmount: number = 0;
    TotalDiscount: number = 0;
    TransactionVoucherId: string = '';
    AmountPaid: number = 0;
    LastPaymentDate: Date | string = new Date().toISOString();
    SalesOrderDetails: SalesOrderDetail[] = [];

    constructor() {
        super();
    }
}

export class SalesOrderDetail {
    SalesOrderId: string = '';
    SupplierId: string = '';
    SupplierName: string = '';
    WareHouseId: string = '';
    WareHouseName: string = '';
    ProductId: string = '';
    ProductName: string = '';
    Quantity: number = 0;
    UnitPrice: number = 0;
    Discount: number = 0;
    TotalPrice: number = 0;
    UnitVAT: number = 0;
    TotalVAT: number = 0;
}