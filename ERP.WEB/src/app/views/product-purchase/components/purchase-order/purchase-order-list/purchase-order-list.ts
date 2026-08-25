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
import { PurchaseOrder } from '../../../types/purchase-order';
import { PurchaseOrderService } from '../../../services/purchase-order-service';
import { NgbdSortableHeader } from '@core/directive/sortable.directive';
import { AsyncPipe, DatePipe, DecimalPipe } from '@angular/common';
import { CustomPagination } from '@app/components/custom-pagination';
import { PurchaseOrderSearchOption } from '../../../types/purchase-order';
import { InventoryReportsService } from '../../../../reports/inventory-reports-service';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { AlertService } from '@core/services/alert.service';

type PurchaseOrderType = {
  id?: string;
  branchId: string;
  branchName: string;
  challanNo: string;
  supplierId: string;
  supplierName: string;
  warehouseId: string;
  warehouseName: string;
  purchaseType: string;
  lcNo: string;
  supplierInvoiceNo: string;
  orderDate: Date | string;
  totalAmount: number;
  transactionVoucherId: string;
  expectedArrivalDate: Date | string;
  selected?: boolean;
}

@Component({
  selector: 'app-purchase-order-list',
  imports: [
    PageTitle,
    FormsModule,
    RouterLink,
    NgIcon,
    LucideAngularModule,
    NgbdSortableHeader,
    AsyncPipe,
    CustomPagination,
    DatePipe,
    //PurchaseOrderView
  ],
  providers: [TableService, PurchaseOrderService],
  templateUrl: './purchase-order-list.html',
  styles: ``
})
export class PurchaseOrderList implements OnInit {
  private modalService = inject(NgbModal);
  private purchaseOrderService = inject(PurchaseOrderService);
  private inventoryReportsService = inject(InventoryReportsService);
  private alertService = inject(AlertService);

  selectedPurchaseOrder: PurchaseOrder | null = null;
  isEditMode: boolean = false;

  filterType = "All";
  selectAll = false;

  LucideSearch = LucideSearch;
  LucidePackage = LucidePackage;

  records$: Observable<PurchaseOrderType[]>;
  total$: Observable<number>;

  @ViewChildren(NgbdSortableHeader) headers!: QueryList<NgbdSortableHeader<PurchaseOrderType>>;
  public tableService = inject(TableService<PurchaseOrderType>);

  constructor(public pipe: DecimalPipe) {
    this.records$ = this.tableService.items$;
    this.total$ = this.tableService.total$;
  }

  ngOnInit(): void {
    this.loadPurchaseOrders();
  }

  loadPurchaseOrders(): void {
    const searchOption = new PurchaseOrderSearchOption('OrderDate', 'desc');

    this.purchaseOrderService.getPurchaseOrders(searchOption).subscribe({
      next: (response) => {
        console.log('Purchase Orders API Response:', response);

        const purchaseOrders: PurchaseOrderType[] = response.Records.map((po: PurchaseOrder) => ({
          id: po.Id,
          branchId: po.BranchId,
          branchName: po.BranchName,
          challanNo: po.ChallanNo,
          supplierId: po.SupplierId,
          supplierName: po.SupplierName,
          warehouseId: po.WarehouseId,
          warehouseName: po.WarehouseName,
          purchaseType: po.PurchaseType,
          lcNo: po.LCNo,
          supplierInvoiceNo: po.SupplierInvoiceNo,
          orderDate: po.OrderDate,
          totalAmount: po.TotalAmount,
          transactionVoucherId: po.TransactionVoucherId,
          expectedArrivalDate: po.ExpectedArrivalDate,
          selected: false
        }));

        this.tableService.setItems(purchaseOrders, purchaseOrders.length);
      },
      error: (error) => {
        console.error('Error loading purchase orders:', error);
      }
    });
  }

  // Open modal for adding new purchase order
  openAddPurchaseOrderModal(content: TemplateRef<any>) {
    this.isEditMode = false;
    this.selectedPurchaseOrder = null;
    this.modalService.open(content, { size: 'lg' });
  }

  // Open modal for viewing purchase order
  openViewPurchaseOrderModal(content: TemplateRef<any>, po: PurchaseOrderType) {
    this.isEditMode = false;

    // Fetch full purchase order details by ID
    if (po.id) {
      this.purchaseOrderService.getPurchaseOrderById(po.id).subscribe({
        next: (response) => {
          console.log('Purchase Order details response:', response);
          this.selectedPurchaseOrder = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading purchase order details:', error);
        }
      });
    }
  }

  // Open modal for editing existing purchase order
  openEditPurchaseOrderModal(content: TemplateRef<any>, po: PurchaseOrderType) {
    this.isEditMode = true;

    // Fetch full purchase order details by ID
    if (po.id) {
      this.purchaseOrderService.getPurchaseOrderById(po.id).subscribe({
        next: (response) => {
          console.log('Purchase Order details response:', response);
          this.selectedPurchaseOrder = response.Result;
          this.modalService.open(content, { size: 'lg' });
        },
        error: (error) => {
          console.error('Error loading purchase order details:', error);
        }
      });
    }
  }

  // Handle save/update from the view component
  onPurchaseOrderSaved(po: PurchaseOrder) {
    this.modalService.dismissAll();
    this.loadPurchaseOrders(); // Reload the list
  }



  getPurchaseTypeClass(type: string): string {
    const classes: { [key: string]: string } = {
      'Local': 'text-primary bg-primary-subtle',
      'International': 'text-info bg-info-subtle',
      'Import': 'text-warning bg-warning-subtle'
    };
    return classes[type] || 'text-secondary bg-secondary-subtle';
  }



  protected readonly currency = currency;
  protected readonly generateInitials = generateInitials;

  downloadReport(purchaseOrderId: string | undefined): void {
  if (!purchaseOrderId) {
    this.alertService.showErrorAlert('Error', 'Invalid purchase order ID');
    return;
  }

  this.alertService.showInfoAlert('Info', 'Downloading purchase order report...');
  
  // Use current dates if order dates are not available
  const currentDate = new Date();
  
  this.inventoryReportsService.getPurchaseOrderReport(
    purchaseOrderId,
    currentDate,
    currentDate,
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
        link.download = `PurchaseOrder_${purchaseOrderId}.pdf`;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        URL.revokeObjectURL(blobUrl);
        
        this.alertService.showSuccessAlert('Success', 'Purchase order report downloaded successfully');
      }
    },
    error: (error) => {
      console.error('Error downloading purchase order report:', error);
      this.alertService.showErrorAlert('Error', error.message || 'Failed to download purchase order report');
    }
  });
}

}