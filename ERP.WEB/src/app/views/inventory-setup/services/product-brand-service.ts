import { Injectable } from '@angular/core';
import { ApiService } from '@core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse, QueryRecordsResponse } from '@core/models/query-response';
import { ProductBrand, ProductBrandSearchOption } from '../types/product-brand';

@Injectable({
  providedIn: 'root'
})
export class ProductBrandService {
  constructor(
    private apiService: ApiService
  ) { }

  getProductBrands(searchOption: ProductBrandSearchOption): Observable<QueryRecordsResponse<ProductBrand>> {
    return this.apiService.get<QueryRecordsResponse<ProductBrand>>('ProductBrand/GetProductBrands', searchOption);
  }

  getProductBrandById(id: string): Observable<QueryRecordResponse<ProductBrand>> {
    return this.apiService.get<QueryRecordResponse<ProductBrand>>(`ProductBrand/GetProductBrand`, { Id: id });
  }
  createProductBrand(data: any): Observable<QueryRecordResponse<ProductBrand>> {
    return this.apiService.post<QueryRecordResponse<ProductBrand>>(`ProductBrand/CreateProductBrand/`, data);
  }

  updateProductBrand(id: string, data: any): Observable<QueryRecordResponse<ProductBrand>> {
    return this.apiService.put<QueryRecordResponse<ProductBrand>>(`ProductBrand/UpdateProductBrand/`, data);
  }

}