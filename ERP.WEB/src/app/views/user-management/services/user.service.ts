import { Injectable } from '@angular/core';
import { ApiService } from 'src/app/core/services/api.service';
import { PasswordReset } from '../types/password-reset';
import { UserSearchOption, User } from '../types/user';
import { ChangePassword } from '../types/change-password';
import { QueryRecordsResponse } from '@core/models/query-response';
import { ActiveStatus } from '@core/models/enums';
import { CurrentUser } from '@core/models/currentUser';

@Injectable({
    providedIn: 'root'
})
export class UserService {
    constructor(
        private http: ApiService
    ) {

    }

    getUsers(searchOption: UserSearchOption) {
        return this.http.get<QueryRecordsResponse<User>>('User/GetUsers', searchOption);
    }

    getUserByID(id: string) {
        return this.http.get<any>(`User/GetUser`, { id });
    }

    addNewUser(data: User) {
        return this.http.post('User/AddUser', data);
    }

    updateUser(data: User) {
        return this.http.put(`User/UpdateUser`, data);
    }

    updateUserStatus(id: string, status: ActiveStatus) {
        return this.http.put(`User/UpdateUserStatus`, { id, status });
    }

    changeLoggedInUserPassword(data: ChangePassword) {
        return this.http.put(`User/UpdateLoggedInUserPassword`, data);
    }

    updateCurrentUser(data: CurrentUser) {
        return this.http.put(`User/UpdateLoggedInUser`, data);
    }

    resetUserPassword(data: PasswordReset) {
        return this.http.put(`User/ResetUserPassword`, data);
    }

    deleteUser(id: string) {
        return this.http.delete(`User/DeleteUser?id=${id}`);
    }
}
