import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";

export class RoleSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: "asc" | "desc") {
        super(sortField, sortOrder);
    }
}

export class Role extends BaseEntity {
    Name: string = '';
    Features: string[] = [];
}
