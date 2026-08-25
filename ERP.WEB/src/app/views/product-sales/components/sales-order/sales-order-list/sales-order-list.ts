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
import { SalesOrder, SalesOrderSearchOption } from '../../../types/sales-order';
import { SalesOrderService } from '../../../services/sales-order-service';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { AsyncPipe, DatePipe, DecimalPipe } from '@angular/common';
import { CustomPagination } from '@app/components/custom-pagination';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { InventoryReportsService } from '../../../../reports/inventory-reports-service';
import { AlertService } from '@core/services/alert.service';

type SalesOrderType = {
  id?: string;
  branchId: string;
  branchName: string;
  invoiceNo: string;
  customerId: string;
  customerName: string;
  employeeId: string;
  employeeName: string;
  orderDate: Date | string;
  totalAmount: number;
  totalDiscount: number;
  selected?: boolean;
}

@Component({
  selector: 'app-sales-order-list',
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
  providers: [TableService, SalesOrderService],
  templateUrl: './sales-order-list.html',
  styleUrl: './sales-order-list.scss'
})
export class SalesOrderList implements OnInit {
  private modalService = inject(NgbModal);
  private salesOrderService = inject(SalesOrderService);
  private inventoryReportsService = inject(InventoryReportsService);
  private alertService = inject(AlertService);

  selectedSalesOrder: SalesOrder | null = null;
  isEditMode: boolean = false;

  selectAll = false;

  LucideSearch = LucideSearch;
  LucidePackage = LucidePackage;

  records$: Observable<SalesOrderType[]>;
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<SalesOrderType>>;
  public tableService = inject(TableService<SalesOrderType>);

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$;
    this.total$ = this.tableService.total$;
  }

  ngOnInit(): void {
    this.loadSalesOrders();
  }

  loadSalesOrders(): void {
    const searchOption = new SalesOrderSearchOption('OrderDate', 'desc');

    this.salesOrderService.getSalesOrders(searchOption).subscribe({
      next: (response) => {
        console.log('Sales Orders API Response:', response);

        const salesOrders: SalesOrderType[] = response.Records.map((po: SalesOrder) => ({
          id: po.Id,
          branchId: po.BranchId,
          branchName: po.BranchName,
          invoiceNo: po.InvoiceNo,
          customerId: po.CustomerId,
          customerName: po.CustomerName,
          employeeId: po.EmployeeId,
          employeeName: po.EmployeeName,
          orderDate: po.OrderDate,
          totalAmount: po.TotalAmount,
          totalDiscount: po.TotalDiscount,
          selected: false
        }));

        this.tableService.setItems(salesOrders, salesOrders.length);
      },
      error: (error) => {
        console.error('Error loading sales orders:', error);
      }
    });
  }

  // Open modal for adding new sales order
  openAddSalesOrderModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedSalesOrder = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for viewing sales order
  openViewSalesOrderModal(content: TemplateRef<any>, po: SalesOrderType) {
    this.isEditMode = false;
    
    // Fetch full sales order details by ID
    if (po.id) {
      this.salesOrderService.getSalesOrderById(po.id).subscribe({
        next: (response) => {
          console.log('Sales Order details response:', response);
          this.selectedSalesOrder = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading sales order details:', error);
        }
      });
    }
  }

  // Open modal for editing existing sales order
  openEditSalesOrderModal(content: TemplateRef<any>, po: SalesOrderType) {
    this.isEditMode = true;
    
    // Fetch full sales order details by ID
    if (po.id) {
      this.salesOrderService.getSalesOrderById(po.id).subscribe({
        next: (response) => {
          console.log('Sales Order details response:', response);
          this.selectedSalesOrder = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading sales order details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onSalesOrderSaved(po: SalesOrder) {
    this.modalService.dismissAll();
    this.loadSalesOrders(); // Reload the list
  }

  downloadReport(salesOrderId: string | undefined): void {
    if (!salesOrderId) {
      this.alertService.showErrorAlert('Error', 'Invalid sales order ID');
      return;
    }

    this.alertService.showInfoAlert('Info', 'Downloading sales order report...');
    
    this.inventoryReportsService.getSalesOrderReport(
      salesOrderId,
      0 // 0 for PDF download
    ).subscribe({
      next: (response: Blob) => {
        if (response instanceof Blob) {
          // Check if it's an error response
          if (response.size < 500 && response.type === 'application/json') {
            const reader = new FileReader();
            reader.onload = (e: ProgressEvent<FileReader>) => {
              try {
                const errorData = JSON.parse(e.target?.result as string);
                this.alertService.showErrorAlert('Error', errorData.title || 'Failed to generate report');
              } catch {
                this.alertService.showErrorAlert('Error', 'Failed to generate report');
              }
            };
            reader.readAsText(response);
            return;
          }

          // Create download link for PDF
          const blobUrl = URL.createObjectURL(response);
          const link = document.createElement('a');
          link.href = blobUrl;
          link.download = `SalesOrder_${salesOrderId}.pdf`;
          document.body.appendChild(link);
          link.click();
          document.body.removeChild(link);
          URL.revokeObjectURL(blobUrl);
          
          this.alertService.showSuccessAlert('Success', 'Sales order report downloaded successfully');
        }
      },
      error: (error) => {
        console.error('Error downloading sales order report:', error);
        this.alertService.showErrorAlert('Error', error.message || 'Failed to download sales order report');
      }
    });
  }

  protected readonly currency = currency;
  protected readonly generateInitials = generateInitials;
}