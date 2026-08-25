import { Component, OnInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CustomerService } from '../../../services/customer-service';
import { Customer } from '../../../types/customer';
import { CustomerCategoryService } from '../../../services/customer-category-service';
import { CustomerCategory, CustomerCategorySearchOption } from '../../../types/customer-category';
import { BranchService } from '../../../../company/services/branch-service';
import { BranchSearchOption, Branch } from '../../../../company/types/branch';
import { PageTitle } from '@app/components/page-title';

@Component({
  selector: 'app-customer-view',
  imports: [
    CommonModule,
    FormsModule,
    PageTitle
  ],
  templateUrl: './customer-view.html',
  styleUrl: './customer-view.scss'
})
export class CustomerView implements OnInit {
  private customerService = inject(CustomerService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private branchService = inject(BranchService);
  private customerCategoryService = inject(CustomerCategoryService);

  @ViewChild('customerForm') customerForm!: NgForm;

  customer: Customer = new Customer();
  isEditMode: boolean = false;
  customerId: string | null = null;
  TransactionHeadId: string | null = null;
  formSubmitted: boolean = false;

  branches: Branch[] = [];
  categories: CustomerCategory[] = [];

  ngOnInit(): void {
    this.loadBranches();
    this.loadCustomerCategories();
    // Check if we're in edit mode by looking at the route
    this.route.paramMap.subscribe(params => {
      this.customerId = params.get('id');

      if (this.customerId && this.customerId !== 'add' && this.customerId !== 'new') {
        // Check if the URL ends with 'edit'
        const urlSegments = this.router.url.split('/');
        const lastSegment = urlSegments[urlSegments.length - 1];

        this.isEditMode = lastSegment === 'edit';

        this.loadCustomer(this.customerId);
      } else {
        this.isEditMode = false;
        this.customer = new Customer();
        // Set default values
        this.customer.IsActive = true;
      }
    });
  }

  loadCustomer(id: string): void {
    this.customerService.getCustomerById(id).subscribe({
      next: (response) => {
        console.log('Customer loaded:', response);
        if (response && response.Result) {
          this.customer = response.Result;
        }
      },
      error: (error) => {
        console.error('Error loading Customer:', error);
      }
    });
  }

  loadBranches(): void {
    const searchOption = new BranchSearchOption('BranchName', 'asc');
    this.branchService.getBranches(searchOption).subscribe({
      next: (response) => {
        this.branches = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading branches:', error);
      }
    });
  }

  loadCustomerCategories(): void {
    const searchOption = new CustomerCategorySearchOption('CategoryName', 'asc');
    this.customerCategoryService.getCustomerCategories(searchOption).subscribe({
      next: (response) => {
        this.categories = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      }
    });
  }

  saveCustomer(): void {
    this.formSubmitted = true;

    // Mark all fields as touched to trigger validation messages
    if (this.customerForm) {
      Object.keys(this.customerForm.controls).forEach(key => {
        const control = this.customerForm.controls[key];
        control.markAsTouched();
      });
    }

    // Check if form is valid
    if (this.customerForm && this.customerForm.invalid) {
      console.log('Form is invalid');
      return;
    }

    // Validate required fields manually if needed
    if (!this.customer.BranchId || !this.customer.CustomerCategoryId || !this.customer.CustomerName) {
      console.log('Required fields missing');
      return;
    }

    if (this.customer.TransactionHeadId === '') {
      this.customer.TransactionHeadId = null as any;
    }

    if (this.isEditMode && this.customerId && this.customerId !== 'add' && this.customerId !== 'new' && this.customerId !== 'edit') {
      // Update existing Customer
      this.customerService.updateCustomer(this.customerId, this.customer).subscribe({
        next: (response) => {
          console.log('Customer updated:', response);
          this.router.navigate(['/crm/customer']);
        },
        error: (error) => {
          console.error('Error updating Customer:', error);
        }
      });
    } else {
      // Create new Customer
      this.customerService.createCustomer(this.customer).subscribe({
        next: (response) => {
          console.log('Customer created:', response);
          this.router.navigate(['/crm/customer']);
        },
        error: (error) => {
          console.error('Error creating Customer:', error);
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/crm/customer']);
  }
}