import { Injectable } from '@angular/core';
import { ApiService } from 'src/app/core/services/api.service';
import { Role, RoleSearchOption } from '../types/role';
import { QueryRecordsResponse } from '@core/models/query-response';

@Injectable({
  providedIn: 'root'
})
export class RoleService {
  constructor(
      private http: ApiService
  ) {

  }

  getRoles(searchOption: RoleSearchOption) {
    return this.http.get<QueryRecordsResponse<Role>>('Role/GetRoles', searchOption);
  }

  getRole(id: string) {
    return this.http.get<any>(`Role/GetRole`, { id });
  }

  addNewRole(data: any) {
    return this.http.post('Role/AddRole', data);
  }

  updateRole(data: Role) {
    return this.http.put(`Role/UpdateRole`, data);
  }

  deleteRole(id: string) {
      return this.http.delete(`Role/DeleteRole?id=${ id }`);
  }
}
