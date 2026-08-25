import { Injectable } from '@angular/core';
import { ApiService } from 'src/app/core/services/api.service';
import { Organization, OrganizationSearchOption } from '../types/organization';
import { QueryRecordResponse, QueryRecordsResponse } from '../../../shared/models/query-response';
import { ActiveStatus } from '../../../shared/enums';
import { OrganizationScheduleGenerationRule, OrganizationScheduleGenerationRuleSearchOption } from '../types/organization-scheduleGeneration-rule';

@Injectable({
    providedIn: 'root'
})
export class OrganizationScheduleGenerationRuleService {
    constructor(private http: ApiService) { }

    getOrganizationScheduleGenerationRule(id: string) {
        return this.http.get<QueryRecordResponse<OrganizationScheduleGenerationRule>>(`OrganizationScheduleGenerationRule/GetOrganizationScheduleGenerationRule`, { Id: id });
    }

    getOrganizationScheduleGenerationRules(searchOption: OrganizationScheduleGenerationRuleSearchOption) {
        return this.http.get<QueryRecordsResponse<OrganizationScheduleGenerationRule>>('OrganizationScheduleGenerationRule/GetOrganizationScheduleGenerationRules', searchOption);
    }

    addOrganizationScheduleGenerationRule(scheduleGenerationRule: OrganizationScheduleGenerationRule) {
        return this.http.post(`OrganizationScheduleGenerationRule/AddOrganizationScheduleGenerationRule`, scheduleGenerationRule);
    }

    updateOrganizationScheduleGenerationRule(scheduleGenerationRule: OrganizationScheduleGenerationRule) {
        return this.http.put(`OrganizationScheduleGenerationRule/UpdateOrganizationScheduleGenerationRule`, scheduleGenerationRule);
    }

    deleteOrganizationScheduleGenerationRule(id: string) {
        return this.http.delete(`OrganizationScheduleGenerationRule/DeleteOrganizationScheduleGenerationRule?id=${id}`);
    }
}
