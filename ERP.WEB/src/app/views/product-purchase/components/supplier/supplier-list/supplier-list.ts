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
import { SupplierService } from '../../../services/supplier-service';
import { Supplier, SupplierSearchOption } from '../../../types/supplier';
import { SupplierView } from '../supplier-view/supplier-view';

type SupplierType = {
  id?: string;
  branchName: string;
  supplierName: string;
  mobile: string;
  email: string;
  contactPersonName: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-supplier-list',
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
    SupplierView
  ],
  providers: [TableService, SupplierService],
  templateUrl: './supplier-list.html',
  styleUrl: './supplier-list.scss'
})
export class SupplierList implements OnInit {
  private modalService = inject(NgbModal);
  private supplierService = inject(SupplierService);

  selectedSupplier: Supplier | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<SupplierType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<SupplierType>>;
  public tableService = inject(TableService<SupplierType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadSuppliers();
  }

  loadSuppliers(): void {
    const searchOption = new SupplierSearchOption('SupplierName', 'asc');

    this.supplierService.getSuppliers(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const suppliers: SupplierType[] = response.Records.map((supplier: Supplier) => ({
          id: supplier.Id,
          branchName: supplier.BranchName,
          supplierName: supplier.SupplierName,
          mobile: supplier.Mobile,
          email: supplier.Email,
          contactPersonName: supplier.ContactPersonName,
          isActive: supplier.IsActive,
          selected: false
        }));

        this.tableService.setItems(suppliers, suppliers.length);
      },
      error: (error) => {
        console.error('Error loading suppliers:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddSupplierModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedSupplier = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditSupplierModal(content: TemplateRef<any>, supplier: SupplierType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (supplier.id) {
      this.supplierService.getSupplierById(supplier.id).subscribe({
        next: (response) => {
          console.log('Supplier details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedSupplier = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Supplier details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onSupplierSaved(supplier: Supplier) {
    this.modalService.dismissAll();
    this.loadSuppliers(); // Reload the list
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
