import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Employee, EmployeeSearchOption } from '../types/employee';

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  constructor(
    private apiService: ApiService
  ) { }

  getEmployees(searchOption: EmployeeSearchOption): Observable<QueryRecordsResponse<Employee>> {
    return this.apiService.get<QueryRecordsResponse<Employee>>('Employee/GetEmployees', searchOption);
  }

  getEmployeeById(id: string): Observable<QueryRecordResponse<Employee>> {
    return this.apiService.get<QueryRecordResponse<Employee>>(`Employee/GetEmployee`, { Id: id });
  }
  createEmployee(data: any): Observable<QueryRecordResponse<Employee>> {
    return this.apiService.post<QueryRecordResponse<Employee>>(`Employee/CreateEmployee/`, data);
  }

  updateEmployee(id: string, data: any): Observable<QueryRecordResponse<Employee>> {
    return this.apiService.put<QueryRecordResponse<Employee>>(`Employee/UpdateEmployee/`, data);
  }

}