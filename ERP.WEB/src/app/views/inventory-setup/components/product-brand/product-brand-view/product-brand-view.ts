import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ProductBrand } from '../../../types/product-brand';
import { ProductBrandService } from '../../../services/product-brand-service';

@Component({
  selector: 'app-product-brand-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './product-brand-view.html',
  styleUrl: './product-brand-view.scss'
})
export class ProductBrandView implements OnInit, OnChanges {
  @ViewChild('productBrandFormRef') productBrandFormRef!: NgForm;

  @Input() productBrand: ProductBrand | null = null;
  @Input() isEditMode: boolean = false;
  @Output() productBrandSaved = new EventEmitter<ProductBrand>();
  @Output() cancel = new EventEmitter<void>();

  productBrandForm: ProductBrand = new ProductBrand();

  constructor(
    private productBrandService: ProductBrandService
  ) { }

  ngOnInit() {
    this.initializeForm();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['productBrand'] && changes['productBrand'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.productBrand) {
      // Create a copy of the company object
      this.productBrandForm = { ...this.productBrand };
    } else {
      this.productBrandForm = new ProductBrand();
    }
  }

  async onSubmit() {
    if (!this.productBrandFormRef.valid) {
      Object.keys(this.productBrandFormRef.controls).forEach(key => {
        this.productBrandFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const productBrandData: any = {
      Id: this.productBrandForm.Id,
      SequenceId: this.productBrandForm.SequenceId,
      BrandName: this.productBrandForm.BrandName,
      Description: this.productBrandForm.Description,
      IsActive: this.productBrandForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.productBrandForm.Id) {
        console.error('product Brand ID is missing');
        return;
      }

      this.productBrandService.updateProductBrand(this.productBrandForm.Id, productBrandData).subscribe({
        next: (response) => {
          console.log('product Brand updated successfully:', response);
          this.productBrandSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating product Brand:', error);
        }
      });
    } else {
      this.productBrandService.createProductBrand(productBrandData).subscribe({
        next: (response) => {
          this.productBrandSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating product Brand:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}


