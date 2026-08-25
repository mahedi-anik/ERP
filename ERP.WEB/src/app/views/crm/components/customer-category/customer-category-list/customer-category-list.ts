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
import { CustomerCategoryService } from '../../../services/customer-category-service';
import { CustomerCategory, CustomerCategorySearchOption } from '../../../types/customer-category';
import { CustomerCategoryView } from '../customer-category-view/customer-category-view';

type CustomerCategoryType = {
  id?: string;
  categoryName: string;
  description: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-customer-category-list',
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
    CustomerCategoryView
  ],
  providers: [TableService, CustomerCategoryService],
  templateUrl: './customer-category-list.html',
  styleUrl: './customer-category-list.scss'
})
export class CustomerCategoryList implements OnInit {
  private modalService = inject(NgbModal);
  private customerCategoryService = inject(CustomerCategoryService);

  selectedCustomerCategory: CustomerCategory | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<CustomerCategoryType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<CustomerCategoryType>>;
  public tableService = inject(TableService<CustomerCategoryType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadCustomerCategories();
  }

  loadCustomerCategories(): void {
    const searchOption = new CustomerCategorySearchOption('CategoryName', 'asc');

    this.customerCategoryService.getCustomerCategories(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const customerCategories: CustomerCategoryType[] = response.Records.map((pc: CustomerCategory) => ({
          id: pc.Id,
          categoryName: pc.CategoryName,
          description: pc.Description,
          isActive: pc.IsActive,
          selected: false
        }));

        this.tableService.setItems(customerCategories, customerCategories.length);
      },
      error: (error) => {
        console.error('Error loading  categories:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddCustomerCategoryModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedCustomerCategory = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditCustomerCategoryModal(content: TemplateRef<any>, pc: CustomerCategoryType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (pc.id) {
      this.customerCategoryService.getCustomerCategoryById(pc.id).subscribe({
        next: (response) => {
          console.log('Customer Category details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedCustomerCategory = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Customer Category details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onCustomerCategorySaved(pc: CustomerCategory) {
    this.modalService.dismissAll();
    this.loadCustomerCategories(); // Reload the list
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