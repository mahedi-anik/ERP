import { Component, OnInit, inject, QueryList, ViewChildren, TemplateRef } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { Observable } from 'rxjs';
import { TableService } from '@core/services/table.service';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { generateInitials } from '@/app/utils/string-utils';
import { currency } from '@/app/constants';
import { LucideAngularModule, LucideSearch, LucidePackage } from 'lucide-angular';
import { Employee, EmployeeSearchOption } from '../../../types/employee';
import { EmployeeService } from '../../../services/employee-service';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { AsyncPipe, DatePipe, DecimalPipe } from '@angular/common';
import { CustomPagination } from '@app/components/custom-pagination';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

type EmployeeType = {
  id?: string;
  departmentName: string;
  designationName: string;
  employeeName: string;
  employeeId: string;
  phoneNumber: string;
  email: string;
  DOB: Date | string;
  joiningDate: Date | string;
  selected?: boolean;
  isActive: boolean;
}

@Component({
  selector: 'app-employee-list',
  imports: [
    PageTitle,
    FormsModule,
    RouterLink,
    NgIcon,
    LucideAngularModule,
    NgbdSortableHeader,
    AsyncPipe,
    CustomPagination,
    DatePipe
  ],
  providers: [TableService, EmployeeService],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.scss'
})
export class EmployeeList implements OnInit {
  private modalService = inject(NgbModal);
  private employeeService = inject(EmployeeService);

  selectedEmployee: Employee | null = null;
  isEditMode: boolean = false;

  selectAll = false;

  LucideSearch = LucideSearch;
  LucidePackage = LucidePackage;

  records$: Observable<EmployeeType[]>;
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<EmployeeType>>;
  public tableService = inject(TableService<EmployeeType>);

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$;
    this.total$ = this.tableService.total$;
  }

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    const searchOption = new EmployeeSearchOption('EmployeeName', 'asc');

    this.employeeService.getEmployees(searchOption).subscribe({
      next: (response) => {
        console.log('Employees API Response:', response);

        const employees: EmployeeType[] = response.Records.map((po: Employee) => ({
          id: po.Id,
          departmentName: po.DepartmentName,
          designationName: po.DesignationName,
          employeeName: po.EmployeeName,
          employeeId: po.EmployeeId,
          phoneNumber: po.PhoneNumber,
          email: po.Email,
          DOB: po.DOB,
          joiningDate: po.JoiningDate,
          isActive: po.IsActive,
          selected: false
        }));

        this.tableService.setItems(employees, employees.length);
      },
      error: (error) => {
        console.error('Error loading Employees:', error);
      }
    });
  }

  // Open modal for adding new purchase order
  openAddEmployeeModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedEmployee = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for viewing purchase order
  openViewEmployeeModal(content: TemplateRef<any>, po: EmployeeType) {
    this.isEditMode = false;

    // Fetch full Employee details by ID
    if (po.id) {
      this.employeeService.getEmployeeById(po.id).subscribe({
        next: (response) => {
          console.log('Employee details response:', response);
          this.selectedEmployee = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Employee details:', error);
        }
      });
    }
  }

  // Open modal for editing existing Employee
  openEditEmployeeModal(content: TemplateRef<any>, po: EmployeeType) {
    this.isEditMode = true;

    // Fetch full Employee details by ID
    if (po.id) {
      this.employeeService.getEmployeeById(po.id).subscribe({
        next: (response) => {
          console.log('Employee details response:', response);
          this.selectedEmployee = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Employee details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onEmployeeSaved(po: Employee) {
    this.modalService.dismissAll();
    this.loadEmployees(); // Reload the list
  }

  getStatusClass(status: boolean): string {
    return status ? 'bg-success-subtle text-success' : 'bg-secondary-subtle text-secondary';
  }
  getStatusText(status: boolean): string {
    return status ? 'Active' : 'Inactive';
  }

  protected readonly currency = currency;
  protected readonly generateInitials = generateInitials;
}