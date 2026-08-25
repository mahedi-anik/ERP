import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Company, CompanySearchOption } from '../types/company';

@Injectable({
  providedIn: 'root'
})
export class CompanyService {
  constructor(
    private apiService: ApiService
  ) { }

  getCompanies(searchOption: CompanySearchOption): Observable<QueryRecordsResponse<Company>> {
    return this.apiService.get<QueryRecordsResponse<Company>>('Company/GetCompanies', searchOption);
  }

  getCompanyById(id: string): Observable<QueryRecordResponse<Company>> {
    return this.apiService.get<QueryRecordResponse<Company>>(`Company/GetCompany`, { Id: id });
  }

  updateCompany(id: string, data: any): Observable<QueryRecordResponse<Company>> {
    return this.apiService.put<QueryRecordResponse<Company>>(`Company/UpdateCompany/`, data);
  }

}