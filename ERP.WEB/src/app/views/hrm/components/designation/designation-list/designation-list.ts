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
import { DesignationService } from '../../../services/designation-service';
import { Designation, DesignationSearchOption } from '../../../types/designation';
import { DesignationView } from '../designation-view/designation-view';

type DesignationType = {
  id?: string;
  departmentName: string;
  designationName: string;
  remarks: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-designation-list',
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
    DesignationView
  ],
  providers: [TableService, DesignationService],
  templateUrl: './designation-list.html',
  styleUrl: './designation-list.scss'
})
export class DesignationList implements OnInit {
  private modalService = inject(NgbModal);
  private designationService = inject(DesignationService);

  selectedDesignation: Designation | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<DesignationType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<DesignationType>>;
  public tableService = inject(TableService<DesignationType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadDesignations();
  }

  loadDesignations(): void {
    const searchOption = new DesignationSearchOption('DesignationName', 'asc');

    this.designationService.getDesignations(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const designations: DesignationType[] = response.Records.map((pc: Designation) => ({
          id: pc.Id,
          designationName: pc.DesignationName,
          departmentName: pc.DepartmentName,
          remarks: pc.Remarks,
          isActive: pc.IsActive,
          selected: false
        }));

        this.tableService.setItems(designations, designations.length);
      },
      error: (error) => {
        console.error('Error loading Designations:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddDesignationModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedDesignation = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditDesignationModal(content: TemplateRef<any>, pc: DesignationType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (pc.id) {
      this.designationService.getDesignationById(pc.id).subscribe({
        next: (response) => {
          console.log('Designation details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedDesignation = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading Designations details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onDesignationSaved(pc: Designation) {
    this.modalService.dismissAll();
    this.loadDesignations(); // Reload the list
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


