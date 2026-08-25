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
import { ProductCategoryService } from '../../../services/product-category-service';
import { ProductCategory, ProductCategorySearchOption } from '../../../types/product-category';
import { ProductCategoryView } from '../product-category-view/product-category-view';

type ProductCategoryType = {
  id?: string;
  sequenceId: number;
  categoryName: string;
  description: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-product-category-list',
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
    ProductCategoryView
  ],
  providers: [TableService, ProductCategoryService],
  templateUrl: './product-category-list.html',
  styleUrl: './product-category-list.scss'
})
export class ProductCategoryList implements OnInit {
  private modalService = inject(NgbModal);
  private productCategoryService = inject(ProductCategoryService);

  selectedProductCategory: ProductCategory | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<ProductCategoryType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<ProductCategoryType>>;
  public tableService = inject(TableService<ProductCategoryType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadProductCategories();
  }

  loadProductCategories(): void {
    const searchOption = new ProductCategorySearchOption('CategoryName', 'asc');

    this.productCategoryService.getProductCategories(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const productCategories: ProductCategoryType[] = response.Records.map((pc: ProductCategory) => ({
          id: pc.Id,
          sequenceId: pc.SequenceId,
          categoryName: pc.CategoryName,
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
  openAddProductCategoryModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedProductCategory = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditProductCategoryModal(content: TemplateRef<any>, pc: ProductCategoryType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (pc.id) {
      this.productCategoryService.getProductCategoryById(pc.id).subscribe({
        next: (response) => {
          console.log('Product Category details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedProductCategory = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading ProductCategory details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onProductCategorySaved(pc: ProductCategory) {
    this.modalService.dismissAll();
    this.loadProductCategories(); // Reload the list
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