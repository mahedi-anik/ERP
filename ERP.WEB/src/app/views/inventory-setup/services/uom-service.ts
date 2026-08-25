import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { UOM, UOMSearchOption } from '../types/uom';

@Injectable({
  providedIn: 'root'
})
export class UomService {
  constructor(
    private apiService: ApiService
  ) { }

  getUOMs(searchOption: UOMSearchOption): Observable<QueryRecordsResponse<UOM>> {
    return this.apiService.get<QueryRecordsResponse<UOM>>('UOM/GetUOMs', searchOption);
  }

  getUOMById(id: string): Observable<QueryRecordResponse<UOM>> {
    return this.apiService.get<QueryRecordResponse<UOM>>(`UOM/GetUOM`, { Id: id });
  }
  createUOM(data: any): Observable<QueryRecordResponse<UOM>> {
    return this.apiService.post<QueryRecordResponse<UOM>>(`UOM/CreateUOM/`, data);
  }

  updateUOM(id: string, data: any): Observable<QueryRecordResponse<UOM>> {
    return this.apiService.put<QueryRecordResponse<UOM>>(`UOM/UpdateUOM/`, data);
  }

}