import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Branch, BranchSearchOption } from '../../../../company/types/branch';
import { BranchService } from '../../../../company/services/branch-service';
import { Supplier } from '../../../types/supplier';
import { SupplierService } from '../../../services/supplier-service';


@Component({
  selector: 'app-supplier-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './supplier-view.html',
  styleUrl: './supplier-view.scss'
})
export class SupplierView implements OnInit, OnChanges {
  @ViewChild('supplierFormRef') supplierFormRef!: NgForm;

  @Input() supplier: Supplier | null = null;
  @Input() isEditMode: boolean = false;
  @Output() supplierSaved = new EventEmitter<Supplier>();
  @Output() cancel = new EventEmitter<void>();

  supplierForm: Supplier = new Supplier();
  branches: Branch[] = [];

  constructor(
    private supplierService: SupplierService,
    private branchService: BranchService
  ) { }

  ngOnInit() {
    this.initializeForm();
    this.loadActiveBranches();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['supplier'] && changes['supplier'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.supplier) {
      // Create a copy of the company object
      this.supplierForm = { ...this.supplier };
    } else {
      this.supplierForm = new Supplier();
    }
  }
  loadActiveBranches() {
    const searchOption = new BranchSearchOption('BranchName', 'asc');
    this.branchService.getBranches(searchOption).subscribe({
      next: (response) => {
        this.branches = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading branches', err)
    });
  }
  onBranchChange() {
    const selected = this.branches.find(c => c.Id === this.supplierForm.BranchId);
    if (selected) {
      this.supplierForm.BranchName = selected.BranchName;
    }
  }

  async onSubmit() {
    if (!this.supplierFormRef.valid) {
      Object.keys(this.supplierFormRef.controls).forEach(key => {
        this.supplierFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const supplierData: any = {
      Id: this.supplierForm.Id,
      BranchId: this.supplierForm.BranchId,
      SupplierName: this.supplierForm.SupplierName,
      Mobile: this.supplierForm.Mobile,
      Email: this.supplierForm.Email,
      ContactPersonName: this.supplierForm.ContactPersonName,
      ContactPersonMobile: this.supplierForm.ContactPersonMobile,
      Address: this.supplierForm.Address,
      IsActive: this.supplierForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.supplierForm.Id) {
        console.error('supplier ID is missing');
        return;
      }

      this.supplierService.updateSupplier(this.supplierForm.Id, supplierData).subscribe({
        next: (response) => {
          console.log('supplier updated successfully:', response);
          this.supplierSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating supplier:', error);
        }
      });
    } else {
      this.supplierService.createSupplier(supplierData).subscribe({
        next: (response) => {
          this.supplierSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating supplier:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}
