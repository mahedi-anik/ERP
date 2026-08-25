import { Component, OnInit, inject, QueryList, ViewChildren, TemplateRef } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { Observable } from 'rxjs';
import { TableService } from '@core/services/table.service';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { generateInitials } from '@/app/utils/string-utils';
import { currency } from '@/app/constants';
import { LucideAngularModule, LucideSearch, LucidePackage } from 'lucide-angular';
import { Customer, CustomerSearchOption } from '../../../types/customer';
import { CustomerService } from '../../../services/customer-service';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import { CustomPagination } from '@app/components/custom-pagination';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';


type CustomerType = {
  id?: string;
  categoryName: string;
  customerName: string;
  mobile: string;
  email: string;
  address: string;
  selected?: boolean;
  isActive: boolean;
}

@Component({
  selector: 'app-customer-list',
  imports: [
    PageTitle,
    FormsModule,
    RouterLink,
    NgIcon,
    LucideAngularModule,
    NgbdSortableHeader,
    AsyncPipe,
    CustomPagination
  ],
  providers: [TableService, CustomerService],
  templateUrl: './customer-list.html',
  styleUrl: './customer-list.scss'
})
export class CustomerList implements OnInit {
  private modalService = inject(NgbModal);
  private customerService = inject(CustomerService);

  selectedCustomer: Customer | null = null;
  isEditMode: boolean = false;

  selectAll = false;

  LucideSearch = LucideSearch;
  LucidePackage = LucidePackage;

  records$: Observable<CustomerType[]>;
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<CustomerType>>;
  public tableService = inject(TableService<CustomerType>);

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$;
    this.total$ = this.tableService.total$;
  }

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    const searchOption = new CustomerSearchOption('CustomerName', 'asc');

    this.customerService.getCustomers(searchOption).subscribe({
      next: (response) => {
        console.log('Customers API Response:', response);

        const customers: CustomerType[] = response.Records.map((po: Customer) => ({
          id: po.Id,
          categoryName: po.CategoryName,
          customerName: po.CustomerName,
          mobile: po.Mobile,
          address: po.Address,
          email: po.Email,
          isActive: po.IsActive,
          selected: false
        }));

        this.tableService.setItems(customers, customers.length);
      },
      error: (error) => {
        console.error('Error loading Employees:', error);
      }
    });
  }

  // Open modal for adding new purchase order
  openAddCustomerModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedCustomer = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for viewing purchase order
  openViewCustomerModal(content: TemplateRef<any>, po: CustomerType) {
    this.isEditMode = false;

    // Fetch full  details by ID
    if (po.id) {
      this.customerService.getCustomerById(po.id).subscribe({
        next: (response) => {
          console.log('Customer details response:', response);
          this.selectedCustomer = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Customer details:', error);
        }
      });
    }
  }

  // Open modal for editing existing Customer
  openEditCustomerModal(content: TemplateRef<any>, po: CustomerType) {
    this.isEditMode = true;

    // Fetch full Customer details by ID
    if (po.id) {
      this.customerService.getCustomerById(po.id).subscribe({
        next: (response) => {
          console.log('Customer details response:', response);
          this.selectedCustomer = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Customer details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onCustomerSaved(po: Customer) {
    this.modalService.dismissAll();
    this.loadCustomers(); // Reload the list
  }

  getStatusClass(status: boolean): string {
    return status ? 'bg-success-subtle text-success' : 'bg-secondary-subtle text-secondary';
  }
  getStatusText(status: boolean): string {
    return status ? 'Active' : 'Inactive';
  }

  protected readonly currency = currency;
  protected readonly generateInitials = generateInitials;
}