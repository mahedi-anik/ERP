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
import { ProductBrandService } from '../../../services/product-brand-service';
import { ProductBrand, ProductBrandSearchOption } from '../../../types/product-brand';
import { ProductBrandView } from '../product-brand-view/product-brand-view';

type ProductBrandType = {
  id?: string;
  sequenceId: number;
  brandName: string;
  description: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-product-brand-list',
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
    ProductBrandView
  ],
  providers: [TableService, ProductBrandService],
  templateUrl: './product-brand-list.html',
  styleUrl: './product-brand-list.scss'
})
export class ProductBrandList implements OnInit {
  private modalService = inject(NgbModal);
  private productBrandService = inject(ProductBrandService);

  selectedProductBrand: ProductBrand | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<ProductBrandType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<ProductBrandType>>;
  public tableService = inject(TableService<ProductBrandType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadProductBrands();
  }

  loadProductBrands(): void {
    const searchOption = new ProductBrandSearchOption('BrandName', 'asc');

    this.productBrandService.getProductBrands(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const productCategories: ProductBrandType[] = response.Records.map((pc: ProductBrand) => ({
          id: pc.Id,
          sequenceId: pc.SequenceId,
          brandName: pc.BrandName,
          description: pc.Description,
          isActive: pc.IsActive,
          selected: false
        }));

        this.tableService.setItems(productCategories, productCategories.length);
      },
      error: (error) => {
        console.error('Error loading product categories:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddProductBrandModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedProductBrand = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditProductBrandModal(content: TemplateRef<any>, pc: ProductBrandType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (pc.id) {
      this.productBrandService.getProductBrandById(pc.id).subscribe({
        next: (response) => {
          console.log('Product Brand details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedProductBrand = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading ProductBrand details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onProductBrandSaved(pc: ProductBrand) {
    this.modalService.dismissAll();
    this.loadProductBrands(); // Reload the list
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
