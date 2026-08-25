import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { SalesOrder, SalesOrderSearchOption } from '../types/sales-order';

@Injectable({
  providedIn: 'root'
})
export class SalesOrderService {
  constructor(
    private apiService: ApiService
  ) { }

  getSalesOrders(searchOption: SalesOrderSearchOption): Observable<QueryRecordsResponse<SalesOrder>> {
    return this.apiService.get<QueryRecordsResponse<SalesOrder>>('SalesOrder/GetSalesOrders', searchOption);
  }

  getSalesOrderById(id: string): Observable<QueryRecordResponse<SalesOrder>> {
    return this.apiService.get<QueryRecordResponse<SalesOrder>>(`SalesOrder/GetSalesOrder`, { Id: id });
  }
  createSalesOrder(data: any): Observable<QueryRecordResponse<SalesOrder>> {
    return this.apiService.post<QueryRecordResponse<SalesOrder>>(`SalesOrder/CreateSalesOrder/`, data);
  }

  updateSalesOrder(id: string, data: any): Observable<QueryRecordResponse<SalesOrder>> {
    return this.apiService.put<QueryRecordResponse<SalesOrder>>(`SalesOrder/UpdateSalesOrder/`, data);
  }
  getStockAvailability(productId: string, branchId: string) {
    return this.apiService.get<QueryRecordResponse<SalesOrder>>(`SalesOrder/GetStockAvailability?ProductId=${productId}&BranchId=${branchId}`);
  }
  getLowStockProducts(branchId: string, threshold: 10) {
    return this.apiService.get<QueryRecordResponse<SalesOrder>>(`SalesOrder/GetLowStockProducts?BranchId=${branchId}&Threshold=${threshold}`);
  }
  getAllStocksByBranch(branchId: string) {
    return this.apiService.get<QueryRecordResponse<SalesOrder>>(`SalesOrder/GetAllStocksByBranch?BranchId=${branchId}`);
  }


}