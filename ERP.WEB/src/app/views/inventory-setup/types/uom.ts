import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";


export class UOMSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class UOM extends BaseEntity {
    SequenceId: number = 0;
    MeasurementName: string = '';
    Description: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}

