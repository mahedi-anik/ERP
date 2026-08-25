import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DynamicTableColumnConfig } from '../dynamic-form/dynamic-table-column.config';
import { Observable } from 'rxjs';
import { QueryRecordsResponse } from '@core/models/query-response';

@Component({
  selector: 'app-table',
  templateUrl: './app-table.component.html',
  styleUrls: ['./app-table.component.scss'],
  standalone: true,
  imports: [CommonModule]
})
export class AppTableComponent implements OnInit {
  @Input() showCaption: boolean = true;
  @Input() title: string = '';
  @Input() cols: DynamicTableColumnConfig[] = [];
  @Input() rows: number = 10;
  @Input() rowsPerPageOptions: number[] = [10, 20, 50];
  @Input() loadOptions?: ($event: any) => Promise<QueryRecordsResponse<any>>; // Async loader function { label: string; value: any }
  @Input() reload$?: Observable<void>;
  @Output() sortChange = new EventEmitter<{field: string, order: string}>();
  @Output() pageChange = new EventEmitter<{page: number, size: number}>();

  data: any[] = [];
  totalRecords: number = 0;
  first = 0;
  last = 0;
  activeMenuItems: any[] = [];

  PageIndex = 0;
  PageSize = 10;
  SortField = '';
  SortOrder = '';
  loading = false;

  constructor() { }

  ngOnInit() {
    this.reload$?.subscribe(() => this.loadDataLazy());
    // Initial load
    this.loadDataLazy();
  }

  async loadDataLazy(event?: any) {
    this.loading = true;

    if (event) {
      this.first = event.first ?? 0;
      this.last = event.last ?? this.rows;
      this.PageIndex = Math.floor((event.first ?? 0) / (event.rows ?? this.PageSize));
      this.PageSize = event.rows ?? this.PageSize;

      if (event.sortField) {
        this.SortField = event.sortField;
        this.SortOrder = event.sortOrder === 1 ? 'asc' : 'desc';
      }
    }
    try {
      const baseParams = {
        PageIndex: this.PageIndex,
        PageSize: this.PageSize
      };

      const sortParams = this.SortField && this.SortOrder
        ? { SortField: this.SortField, SortOrder: this.SortOrder }
        : {};

      // Fire lazy load events, this will get the total from BE.
      this.fireLazyEvents(event);

      const response = await this.loadOptions?.({
        ...baseParams,
        ...sortParams
      });

      this.data = response?.Records ?? [];
      this.totalRecords = response?.Count ?? 0;

      // Fire footer label load events, this will set the footer from the response
      this.footerLabelLoadEvents();
    } catch (err) {
      console.error('Load error:', err);
    } finally {
      this.loading = false;
    }
  }

  footerLabelLoadEvents() {
    this.cols.forEach(col => {
      if (col.showFooter && col.footerLabelLoad) {
        col.footerLabelLoad(this.data, col);
      }
    });
  }

  fireLazyEvents(event: any | undefined) {
    const baseParams = {
      PageIndex: this.PageIndex,
      PageSize: this.PageSize
    };

    this.cols.forEach(col => {
      if (col.showFooter && col.footerLabelLazyLoad) {
        col.footerLabelLazyLoad(baseParams, col);
      }
    });
  }

  showMenu(event: Event, rowData: any, col: DynamicTableColumnConfig) {
    if (col.getMenuItems) {
      const rawItems = col.getMenuItems(rowData) || [];

      // Map to Bootstrap dropdown items
      this.activeMenuItems = rawItems.map(action => ({
        label: action.label,
        icon: action.icon,
        click: () => action.click(rowData),
        visible: action.visible !== false // default to true
      }));
    }
  }

  onSort(field: string) {
    this.SortField = field;
    this.SortOrder = this.SortOrder === 'asc' ? 'desc' : 'asc';
    this.sortChange.emit({field: this.SortField, order: this.SortOrder});
    this.loadDataLazy();
  }

  onPageChange(page: number) {
    this.PageIndex = page;
    this.pageChange.emit({page: this.PageIndex, size: this.PageSize});
    this.loadDataLazy();
  }

  onPageSizeChange(size: number) {
    this.PageSize = size;
    this.PageIndex = 0;
    this.pageChange.emit({page: this.PageIndex, size: this.PageSize});
    this.loadDataLazy();
  }

  getHeaderClass(col: DynamicTableColumnConfig): string {
    let classes = '';
    if (col.type === 'number' || col.type === 'date') {
      classes += 'text-center ';
    } else {
      classes += 'text-start ';
    }
    if (col.sortable) {
      classes += 'sortable ';
    }
    return classes.trim();
  }

  getCellClass(col: DynamicTableColumnConfig): string {
    if (col.type === 'number' || col.type === 'date') {
      return 'text-center';
    }
    return 'text-start';
  }

  getButtonClass(actionClass?: string): string {
    if (actionClass) {
      // Map PrimeNG classes to Bootstrap classes
      return actionClass
        .replace('p-button-success', 'btn-success')
        .replace('p-button-danger', 'btn-danger')
        .replace('p-button-warning', 'btn-warning')
        .replace('p-button-info', 'btn-info')
        .replace('p-button-secondary', 'btn-secondary')
        .replace('p-button', 'btn');
    }
    return 'btn-outline-primary';
  }

  hasFooter(): boolean {
    return this.cols.some(col => col.showFooter);
  }

  getPageNumbers(): number[] {
    const totalPages = Math.ceil(this.totalRecords / this.PageSize);
    const currentPage = this.PageIndex;
    const pages: number[] = [];

    const startPage = Math.max(0, currentPage - 2);
    const endPage = Math.min(totalPages - 1, currentPage + 2);

    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }

    return pages;
  }

  exportCSV(): void {
    // Basic CSV export implementation
    if (this.data.length === 0) return;

    const headers = this.cols.map(col => col.header).join(',');
    const rows = this.data.map(row =>
      this.cols.map(col => {
        const value = col.valuePipe ? col.valuePipe(row) : row[col.field];
        return `"${String(value || '').replace(/"/g, '""')}"`;
      }).join(',')
    );

    const csvContent = [headers, ...rows].join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');

    if (link.download !== undefined) {
      const url = URL.createObjectURL(blob);
      link.setAttribute('href', url);
      link.setAttribute('download', `${this.title || 'export'}.csv`);
      link.style.visibility = 'hidden';
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
    }
  }

  getStartIndex(): number {
    return (this.PageIndex * this.PageSize) + 1;
  }

  getEndIndex(): number {
    return Math.min((this.PageIndex + 1) * this.PageSize, this.totalRecords);
  }
}
