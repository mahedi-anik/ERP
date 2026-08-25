import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Warehouse, WarehouseSearchOption } from '../types/warehouse';

@Injectable({
  providedIn: 'root'
})
export class WarehouseService {
  constructor(
    private apiService: ApiService
  ) { }

  getWarehouses(searchOption: WarehouseSearchOption): Observable<QueryRecordsResponse<Warehouse>> {
    return this.apiService.get<QueryRecordsResponse<Warehouse>>('Warehouse/GetWarehouses', searchOption);
  }

  getWarehouseById(id: string): Observable<QueryRecordResponse<Warehouse>> {
    return this.apiService.get<QueryRecordResponse<Warehouse>>(`Warehouse/GetWarehouse`, { Id: id });
  }
  createWarehouse(data: any): Observable<QueryRecordResponse<Warehouse>> {
    return this.apiService.post<QueryRecordResponse<Warehouse>>(`Warehouse/CreateWarehouse/`, data);
  }

  updateWarehouse(id: string, data: any): Observable<QueryRecordResponse<Warehouse>> {
    return this.apiService.put<QueryRecordResponse<Warehouse>>(`Warehouse/UpdateWarehouse/`, data);
  }

}