import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { Product, ProductSearchOption } from '../types/product';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  constructor(
    private apiService: ApiService
  ) { }

  getProducts(searchOption: ProductSearchOption): Observable<QueryRecordsResponse<Product>> {
    return this.apiService.get<QueryRecordsResponse<Product>>('Product/GetProducts', searchOption);
  }

  getProductById(id: string): Observable<QueryRecordResponse<Product>> {
    return this.apiService.get<QueryRecordResponse<Product>>(`Product/GetProduct`, { Id: id });
  }
  createProduct(data: any): Observable<QueryRecordResponse<Product>> {
    return this.apiService.post<QueryRecordResponse<Product>>(`Product/CreateProduct/`, data);
  }

  updateProduct(id: string, data: any): Observable<QueryRecordResponse<Product>> {
    return this.apiService.put<QueryRecordResponse<Product>>(`Product/UpdateProduct/`, data);
  }

}