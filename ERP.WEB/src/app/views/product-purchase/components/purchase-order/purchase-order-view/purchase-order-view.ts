import { Component, OnInit, inject } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { DatePipe } from '@angular/common';
import { PurchaseOrder, PurchaseOrderDetail } from '../../../types/purchase-order';
import { PurchaseOrderService } from '../../../services/purchase-order-service';
import { ProductService } from '../../../../inventory-setup/services/product-service';
import { SupplierService } from '../../../services/supplier-service';
import { WarehouseService } from '../../../services/warehouse-service';
import { BranchService } from '../../../../company/services/branch-service';
import { ProductSearchOption, Product } from '../../../../inventory-setup/types/product';
import { SupplierSearchOption, Supplier } from '../../../types/supplier';
import { WarehouseSearchOption, Warehouse } from '../../../types/warehouse';
import { BranchSearchOption, Branch } from '../../../../company/types/branch';
import { currency } from '@/app/constants';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { FlatpickrDirective } from 'angularx-flatpickr';
import { InventoryReportsService } from '../../../../reports/inventory-reports-service';
import { AlertService } from '@core/services/alert.service';

@Component({
  selector: 'app-purchase-order-view',
  imports: [
    PageTitle,
    RouterLink,
    NgIcon,
    DatePipe,
    FormsModule,
    ReactiveFormsModule,
    FlatpickrDirective
  ],
  templateUrl: './purchase-order-view.html',
  styles: ``
})
export class PurchaseOrderView implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private purchaseOrderService = inject(PurchaseOrderService);
  private productService = inject(ProductService);
  private supplierService = inject(SupplierService);
  private warehouseService = inject(WarehouseService);
  private branchService = inject(BranchService);
  private inventoryReportsService = inject(InventoryReportsService);
  private alertService = inject(AlertService);

  purchaseOrderForm: FormGroup;

  // Mode flags
  isViewMode: boolean = true;
  isEditMode: boolean = false;
  isCreateMode: boolean = false;

  purchaseOrderId: string | null = null;

  // Dropdown data - using actual model classes
  products: Product[] = [];
  suppliers: Supplier[] = [];
  branches: Branch[] = [];
  warehouses: Warehouse[] = [];

  protected readonly currency = currency;

  constructor() {
    this.purchaseOrderForm = this.fb.group({
      id: [''],
      purchaseType: ['', Validators.required],
      orderDate: [new Date(), Validators.required],
      expectedArrivalDate: ['', Validators.required],
      lcNo: [''],
      supplierId: ['', Validators.required],
      supplierName: [''],
      branchId: ['', Validators.required],
      branchName: [''],
      warehouseId: ['', Validators.required],
      warehouseName: [''],
      supplierInvoiceNo: [''],
      challanNo: [''],
      items: this.fb.array([]),
      subtotal: [{ value: 0, disabled: true }],
      totalVAT: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      notes: ['']
    });
  }

  ngOnInit(): void {
    this.loadProducts();
    this.loadSuppliers();
    this.loadBranches();
    this.loadWarehouses();

    // We subscribe to paramMap to listen for ID changes
    // and use the snapshot to check the actual URL path
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      const url = this.router.url; // Get the full current URL string

      this.purchaseOrderId = id;

      // Logic to determine mode based on URL strings
      if (url.includes('/purchase-order/new') || url.includes('/purchase-order/add')) {
        this.isCreateMode = true;
        this.isEditMode = false;
        this.isViewMode = false;
        this.purchaseOrderForm.enable();
        this.initializeNewPurchaseOrder();
      } else if (id && url.endsWith('/edit')) {
        this.isEditMode = true;
        this.isCreateMode = false;
        this.isViewMode = false;
        this.purchaseOrderForm.enable(); // Make sure form is interactive
        this.loadPurchaseOrder(id);
      } else if (id) {
        this.isViewMode = true;
        this.isEditMode = false;
        this.isCreateMode = false;
        this.loadPurchaseOrder(id);
      }
    });
  }
  get items(): FormArray {
    return this.purchaseOrderForm.get('items') as FormArray;
  }

  loadProducts(): void {
    const searchOption = new ProductSearchOption('ProductName', 'asc');
    this.productService.getProducts(searchOption).subscribe({
      next: (response) => {
        this.products = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading products:', error);
      }
    });
  }

  loadSuppliers(): void {
    const searchOption = new SupplierSearchOption('SupplierName', 'asc');
    this.supplierService.getSuppliers(searchOption).subscribe({
      next: (response) => {
        this.suppliers = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading suppliers:', error);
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

  loadWarehouses(): void {
    const searchOption = new WarehouseSearchOption('WarehouseName', 'asc');
    this.warehouseService.getWarehouses(searchOption).subscribe({
      next: (response) => {
        this.warehouses = response.Records.filter(c => c.IsActive === true);
      },
      error: (error) => {
        console.error('Error loading warehouses:', error);
      }
    });
  }

  initializeNewPurchaseOrder(): void {
    this.purchaseOrderForm.patchValue({
      orderDate: new Date(),
      expectedArrivalDate: new Date()
    });
  }

  loadPurchaseOrder(id: string): void {
    this.purchaseOrderService.getPurchaseOrderById(id).subscribe({
      next: (response) => {
        const po = response.Result as PurchaseOrder;

        // Clear and rebuild items array
        while (this.items.length) {
          this.items.removeAt(0);
        }

        po.PurchaseOrderDetails.forEach((detail: PurchaseOrderDetail) => {
          const itemForm = this.fb.group({
            productId: [detail.ProductId, Validators.required],
            productName: [detail.ProductName],
            quantity: [detail.Quantity, [Validators.required, Validators.min(1)]],
            unitPrice: [detail.UnitPrice, [Validators.required, Validators.min(0)]],
            unitVAT: [detail.UnitVAT, [Validators.min(0)]],
            totalVAT: [{ value: detail.TotalVAT, disabled: true }],
            totalPrice: [{ value: detail.TotalPrice, disabled: true }]
          });
          this.items.push(itemForm);
        });

        this.purchaseOrderForm.patchValue({
          id: po.Id,
          purchaseType: po.PurchaseType,
          orderDate: po.OrderDate,
          expectedArrivalDate: po.ExpectedArrivalDate,
          lcNo: po.LCNo,
          supplierId: po.SupplierId,
          supplierName: po.SupplierName,
          branchId: po.BranchId,
          branchName: po.BranchName,
          warehouseId: po.WarehouseId,
          warehouseName: po.WarehouseName,
          supplierInvoiceNo: po.SupplierInvoiceNo,
          challanNo: po.ChallanNo,
          subtotal: this.calculateSubtotalFromDetails(po.PurchaseOrderDetails),
          totalVAT: po.TotalAmount ? po.TotalAmount - this.calculateSubtotalFromDetails(po.PurchaseOrderDetails) : 0,
          totalAmount: po.TotalAmount
        });

        // Final enforcement of form state
        if (this.isViewMode) {
          this.purchaseOrderForm.disable();
        } else {
          this.purchaseOrderForm.enable();
          // Always keep calculated totals read-only
          this.purchaseOrderForm.get('subtotal')?.disable();
          this.purchaseOrderForm.get('totalVAT')?.disable();
          this.purchaseOrderForm.get('totalAmount')?.disable();
        }
      },
      error: (error) => console.error('Error loading purchase order:', error)
    });
  }

  calculateSubtotalFromDetails(details: PurchaseOrderDetail[]): number {
    return details.reduce((sum, detail) => sum + (detail.Quantity * detail.UnitPrice), 0);
  }

  addItem(): void {
    const itemForm = this.fb.group({
      productId: ['', Validators.required],
      productName: [''],
      quantity: [1, [Validators.required, Validators.min(1)]],
      unitPrice: [0, [Validators.required, Validators.min(0)]],
      unitVAT: [0, [Validators.min(0)]],
      totalVAT: [{ value: 0, disabled: true }],
      totalPrice: [{ value: 0, disabled: true }]
    });

    this.items.push(itemForm);
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
    this.calculateTotals();
  }

  onProductSelect(index: number): void {
    const item = this.items.at(index);
    const productId = item.get('productId')?.value;
    const selectedProduct = this.products.find(p => p.Id === productId);

    if (selectedProduct) {
      item.patchValue({
        productName: selectedProduct.ProductName,
        unitPrice: selectedProduct.BuyingPrice || selectedProduct.SellingPrice || 0,
        unitVAT: selectedProduct.VAT || 0
      });
      this.calculateItemTotal(index);
    }
  }

  calculateItemTotal(index: number): void {
    const item = this.items.at(index);
    const quantity = item.get('quantity')?.value || 0;
    const unitPrice = item.get('unitPrice')?.value || 0;
    const unitVAT = item.get('unitVAT')?.value || 0;

    const totalVAT = quantity * unitVAT;
    const totalPrice = (quantity * unitPrice) + totalVAT;

    item.patchValue({
      totalVAT: totalVAT,
      totalPrice: totalPrice
    }, { emitEvent: false });

    this.calculateTotals();
  }

  calculateTotals(): void {
    let subtotal = 0;
    let totalVAT = 0;

    this.items.controls.forEach(item => {
      const quantity = item.get('quantity')?.value || 0;
      const unitPrice = item.get('unitPrice')?.value || 0;
      const unitVAT = item.get('unitVAT')?.value || 0;

      subtotal += quantity * unitPrice;
      totalVAT += quantity * unitVAT;
    });

    const totalAmount = subtotal + totalVAT;

    this.purchaseOrderForm.patchValue({
      subtotal: subtotal,
      totalVAT: totalVAT,
      totalAmount: totalAmount
    });
  }

  calculateSubtotal(): number {
    if (!this.items || this.items.length === 0) return 0;

    let subtotal = 0;
    this.items.controls.forEach(item => {
      subtotal += (item.get('quantity')?.value || 0) * (item.get('unitPrice')?.value || 0);
    });
    return subtotal;
  }

  calculateTotalVAT(): number {
    if (!this.items || this.items.length === 0) return 0;

    let totalVAT = 0;
    this.items.controls.forEach(item => {
      totalVAT += (item.get('quantity')?.value || 0) * (item.get('unitVAT')?.value || 0);
    });
    return totalVAT;
  }

  formatAmount(amount: number | undefined | null): string {
    if (amount === undefined || amount === null) return '0.00';
    return amount.toFixed(2);
  }

  getPurchaseTypeClass(type: string | undefined): string {
    const classes: { [key: string]: string } = {
      'Local': 'text-primary bg-primary-subtle',
      'International': 'text-info bg-info-subtle',
      'Import': 'text-warning bg-warning-subtle'
    };
    return classes[type || ''] || 'text-secondary bg-secondary-subtle';
  }

  // Mode-specific actions
  enterEditMode(): void {
    if (this.purchaseOrderId) {
      this.router.navigate(['/product-purchase/purchase-order', this.purchaseOrderId, 'edit']);
    }
  }

  cancelEdit(): void {
    if (this.purchaseOrderId) {
      this.router.navigate(['/product-purchase/purchase-order', this.purchaseOrderId]);
    } else {
      this.router.navigate(['/product-purchase/purchase-order']);
    }
  }

  savePurchaseOrder(): void {
    if (this.purchaseOrderForm.invalid) {
      Object.keys(this.purchaseOrderForm.controls).forEach(key => {
        const control = this.purchaseOrderForm.get(key);
        control?.markAsTouched();
      });
      return;
    }

    const formData = this.prepareFormData();

    if (this.isCreateMode) {
      this.purchaseOrderService.createPurchaseOrder(formData).subscribe({
        next: (response) => {
          console.log('Purchase order created successfully');
          this.router.navigate(['/product-purchase/purchase-order', response.Result.Id]);
        },
        error: (error) => {
          console.error('Error creating purchase order:', error);
        }
      });
    } else if (this.isEditMode && this.purchaseOrderId) {
      this.purchaseOrderService.updatePurchaseOrder(this.purchaseOrderId, formData).subscribe({
        next: (response) => {
          this.router.navigate(['/product-purchase/purchase-order']);
        },
        error: (error) => {
          console.error('Error updating purchase order:', error);
        }
      });
    }
  }

  prepareFormData(): any {
    const formValue = this.purchaseOrderForm.getRawValue();

    // Get names for selected IDs
    const selectedSupplier = this.suppliers.find(s => s.Id === formValue.supplierId);
    const selectedBranch = this.branches.find(b => b.Id === formValue.branchId);
    const selectedWarehouse = this.warehouses.find(w => w.Id === formValue.warehouseId);

    return {
      Id: this.purchaseOrderId,
      PurchaseType: formValue.purchaseType,
      OrderDate: formValue.orderDate,
      ExpectedArrivalDate: formValue.expectedArrivalDate,
      LCNo: formValue.lcNo,
      SupplierId: formValue.supplierId,
      SupplierName: selectedSupplier?.SupplierName || '',
      BranchId: formValue.branchId,
      BranchName: selectedBranch?.BranchName || '',
      WarehouseId: formValue.warehouseId,
      WarehouseName: selectedWarehouse?.WarehouseName || '',
      SupplierInvoiceNo: formValue.supplierInvoiceNo,
      ChallanNo: formValue.challanNo,
      TotalAmount: formValue.totalAmount,
      PurchaseOrderDetails: formValue.items.map((item: any) => {
        const selectedProduct = this.products.find(p => p.Id === item.productId);
        return {
          ProductId: item.productId,
          ProductName: selectedProduct?.ProductName || '',
          Quantity: item.quantity,
          UnitPrice: item.unitPrice,
          UnitVAT: item.unitVAT,
          TotalVAT: item.totalVAT,
          TotalPrice: item.totalPrice
        };
      }),
      Notes: formValue.notes
    };
  }

  printPurchaseOrder(): void {
    window.print();
  }


  downloadPDF(): void {
    if (!this.purchaseOrderId) {
      this.alertService.showErrorAlert('Error', 'No purchase order ID found');
      return;
    }

    const orderDate = this.purchaseOrderForm.get('orderDate')?.value || new Date();
    const expectedDate = this.purchaseOrderForm.get('expectedArrivalDate')?.value || new Date();

    this.alertService.showInfoAlert('Info', 'Generating purchase order report...');

    // Use the existing inventory reports service
    this.inventoryReportsService.getPurchaseOrderReport(
      this.purchaseOrderId,
      new Date(orderDate),
      new Date(expectedDate),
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
          link.download = `PurchaseOrder_${this.purchaseOrderId}.pdf`;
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