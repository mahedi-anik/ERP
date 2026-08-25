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
import { WarehouseService } from '../../../services/warehouse-service';
import { Warehouse, WarehouseSearchOption } from '../../../types/warehouse';
import { WarehouseView } from '../warehouse-view/warehouse-view';

type WarehouseType = {
  id?: string;
  branchName: string;
  warehouseName: string;
  location: string;
  manager: string;
  isActive: boolean;
  selected?: boolean;
}


@Component({
  selector: 'app-warehouse-list',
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
    WarehouseView
  ],
  providers: [TableService, WarehouseService],
  templateUrl: './warehouse-list.html',
  styleUrl: './warehouse-list.scss'
})
export class WarehouseList implements OnInit {
  private modalService = inject(NgbModal);
  private warehouseService = inject(WarehouseService);

  selectedWarehouse: Warehouse | null = null;
  isEditMode: boolean = false;

  LucideGlobe = LucideGlobe
  LucideSearch = LucideSearch

  selectAll = false;

  records$: Observable<WarehouseType[]>
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<WarehouseType>>;
  public tableService = inject(TableService<WarehouseType>)

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$
    this.total$ = this.tableService.total$
  }

  ngOnInit(): void {
    this.loadWarehouses();
  }

  loadWarehouses(): void {
    const searchOption = new WarehouseSearchOption('WarehouseName', 'asc');

    this.warehouseService.getWarehouses(searchOption).subscribe({
      next: (response) => {
        console.log('API Response:', response);

        const warehouses: WarehouseType[] = response.Records.map((warehouse: Warehouse) => ({
          id: warehouse.Id,
          branchName: warehouse.BranchName,
          warehouseName: warehouse.WarehouseName,
          location: warehouse.Location,
          manager: warehouse.ManagerName,
          isActive: warehouse.IsActive,
          selected: false
        }));

        this.tableService.setItems(warehouses, warehouses.length);
      },
      error: (error) => {
        console.error('Error loading warehouses:', error);
      }
    });
  }

  // Open modal for adding new 
  openAddWarehouseModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedWarehouse = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for editing existing 
  openEditWarehouseModal(content: TemplateRef<any>, warehouse: WarehouseType) {
    this.isEditMode = true;

    // Fetch full  details by ID
    if (warehouse.id) {
      this.warehouseService.getWarehouseById(warehouse.id).subscribe({
        next: (response) => {
          console.log('Warehouse details response:', response);

          // Use 'Result' property as defined in your QueryRecordResponse class
          this.selectedWarehouse = response.Result;

          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading UOM details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onWarehouseSaved(warehouse: Warehouse) {
    this.modalService.dismissAll();
    this.loadWarehouses(); // Reload the list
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
