import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { CustomerCategory, CustomerCategorySearchOption } from '../types/customer-category';

@Injectable({
  providedIn: 'root'
})
export class CustomerCategoryService {
  constructor(
    private apiService: ApiService
  ) { }

  getCustomerCategories(searchOption: CustomerCategorySearchOption): Observable<QueryRecordsResponse<CustomerCategory>> {
    return this.apiService.get<QueryRecordsResponse<CustomerCategory>>('CustomerCategory/GetCustomerCategories', searchOption);
  }

  getCustomerCategoryById(id: string): Observable<QueryRecordResponse<CustomerCategory>> {
    return this.apiService.get<QueryRecordResponse<CustomerCategory>>(`CustomerCategory/GetCustomerCategory`, { Id: id });
  }
  createCustomerCategory(data: any): Observable<QueryRecordResponse<CustomerCategory>> {
    return this.apiService.post<QueryRecordResponse<CustomerCategory>>(`CustomerCategory/CreateCustomerCategory/`, data);
  }

  updateCustomerCategory(id: string, data: any): Observable<QueryRecordResponse<CustomerCategory>> {
    return this.apiService.put<QueryRecordResponse<CustomerCategory>>(`CustomerCategory/UpdateCustomerCategory/`, data);
  }

}