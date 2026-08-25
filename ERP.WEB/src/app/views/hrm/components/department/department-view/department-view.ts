import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Department } from '../../../types/department';
import { DepartmentService } from '../../../services/department-service';

@Component({
  selector: 'app-department-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './department-view.html',
  styleUrl: './department-view.scss'
})
export class DepartmentView implements OnInit, OnChanges {
  @ViewChild('departmentFormRef') departmentFormRef!: NgForm;

  @Input() department: Department | null = null;
  @Input() isEditMode: boolean = false;
  @Output() departmentSaved = new EventEmitter<Department>();
  @Output() cancel = new EventEmitter<void>();

  departmentForm: Department = new Department();

  constructor(
    private departmentService: DepartmentService
  ) { }

  ngOnInit() {
    this.initializeForm();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['department'] && changes['department'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.department) {
      // Create a copy of the company object
      this.departmentForm = { ...this.department };
    } else {
      this.departmentForm = new Department();
    }
  }

  async onSubmit() {
    if (!this.departmentFormRef.valid) {
      Object.keys(this.departmentFormRef.controls).forEach(key => {
        this.departmentFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const departmentData: any = {
      Id: this.departmentForm.Id,
      DepartmentName: this.departmentForm.DepartmentName,
      Remarks: this.departmentForm.Remarks,
      IsActive: this.departmentForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.departmentForm.Id) {
        console.error('Department ID is missing');
        return;
      }

      this.departmentService.updateDepartment(this.departmentForm.Id, departmentData).subscribe({
        next: (response) => {
          console.log('Department updated successfully:', response);
          this.departmentSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating department:', error);
        }
      });
    } else {
      this.departmentService.createDepartment(departmentData).subscribe({
        next: (response) => {
          this.departmentSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating department:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}



