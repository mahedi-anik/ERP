import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Department, DepartmentSearchOption } from '../../../types/department';
import { DepartmentService } from '../../../services/department-service';
import { Designation } from '../../../types/designation';
import { DesignationService } from '../../../services/designation-service';


@Component({
  selector: 'app-designation-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './designation-view.html',
  styleUrl: './designation-view.scss'
})
export class DesignationView implements OnInit, OnChanges {
  @ViewChild('designationFormRef') designationFormRef!: NgForm;

  @Input() designation: Designation | null = null;
  @Input() isEditMode: boolean = false;
  @Output() designationSaved = new EventEmitter<Designation>();
  @Output() cancel = new EventEmitter<void>();

  designationForm: Designation = new Designation();
  departments: Department[] = [];

  constructor(
    private departmentService: DepartmentService,
    private designationService: DesignationService
  ) { }

  ngOnInit() {
    this.initializeForm();
    this.loadActiveDepartments();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['designation'] && changes['designation'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.designation) {
      // Create a copy of the  object
      this.designationForm = { ...this.designation };
    } else {
      this.designationForm = new Designation();
    }
  }
  loadActiveDepartments() {
    const searchOption = new DepartmentSearchOption('DepartmentName', 'asc');
    this.departmentService.getDepartments(searchOption).subscribe({
      next: (response) => {
        // Filter the results to only include active departments
        this.departments = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading departments', err)
    });
  }
  // Helper to sync  when  selected
  onDepartmentChange() {
    const selected = this.departments.find(c => c.Id === this.designationForm.DepartmentId);
    if (selected) {
      this.designationForm.DepartmentName = selected.DepartmentName;
    }
  }

  async onSubmit() {
    if (!this.designationFormRef.valid) {
      Object.keys(this.designationFormRef.controls).forEach(key => {
        this.designationFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const designationData: any = {
      Id: this.designationForm.Id,
      DepartmentId: this.designationForm.DepartmentId,
      DesignationName: this.designationForm.DesignationName,
      Remarks: this.designationForm.Remarks,
      IsActive: this.designationForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.designationForm.Id) {
        console.error('Designation ID is missing');
        return;
      }

      this.designationService.updateDesignation(this.designationForm.Id, designationData).subscribe({
        next: (response) => {
          console.log('Designation updated successfully:', response);
          this.designationSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating Designation:', error);
        }
      });
    } else {
      this.designationService.createDesignation(designationData).subscribe({
        next: (response) => {
          this.designationSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating Designation:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}

