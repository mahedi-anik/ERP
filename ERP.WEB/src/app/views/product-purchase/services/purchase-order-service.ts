import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { PurchaseOrder, PurchaseOrderSearchOption } from '../types/purchase-order';

@Injectable({
  providedIn: 'root'
})
export class PurchaseOrderService {
  constructor(
    private apiService: ApiService
  ) { }

  getPurchaseOrders(searchOption: PurchaseOrderSearchOption): Observable<QueryRecordsResponse<PurchaseOrder>> {
    return this.apiService.get<QueryRecordsResponse<PurchaseOrder>>('PurchaseOrder/GetPurchaseOrders', searchOption);
  }

  getPurchaseOrderById(id: string): Observable<QueryRecordResponse<PurchaseOrder>> {
    return this.apiService.get<QueryRecordResponse<PurchaseOrder>>(`PurchaseOrder/GetPurchaseOrder`, { Id: id });
  }
  createPurchaseOrder(data: any): Observable<QueryRecordResponse<PurchaseOrder>> {
    return this.apiService.post<QueryRecordResponse<PurchaseOrder>>(`PurchaseOrder/CreatePurchaseOrder/`, data);
  }

  updatePurchaseOrder(id: string, data: any): Observable<QueryRecordResponse<PurchaseOrder>> {
    return this.apiService.put<QueryRecordResponse<PurchaseOrder>>(`PurchaseOrder/UpdatePurchaseOrder/`, data);
  }

}