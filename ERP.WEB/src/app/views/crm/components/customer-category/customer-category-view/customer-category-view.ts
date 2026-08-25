import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { CustomerCategory } from '../../../types/customer-category';
import { CustomerCategoryService } from '../../../services/customer-category-service';

@Component({
  selector: 'app-customer-category-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './customer-category-view.html',
  styleUrl: './customer-category-view.scss'
})
export class CustomerCategoryView implements OnInit, OnChanges {
  @ViewChild('customerCategoryFormRef') customerCategoryFormRef!: NgForm;

  @Input() customerCategory: CustomerCategory | null = null;
  @Input() isEditMode: boolean = false;
  @Output() customerCategorySaved = new EventEmitter<CustomerCategory>();
  @Output() cancel = new EventEmitter<void>();

  customerCategoryForm: CustomerCategory = new CustomerCategory();

  constructor(
    private customerCategoryService: CustomerCategoryService
  ) { }

  ngOnInit() {
    this.initializeForm();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['customerCategory'] && changes['customerCategory'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.customerCategory) {
      // Create a copy of the company object
      this.customerCategoryForm = { ...this.customerCategory };
    } else {
      this.customerCategoryForm = new CustomerCategory();
    }
  }

  async onSubmit() {
    if (!this.customerCategoryFormRef.valid) {
      Object.keys(this.customerCategoryFormRef.controls).forEach(key => {
        this.customerCategoryFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const customerCategoryData: any = {
      Id: this.customerCategoryForm.Id,
      CategoryName: this.customerCategoryForm.CategoryName,
      Description: this.customerCategoryForm.Description,
      IsActive: this.customerCategoryForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.customerCategoryForm.Id) {
        console.error('customer Category ID is missing');
        return;
      }

      this.customerCategoryService.updateCustomerCategory(this.customerCategoryForm.Id, customerCategoryData).subscribe({
        next: (response) => {
          console.log('customer category updated successfully:', response);
          this.customerCategorySaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating customer category:', error);
        }
      });
    } else {
      this.customerCategoryService.createCustomerCategory(customerCategoryData).subscribe({
        next: (response) => {
          this.customerCategorySaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating customer category:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}

