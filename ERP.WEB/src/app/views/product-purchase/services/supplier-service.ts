import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Supplier, SupplierSearchOption } from '../types/supplier';

@Injectable({
  providedIn: 'root'
})
export class SupplierService {
  constructor(
    private apiService: ApiService
  ) { }

  getSuppliers(searchOption: SupplierSearchOption): Observable<QueryRecordsResponse<Supplier>> {
    return this.apiService.get<QueryRecordsResponse<Supplier>>('Supplier/GetSuppliers', searchOption);
  }

  getSupplierById(id: string): Observable<QueryRecordResponse<Supplier>> {
    return this.apiService.get<QueryRecordResponse<Supplier>>(`Supplier/GetSupplier`, { Id: id });
  }
  createSupplier(data: any): Observable<QueryRecordResponse<Supplier>> {
    return this.apiService.post<QueryRecordResponse<Supplier>>(`Supplier/CreateSupplier/`, data);
  }

  updateSupplier(id: string, data: any): Observable<QueryRecordResponse<Supplier>> {
    return this.apiService.put<QueryRecordResponse<Supplier>>(`Supplier/UpdateSupplier/`, data);
  }

}
