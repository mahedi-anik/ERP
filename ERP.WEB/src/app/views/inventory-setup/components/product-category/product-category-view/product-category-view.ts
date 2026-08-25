import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ProductCategory } from '../../../types/product-category';
import { ProductCategoryService } from '../../../services/product-category-service';

@Component({
  selector: 'app-product-category-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './product-category-view.html',
  styleUrl: './product-category-view.scss'
})
export class ProductCategoryView implements OnInit, OnChanges {
  @ViewChild('productCategoryFormRef') productCategoryFormRef!: NgForm;

  @Input() productCategory: ProductCategory | null = null;
  @Input() isEditMode: boolean = false;
  @Output() productCategorySaved = new EventEmitter<ProductCategory>();
  @Output() cancel = new EventEmitter<void>();

  productCategoryForm: ProductCategory = new ProductCategory();

  constructor(
    private productCategoryService: ProductCategoryService
  ) { }

  ngOnInit() {
    this.initializeForm();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['productCategory'] && changes['productCategory'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.productCategory) {
      // Create a copy of the company object
      this.productCategoryForm = { ...this.productCategory };
    } else {
      this.productCategoryForm = new ProductCategory();
    }
  }

  async onSubmit() {
    if (!this.productCategoryFormRef.valid) {
      Object.keys(this.productCategoryFormRef.controls).forEach(key => {
        this.productCategoryFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const productCategoryData: any = {
      Id: this.productCategoryForm.Id,
      SequenceId: this.productCategoryForm.SequenceId,
      CategoryName: this.productCategoryForm.CategoryName,
      Description: this.productCategoryForm.Description,
      IsActive: this.productCategoryForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.productCategoryForm.Id) {
        console.error('product Category ID is missing');
        return;
      }

      this.productCategoryService.updateProductCategory(this.productCategoryForm.Id, productCategoryData).subscribe({
        next: (response) => {
          console.log('product category updated successfully:', response);
          this.productCategorySaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating product category:', error);
        }
      });
    } else {
      this.productCategoryService.createProductCategory(productCategoryData).subscribe({
        next: (response) => {
          this.productCategorySaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating product category:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}

