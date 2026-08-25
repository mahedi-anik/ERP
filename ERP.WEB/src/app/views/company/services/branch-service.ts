import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Branch, BranchSearchOption } from '../types/branch';

@Injectable({
  providedIn: 'root'
})
export class BranchService {
  constructor(
    private apiService: ApiService
  ) { }

  getBranches(searchOption: BranchSearchOption): Observable<QueryRecordsResponse<Branch>> {
    return this.apiService.get<QueryRecordsResponse<Branch>>('Branch/GetBranches', searchOption);
  }

  getBranchById(id: string): Observable<QueryRecordResponse<Branch>> {
    return this.apiService.get<QueryRecordResponse<Branch>>(`Branch/GetBranch`, { Id: id });
  }
  createBranch(data: any): Observable<QueryRecordResponse<Branch>> {
    return this.apiService.post<QueryRecordResponse<Branch>>(`Branch/CreateBranch/`, data);
  }

  updateBranch(id: string, data: any): Observable<QueryRecordResponse<Branch>> {
    return this.apiService.put<QueryRecordResponse<Branch>>(`Branch/UpdateBranch/`, data);
  }

}