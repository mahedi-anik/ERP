import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { ApiService } from './api.service';
import { QueryRecordsResponse } from '../models/query-response';
import { User, UserSearchOption } from '../models/user';

@Injectable()
export class SidebarService {
    private sidebarSubject: BehaviorSubject<boolean> = new BehaviorSubject(false);
    sidebarState = this.sidebarSubject.asObservable();

    setSidebar = (value: boolean) => {
        this.sidebarSubject.next(value);
    };

    constructor(
        private apiService: ApiService
    ) { }

    getUsers(searchOption: UserSearchOption) {
        return this.apiService.get<QueryRecordsResponse<User>>('User/GetUsers', searchOption);
    }
}
