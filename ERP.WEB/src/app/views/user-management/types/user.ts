import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";
import { UserTypeEnum } from "@core/models/enums";

export class UserSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: "asc" | "desc") {
        super(sortField, sortOrder);
    }
}

export class User extends BaseEntity {
    OrganizationId: string = '';
    Img: string = '';
    Username: string = '';
    // Password: string;
    FirstName: string = '';
    LastName: string = '';
    DisplayName: string = '';
    UserType: UserTypeEnum = UserTypeEnum.User;
    Email: string = '';
    PhoneNumber: string = '';
    MemberId: string = '';
    IsActive: boolean = false;
    Roles: string[] = [];
    AccessToken?: string;
}

