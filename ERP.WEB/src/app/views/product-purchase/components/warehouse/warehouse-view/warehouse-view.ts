import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Branch, BranchSearchOption } from '../../../../company/types/branch';
import { BranchService } from '../../../../company/services/branch-service';
import { Warehouse } from '../../../types/warehouse';
import { WarehouseService } from '../../../services/warehouse-service';

@Component({
  selector: 'app-warehouse-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './warehouse-view.html',
  styleUrl: './warehouse-view.scss'
})
export class WarehouseView implements OnInit, OnChanges {
  @ViewChild('warehouseFormRef') warehouseFormRef!: NgForm;

  @Input() warehouse: Warehouse | null = null;
  @Input() isEditMode: boolean = false;
  @Output() warehouseSaved = new EventEmitter<Warehouse>();
  @Output() cancel = new EventEmitter<void>();

  warehouseForm: Warehouse = new Warehouse();
  branches: Branch[] = [];

  constructor(
    private warehouseService: WarehouseService,
    private branchService: BranchService
  ) { }

  ngOnInit() {
    this.initializeForm();
    this.loadActiveBranches();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['warehouse'] && changes['warehouse'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.warehouse) {
      // Create a copy of the company object
      this.warehouseForm = { ...this.warehouse };
    } else {
      this.warehouseForm = new Warehouse();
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
    const selected = this.branches.find(c => c.Id === this.warehouseForm.BranchId);
    if (selected) {
      this.warehouseForm.BranchName = selected.BranchName;
    }
  }

  async onSubmit() {
    if (!this.warehouseFormRef.valid) {
      Object.keys(this.warehouseFormRef.controls).forEach(key => {
        this.warehouseFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const warehouseData: any = {
      Id: this.warehouseForm.Id,
      BranchId: this.warehouseForm.BranchId,
      WarehouseName: this.warehouseForm.WarehouseName,
      ManagerName: this.warehouseForm.ManagerName,
      Location: this.warehouseForm.Location,
      ContactNumber: this.warehouseForm.ContactNumber,
      IsActive: this.warehouseForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.warehouseForm.Id) {
        console.error('warehouse ID is missing');
        return;
      }

      this.warehouseService.updateWarehouse(this.warehouseForm.Id, warehouseData).subscribe({
        next: (response) => {
          console.log('Branch updated successfully:', response);
          this.warehouseSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating warehouse:', error);
        }
      });
    } else {
      this.warehouseService.createWarehouse(warehouseData).subscribe({
        next: (response) => {
          this.warehouseSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating warehouse:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}
