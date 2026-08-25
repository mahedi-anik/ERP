import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Customer, CustomerSearchOption } from '../types/customer';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {
  constructor(
    private apiService: ApiService
  ) { }

  getCustomers(searchOption: CustomerSearchOption): Observable<QueryRecordsResponse<Customer>> {
    return this.apiService.get<QueryRecordsResponse<Customer>>('Customer/GetCustomers', searchOption);
  }

  getCustomerById(id: string): Observable<QueryRecordResponse<Customer>> {
    return this.apiService.get<QueryRecordResponse<Customer>>(`Customer/GetCustomer`, { Id: id });
  }
  createCustomer(data: any): Observable<QueryRecordResponse<Customer>> {
    return this.apiService.post<QueryRecordResponse<Customer>>(`Customer/CreateCustomer/`, data);
  }

  updateCustomer(id: string, data: any): Observable<QueryRecordResponse<Customer>> {
    return this.apiService.put<QueryRecordResponse<Customer>>(`Customer/UpdateCustomer/`, data);
  }

}