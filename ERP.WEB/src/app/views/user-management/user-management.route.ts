import { Routes } from '@angular/router';

import { UserListComponent } from './components/user/user-list/user-list.component';
import { UserComponent } from './components/user/user.component';
import { UserEditComponent } from './components/user/user-edit/user-edit.component';
import { RoleListComponent } from './components/role/role-list/role-list.component';
import { RoleEditComponent } from './components/role/role-edit/role-edit.component';
import { UserProfilePageComponent } from './components/user/user-profile/user-profile.component';

export const UAM_ROUTES: Routes = [
    {
        path: 'user',
        component: UserListComponent,
        data: { title: 'Manage User' }
    },
    {
        path: 'user/add',
        component: UserComponent
    },
    {
        path: 'user/edit',
        component: UserEditComponent
    },
    {
        path: 'user/user-profile',
        component: UserProfilePageComponent
    },
    {
        path: 'role',
        component: RoleListComponent
    },
    {
        path: 'role/add',
        component: RoleEditComponent
    },
    {
        path: 'role/edit',
        component: RoleEditComponent
    },
];