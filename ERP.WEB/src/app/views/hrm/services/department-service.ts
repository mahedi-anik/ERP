import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Department, DepartmentSearchOption } from '../types/department';

@Injectable({
  providedIn: 'root'
})
export class DepartmentService {
  constructor(
    private apiService: ApiService
  ) { }

  getDepartments(searchOption: DepartmentSearchOption): Observable<QueryRecordsResponse<Department>> {
    return this.apiService.get<QueryRecordsResponse<Department>>('Department/GetDepartments', searchOption);
  }

  getDepartmentById(id: string): Observable<QueryRecordResponse<Department>> {
    return this.apiService.get<QueryRecordResponse<Department>>(`Department/GetDepartment`, { Id: id });
  }
  createDepartment(data: any): Observable<QueryRecordResponse<Department>> {
    return this.apiService.post<QueryRecordResponse<Department>>(`Department/CreateDepartment/`, data);
  }

  updateDepartment(id: string, data: any): Observable<QueryRecordResponse<Department>> {
    return this.apiService.put<QueryRecordResponse<Department>>(`Department/UpdateDepartment/`, data);
  }

}