import { BaseSearchOption } from "@core/models/base-search-option";
import { ModuleTypeEnum } from "@core/models/enums";

export class ModuleSearchOption extends BaseSearchOption {
    constructor(sortField: string = '', sortOrder: "asc" | "desc" = 'asc') {
        super(sortField, sortOrder);
    }
}

export class Module {
    moduleType!: ModuleTypeEnum;  // Required field in C#
    title?: string;  // Optional in C# because there's a string length validation but no 'Required' attribute
    path?: string;   // Same logic as above

    parentModuleId?: string | null;  // Nullable string, same as `string?` in C#
    parentModule?: Module;  // ForeignKey reference to the same class

    isMenuItem: boolean = true;  // Default value in C#
    // hasQueryParam: boolean = false;  // Commented out in C#

    icon?: string;  // Nullable field
    iconType?: string;  // Nullable field

    order!: number;  // Required in C#, TypeScript uses `number` instead of `short`

    // rolePermissions?: RolePermission[]; // Commented out in C#

    // moduleFeatures?: FeatureModuleMap[];  // Collection of FeatureModuleMap
    childModules?: Module[];  // Collection of AppModule, self-referencing

    constructor(init?: Partial<Module>) {
        Object.assign(this, init);  // Optional constructor to initialize properties
    }
}
