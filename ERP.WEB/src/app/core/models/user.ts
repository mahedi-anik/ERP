import { BaseSearchOption } from "./base-search-option";
import { BaseEntity } from "./baseEntity.model";
import { UserTypeEnum } from "./enums";

export class UserSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class User extends BaseEntity {
    OrganizationId: string = '';
    Img: string = '';
    Username: string = '';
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

