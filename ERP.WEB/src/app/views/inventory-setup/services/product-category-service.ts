import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { ProductCategory, ProductCategorySearchOption } from '../types/product-category';

@Injectable({
  providedIn: 'root'
})
export class ProductCategoryService {
  constructor(
    private apiService: ApiService
  ) { }

  getProductCategories(searchOption: ProductCategorySearchOption): Observable<QueryRecordsResponse<ProductCategory>> {
    return this.apiService.get<QueryRecordsResponse<ProductCategory>>('ProductCategory/GetProductCategories', searchOption);
  }

  getProductCategoryById(id: string): Observable<QueryRecordResponse<ProductCategory>> {
    return this.apiService.get<QueryRecordResponse<ProductCategory>>(`ProductCategory/GetProductCategory`, { Id: id });
  }
  createProductCategory(data: any): Observable<QueryRecordResponse<ProductCategory>> {
    return this.apiService.post<QueryRecordResponse<ProductCategory>>(`ProductCategory/CreateProductCategory/`, data);
  }

  updateProductCategory(id: string, data: any): Observable<QueryRecordResponse<ProductCategory>> {
    return this.apiService.put<QueryRecordResponse<ProductCategory>>(`ProductCategory/UpdateProductCategory/`, data);
  }

}