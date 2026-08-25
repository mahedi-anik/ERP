import { Component, inject, OnInit, QueryList, TemplateRef, ViewChildren } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { TableService } from '@core/services/table.service';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import { Observable } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { NgIcon } from '@ng-icons/core';
import { RouterLink } from '@angular/router';
import { NgbModal, NgbPaginationModule } from '@ng-bootstrap/ng-bootstrap';
import { LucideAngularModule, LucideGlobe, LucideSearch, LucideShuffle } from 'lucide-angular';
import { toTitleCase } from '@/app/utils/string-utils';
import { CustomPagination } from '@app/components/custom-pagination';
import { DepartmentService } from '../../../services/department-service';
import { Department, DepartmentSearchOption } from '../../../types/department';
import { DepartmentView } from '../department-view/department-view';

type DepartmentType = {
  id?: string;
  departmentName: string;
  remarks: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-department-list',
  imports: [
    PageTitle,
    FormsModule,
    NgIcon,
    RouterLink,
    NgbPaginationModule,
    NgbdSortableHeader,
    LucideAngularModule,
    AsyncPipe,
    CustomPagination,
    DepartmentView
  ],
  providers: [TableService, DepartmentService],
  templateUrl: './department-list.html',
  styleUrl: './department-list.scss'
})
export class DepartmentList implements OnInit {
  private modalService = inject(NgbModal);
  private departmentService = inject(DepartmentService);

  selectedDepartment: Department | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<DepartmentType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<DepartmentType>>;
  public tableService = inject(TableService<DepartmentType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadDepartments();
  }

  loadDepartments(): void {
    const searchOption = new DepartmentSearchOption('DepartmentName', 'asc');

    this.departmentService.getDepartments(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const departments: DepartmentType[] = response.Records.map((pc: Department) => ({
          id: pc.Id,
          departmentName: pc.DepartmentName,
          remarks: pc.Remarks,
          isActive: pc.IsActive,
          selected: false
        }));

        this.tableService.setItems(departments, departments.length);
      },
      error: (error) => {
        console.error('Error loading departments:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddDepartmentModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedDepartment = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditDepartmentModal(content: TemplateRef<any>, pc: DepartmentType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (pc.id) {
      this.departmentService.getDepartmentById(pc.id).subscribe({
        next: (response) => {
          console.log('Department details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedDepartment = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading department details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onDepartmentSaved(pc: Department) {
    this.modalService.dismissAll();
    this.loadDepartments(); // Reload the list
  }

  getStatusClass(status: boolean): string {
    return status ? 'bg-success-subtle text-success' : 'bg-secondary-subtle text-secondary';
  }

  getStatusText(status: boolean): string {
    return status ? 'Active' : 'Inactive';
  }

  protected readonly toTitleCase = toTitleCase;
  protected readonly LucideShuffle = LucideShuffle;
}

