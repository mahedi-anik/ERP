import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Designation, DesignationSearchOption } from '../types/designation';

@Injectable({
  providedIn: 'root'
})
export class DesignationService {
  constructor(
    private apiService: ApiService
  ) { }

  getDesignations(searchOption: DesignationSearchOption): Observable<QueryRecordsResponse<Designation>> {
    return this.apiService.get<QueryRecordsResponse<Designation>>('Designation/GetDesignations', searchOption);
  }

  getDesignationById(id: string): Observable<QueryRecordResponse<Designation>> {
    return this.apiService.get<QueryRecordResponse<Designation>>(`Designation/GetDesignation`, { Id: id });
  }

  getDesignationsByDepartment(departmentId: string) {
    return this.apiService.get<QueryRecordResponse<Designation>>(`Designation/GetDesignationsByDepartment?DepartmentId=${departmentId}`);
  }

  createDesignation(data: any): Observable<QueryRecordResponse<Designation>> {
    return this.apiService.post<QueryRecordResponse<Designation>>(`Designation/CreateDesignation/`, data);
  }

  updateDesignation(id: string, data: any): Observable<QueryRecordResponse<Designation>> {
    return this.apiService.put<QueryRecordResponse<Designation>>(`Designation/UpdateDesignation/`, data);
  }

}