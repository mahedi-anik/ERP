import { Component, inject, OnInit, QueryList, TemplateRef, ViewChildren } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { TableService } from '@core/services/table.service';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import { Observable } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { NgIcon } from '@ng-icons/core';
import { RouterLink } from '@angular/router';
import { NgbModal, NgbPaginationModule } from '@ng-bootstrap/ng-bootstrap';
import { LucideAngularModule, LucideGlobe, LucideSearch, LucideShuffle } from 'lucide-angular';
import { toTitleCase } from '@/app/utils/string-utils';
import { CustomPagination } from '@app/components/custom-pagination';
import { ProductService } from '../../../services/product-service';
import { Product, ProductSearchOption } from '../../../types/product';
import { ProductView } from '../product-view/product-view';

type ProductType = {
  id?: string;
  categoryName: string;
  productName: string;
  brandName: string;
  code: string;
  buyingPrice: number;
  sellingPrice: number;
  VAT: number;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-product-list',
  imports: [
    PageTitle,
    FormsModule,
    NgIcon,
    RouterLink,
    NgbPaginationModule,
    NgbdSortableHeader,
    LucideAngularModule,
    AsyncPipe,
    CustomPagination,
    ProductView
  ],
  providers: [TableService, ProductService],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss'
})
export class ProductList implements OnInit {
  private modalService = inject(NgbModal);
  private productService = inject(ProductService);

  selectedProduct: Product | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<ProductType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<ProductType>>;
  public tableService = inject(TableService<ProductType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    const searchOption = new ProductSearchOption('BrandName', 'asc');

    this.productService.getProducts(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const products: ProductType[] = response.Records.map((pc: Product) => ({
          id: pc.Id,
          categoryName: pc.CategoryName,
          productName: pc.ProductName,
          brandName: pc.BrandName,
          code: pc.Code,
          buyingPrice: pc.BuyingPrice,
          sellingPrice: pc.SellingPrice,
          VAT: pc.VAT,
          isActive: pc.IsActive,
          selected: false
        }));

        this.tableService.setItems(products, products.length);
      },
      error: (error) => {
        console.error('Error loading product categories:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddProductModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedProduct = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditProductModal(content: TemplateRef<any>, pc: ProductType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (pc.id) {
      this.productService.getProductById(pc.id).subscribe({
        next: (response) => {
          console.log('Product Brand details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedProduct = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Product details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onProductSaved(pc: Product) {
    this.modalService.dismissAll();
    this.loadProducts(); // Reload the list
  }

  getStatusClass(status: boolean): string {
    return status ? 'bg-success-subtle text-success' : 'bg-secondary-subtle text-secondary';
  }

  getStatusText(status: boolean): string {
    return status ? 'Active' : 'Inactive';
  }

  protected readonly toTitleCase = toTitleCase;
  protected readonly LucideShuffle = LucideShuffle;
}
