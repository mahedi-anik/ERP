import { BaseEntity } from './baseEntity.model';
import { UserTypeEnum } from './enums';
import { ModuleResponse } from './module.response';

export class CurrentUser extends BaseEntity {
    Username: string = '';
    FirstName: string = '';
    LastName: string = '';
    DisplayName: string = '';
    UserType: UserTypeEnum = UserTypeEnum.User;
    Email: string = '';
    PhoneNumber: string = '';
    Avatar: string = '';
    IsActive: boolean = false;
    status = 'online';
    Roles: string[] = [];
    // AccessToken?: string;
    UserModules: ModuleResponse[] = [];
}

