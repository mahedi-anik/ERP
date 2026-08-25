import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";

// ============================
// AccountsHeadType
// ============================
export class AccountsHeadTypeSearchOption extends BaseSearchOption {
    constructor(sortField: string = 'AccountHeadTypeName', sortOrder: 'asc' | 'desc' = 'asc') {
        super(sortField, sortOrder);
    }
}

export class AccountsHeadType extends BaseEntity {
    SequenceId: number | null = null;
    AccountHeadTypeName: string = '';
    IsActive: boolean = true;
    constructor() { super(); }
}

// ============================
// AccountsSubHeadType
// ============================
export class AccountsSubHeadTypeSearchOption extends BaseSearchOption {
    constructor(sortField: string = 'AccountSubHeadTypeName', sortOrder: 'asc' | 'desc' = 'asc') {
        super(sortField, sortOrder);
    }
}

export class AccountsSubHeadType extends BaseEntity {
    AccountHeadTypeId: string = '';
    AccountHeadTypeName: string = '';
    AccountSubHeadTypeName: string = '';
    IsActive: boolean = true;
    constructor() { super(); }
}

// ============================
// FinancialYear
// ============================
export class FinancialYearSearchOption extends BaseSearchOption {
    constructor(sortField: string = 'FinancialYearName', sortOrder: 'asc' | 'desc' = 'asc') {
        super(sortField, sortOrder);
    }
}

export class FinancialYear extends BaseEntity {
    SequenceId: number | null = null;
    FinancialYearName: string = '';
    StartDate: string = '';
    EndDate: string = '';
    IsActive: boolean = true;
    constructor() { super(); }
}

// ============================
// TransactionHead
// ============================
export class TransactionHeadSearchOption extends BaseSearchOption {
    constructor(sortField: string = 'TransactionHeadName', sortOrder: 'asc' | 'desc' = 'asc') {
        super(sortField, sortOrder);
    }
}

export class TransactionHead extends BaseEntity {
    SequenceId: number | null = null;
    AccountHeadTypeId: string = '';
    AccountHeadTypeName: string = '';
    AccountSubHeadTypeId: string = '';
    AccountSubHeadTypeName: string = '';
    TransactionHeadName: string = '';
    IsActive: boolean = true;
    constructor() { super(); }
}

// ============================
// Voucher (CR)
// ============================
export class VoucherSearchOption extends BaseSearchOption {
    constructor(sortField: string = 'Date', sortOrder: 'asc' | 'desc' = 'desc') {
        super(sortField, sortOrder);
    }
}

export class Voucher extends BaseEntity {
    VoucherNo: string = '';
    VoucherType: string = '';
    Date: string = '';
    Amount: number = 0;
    Description: string = '';
    IsActive: boolean = true;
    constructor() { super(); }
}
