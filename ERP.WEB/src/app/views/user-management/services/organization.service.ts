import { Injectable } from '@angular/core';
import { ApiService } from 'src/app/core/services/api.service';
import { Organization, OrganizationSearchOption } from '../types/organization';
import { QueryRecordsResponse } from '../../../shared/models/query-response';
import { ActiveStatus } from '../../../shared/enums';

@Injectable({
    providedIn: 'root'
})
export class OrganizationService {
    constructor(
        private http: ApiService) {

    }

    getOrganizations(searchOption: OrganizationSearchOption) {
        return this.http.get<QueryRecordsResponse<Organization>>('Organization/GetOrganizations', searchOption);
    }

    getOrganization(id: string) {
        return this.http.get<any>(`Organization/GetOrganization`, { Id: id });
    }

    addNewOrganization(data: any) {
        return this.http.post('Organization/AddOrganization', data);
    }

    updateOrganization(data: Organization) {
        return this.http.put(`Organization/UpdateOrganization`, data);
    }

    updateOrganizationStatus(id: string, status: ActiveStatus) {
        return this.http.put(`Organization/UpdateOrganizationStatus`, { id, status });
    }

    deleteOrganization(id: string) {
        return this.http.delete(`Organization/DeleteOrganization?id=${id}`);
    }
}
