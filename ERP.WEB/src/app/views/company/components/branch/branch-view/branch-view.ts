import { Component, Input, Output, EventEmitter, OnInit, ViewChild, OnChanges, SimpleChanges } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Company, CompanySearchOption } from '../../../types/company';
import { CompanyService } from '../../../services/company-service';
import { Branch } from '../../../types/branch';
import { BranchService } from '../../../services/branch-service';

@Component({
  selector: 'app-branch-view',
  imports: [FormsModule, CommonModule],
  templateUrl: './branch-view.html',
  styleUrl: './branch-view.scss'
})
export class BranchView implements OnInit, OnChanges {
  @ViewChild('branchFormRef') branchFormRef!: NgForm;

  @Input() branch: Branch | null = null;
  @Input() isEditMode: boolean = false;
  @Output() branchSaved = new EventEmitter<Branch>();
  @Output() cancel = new EventEmitter<void>();

  branchForm: Branch = new Branch();
  companies: Company[] = [];

  constructor(
    private companyService: CompanyService,
    private branchService: BranchService
  ) { }

  ngOnInit() {
    this.initializeForm();
    this.loadActiveCompanies();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes['branch'] && changes['branch'].currentValue) {
      this.initializeForm();
    }
  }

  initializeForm() {
    if (this.branch) {
      // Create a copy of the company object
      this.branchForm = { ...this.branch };
    } else {
      this.branchForm = new Branch();
    }
  }
  loadActiveCompanies() {
    const searchOption = new CompanySearchOption('CompanyName', 'asc');
    this.companyService.getCompanies(searchOption).subscribe({
      next: (response) => {
        // Filter the results to only include active companies
        this.companies = response.Records.filter(c => c.IsActive === true);
      },
      error: (err) => console.error('Error loading companies', err)
    });
  }
  // Helper to sync CompanyName when CompanyId is selected
  onCompanyChange() {
    const selected = this.companies.find(c => c.Id === this.branchForm.CompanyId);
    if (selected) {
      this.branchForm.CompanyName = selected.CompanyName;
    }
  }

  async onSubmit() {
    if (!this.branchFormRef.valid) {
      Object.keys(this.branchFormRef.controls).forEach(key => {
        this.branchFormRef.controls[key].markAsTouched();
      });
      return;
    }

    // Create a copy of the form data
    const branchData: any = {
      Id: this.branchForm.Id,
      SequenceId: this.branchForm.SequenceId,
      CompanyId: this.branchForm.CompanyId,
      BranchName: this.branchForm.BranchName,
      Address: this.branchForm.Address,
      PhoneNumber: this.branchForm.PhoneNumber,
      OptionalPhoneNumber: this.branchForm.OptionalPhoneNumber || '',
      Email: this.branchForm.Email,
      IsActive: this.branchForm.IsActive,
    };


    if (this.isEditMode) {
      if (!this.branchForm.Id) {
        console.error('Branch ID is missing');
        return;
      }

      this.branchService.updateBranch(this.branchForm.Id, branchData).subscribe({
        next: (response) => {
          console.log('Branch updated successfully:', response);
          this.branchSaved.emit(response.Result);
        },
        error: (error) => {
          console.error('Error updating Branch:', error);
        }
      });
    } else {
      this.branchService.createBranch(branchData).subscribe({
        next: (response) => {
          this.branchSaved.emit(response.Result);
        },
        error: (error) => console.error('Error creating Branch:', error)
      });
    }
  }



  onCancel() {
    this.cancel.emit();
  }

}
