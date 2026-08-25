import { Injectable } from '@angular/core';
import { ApiService } from 'src/app/core/services/api.service';
import { QueryRecordResponse, QueryRecordsResponse } from '../../../shared/models/query-response';
import { OrganizationSetting, OrganizationSettingSearchOption } from '../types/organization-setting';

@Injectable({
    providedIn: 'root'
})
export class OrganizationSettingService {
    constructor(private http: ApiService) { }

    getOrganizationSetting(id: string) {
        return this.http.get<any>(`OrganizationSetting/GetOrganizationSetting`, { Id: id });
    }

    getOrganizationSettingByOrganizationId(organizationId: string) {
        return this.http.get<QueryRecordResponse<OrganizationSetting>>(`OrganizationSetting/GetOrganizationSettingByOrganizationId`, { organizationId });
    }

    getOrganizationSettings(searchOption: OrganizationSettingSearchOption) {
        return this.http.get<QueryRecordsResponse<OrganizationSetting>>('OrganizationSetting/GetOrganizationSettings', searchOption);
    }

    setOrganizationSetting(organizationSetting: OrganizationSetting) {
        return this.http.post(`OrganizationSetting/SetOrganizationSetting`, organizationSetting);
    }
}
