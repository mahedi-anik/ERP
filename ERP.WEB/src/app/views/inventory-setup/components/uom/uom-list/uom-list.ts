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
import { UomService } from '../../../services/uom-service';
import { UOM, UOMSearchOption } from '../../../types/uom';
import { UomView } from '../uom-view/uom-view';

type UOMType = {
  id?: string;
  sequenceId: number;
  measurementName: string;
  description: string;
  isActive: boolean;
  selected?: boolean;
}

@Component({
  selector: 'app-uom-list',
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
    UomView
  ],
  providers: [TableService, UomService],
  templateUrl: './uom-list.html',
  styleUrl: './uom-list.scss'
})
export class UomList implements OnInit {
  private modalService = inject(NgbModal);
  private uomService = inject(UomService);

  selectedUOM: UOM | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<UOMType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<UOMType>>;
  public tableService = inject(TableService<UOMType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadUOMs();
  }

  loadUOMs(): void {
    const searchOption = new UOMSearchOption('MeasurementName', 'asc');

    this.uomService.getUOMs(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const uoms: UOMType[] = response.Records.map((uom: UOM) => ({
          id: uom.Id,
          sequenceId: uom.SequenceId,
          measurementName: uom.MeasurementName,
          description: uom.Description,
          isActive: uom.IsActive,
          selected: false
        }));

        this.tableService.setItems(uoms, uoms.length);
      },
      error: (error) => {
        console.error('Error loading branches:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddUOMModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedUOM = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditUOMModal(content: TemplateRef<any>, uom: UOMType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (uom.id) {
      this.uomService.getUOMById(uom.id).subscribe({
        next: (response) => {
          console.log('UOM details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedUOM = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading UOM details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onUOMSaved(uom: UOM) {
    this.modalService.dismissAll();
    this.loadUOMs(); // Reload the list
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