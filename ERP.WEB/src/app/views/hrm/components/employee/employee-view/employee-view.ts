import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { PageTitle } from '@app/components/page-title';
import { UiCard } from '@app/components/ui-card';
import { EmployeeService } from '../../../services/employee-service';
import { Employee } from '../../../types/employee';
import { BranchService } from '../../../../company/services/branch-service';
import { BranchSearchOption, Branch } from '../../../../company/types/branch';
import { DepartmentService } from '../../../services/department-service';
import { Department, DepartmentSearchOption } from '../../../types/department';
import { DesignationService } from '../../../services/designation-service';
import { Designation, DesignationSearchOption } from '../../../types/designation';

@Component({
  selector: 'app-employee-view',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NgIcon,
    PageTitle,
    UiCard
  ],
  templateUrl: './employee-view.html',
  styleUrl: './employee-view.scss'
})
export class EmployeeView implements OnInit {
  private employeeService = inject(EmployeeService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private branchService = inject(BranchService);
  private departmentService = inject(DepartmentService);
  private designationService = inject(DesignationService);

  currentStep = 0;
  employee: Employee = new Employee();
  isEditMode: boolean = false;
  employeeId: string | null = null;
  TransactionHeadId: string | null = null;

  // Flag for "Same as present address" checkbox
  sameAsPresentAddress: boolean = false;
  branches: Branch[] = [];
  departments: Department[] = [];
  designations: Designation[] = [];

  // Wizard steps configuration
  wizardSteps = [
    {
      title: 'Basic Information',
      subtitle: 'Personal details',
      icon: 'tablerUser'
    },
    {
      title: 'Contact & Address',
      subtitle: 'Contact details and address',
      icon: 'tablerMapPin'
    },
    {
      title: 'Employment Details',
      subtitle: 'Job & salary information',
      icon: 'tablerBriefcase'
    },
    {
      title: 'Bank & Documents',
      subtitle: 'Bank details & documents',
      icon: 'tablerFileText'
    },
    {
      title: 'Family Information',
      subtitle: 'Family & emergency contacts',
      icon: 'tablerHeart'
    }
  ];

  ngOnInit(): void {
    this.loadBranches();
    this.loadDepartments();
    this.loadDesignations();
    // Check if we're in edit mode by looking at the route
    this.route.paramMap.subscribe(params => {
      this.employeeId = params.get('id');

      if (this.employeeId && this.employeeId !== 'add' && this.employeeId !== 'new') {
        // Check if the URL ends with 'edit'
        const urlSegments = this.router.url.split('/');
        const lastSegment = urlSegments[urlSegments.length - 1];

        this.isEditMode = lastSegment === 'edit';

        this.loadEmployee(this.employeeId);
      } else {
        this.isEditMode = false;
        this.employee = new Employee();
      }
    });
  }

 loadEmployee(id: string): void {
  this.employeeService.getEmployeeById(id).subscribe({
    next: (response) => {
      console.log('Employee loaded:', response);
      if (response && response.Result) {
        this.employee = response.Result;
        
        // Simple fix: Split the date string to get YYYY-MM-DD
        if (this.employee.DOB) {
          this.employee.DOB = this.employee.DOB.split('T')[0];
        }
        if (this.employee.JoiningDate) {
          this.employee.JoiningDate = this.employee.JoiningDate.split('T')[0];
        }
      }
    },
    error: (error) => {
      console.error('Error loading employee:', error);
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
  loadDepartments(): void {
    const searchOption = new DepartmentSearchOption('DepartmentName', 'asc');
    this.departmentService.getDepartments(searchOption).subscribe({
      next: (response) => {
        this.departments = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading departments:', error);
      }
    });
  }
  loadDesignations(): void {
    const searchOption = new DesignationSearchOption('DesignationName', 'asc');
    this.designationService.getDesignations(searchOption).subscribe({
      next: (response) => {
        this.designations = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading designations:', error);
      }
    });
  }

  // Method to copy present address to permanent address
  onSameAsPresentAddressChange(): void {
    if (this.sameAsPresentAddress) {
      // Copy all present address fields to permanent address fields
      this.employee.PermanentAddressLocation = this.employee.PresentAddressLocation;
      this.employee.PermanentDistrict = this.employee.District;
      this.employee.PermanentThana = this.employee.Thana;
      this.employee.PermanentPO = this.employee.PO;
      this.employee.CountryName = this.employee.PresentCountryName;
      this.employee.PermanentAddress = this.employee.PresentAddress;
    } else {
      // Clear permanent address fields when unchecked
      this.employee.PermanentAddressLocation = 1;
      this.employee.PermanentDistrict = '';
      this.employee.PermanentThana = '';
      this.employee.PermanentPO = '';
      this.employee.CountryName = '';
      this.employee.PermanentAddress = '';
    }
  }

  // Optional: Method to manually sync when present address changes
  syncAddressesIfChecked(): void {
    if (this.sameAsPresentAddress) {
      this.onSameAsPresentAddressChange();
    }
  }

  saveEmployee(): void {
    if (this.employee.TransactionHeadId === '') {
      this.employee.TransactionHeadId = null as any;
    }

    if (this.isEditMode && this.employeeId && this.employeeId !== 'add' && this.employeeId !== 'new' && this.employeeId !== 'edit') {
      // Update existing employee
      this.employeeService.updateEmployee(this.employeeId, this.employee).subscribe({
        next: (response) => {
          console.log('Employee updated:', response);
          this.router.navigate(['/hrm/employee']);
        },
        error: (error) => {
          console.error('Error updating employee:', error);
        }
      });
    } else {
      // Create new employee
      this.employeeService.createEmployee(this.employee).subscribe({
        next: (response) => {
          console.log('Employee created:', response);
          this.router.navigate(['/hrm/employee']);
        },
        error: (error) => {
          console.error('Error creating employee:', error);
        }
      });
    }
  }

  cancel(): void {
    this.router.navigate(['/hrm/employee']);
  }

  nextStep(): void {
    if (this.currentStep < this.wizardSteps.length - 1) {
      this.currentStep++;
    }
  }

  previousStep(): void {
    if (this.currentStep > 0) {
      this.currentStep--;
    }
  }

  goToStep(index: number): void {
    // Only allow going to steps that are completed or current
    if (index <= this.currentStep) {
      this.currentStep = index;
    }
  }

  isStepValid(): boolean {
    // Add validation logic here based on current step
    switch (this.currentStep) {
      case 0: // Basic Information
        return !!this.employee.EmployeeId && !!this.employee.EmployeeName && !!this.employee.BranchId && !!this.employee.JoiningDate && !!this.employee.DOB;
      case 1: // Contact & Address
        return !!this.employee.PhoneNumber && !!this.employee.PresentAddress;
      case 2: // Employment Details
        return !!this.employee.DepartmentId && !!this.employee.DesignationId && !!this.employee.BasicSalary;
      case 3: // Bank & Documents
        return true;
      case 4: // Family Information
        return true;
      default:
        return true;
    }
  }
}