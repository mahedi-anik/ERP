import { Component, OnInit, inject } from '@angular/core';
import { PageTitle } from '@app/components/page-title';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { NgIcon } from '@ng-icons/core';
import { DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { FlatpickrDirective } from 'angularx-flatpickr';
import { SalesOrder, SalesOrderDetail } from '../../../types/sales-order';
import { SalesOrderService } from '../../../services/sales-order-service';
import { ProductService } from '../../../../inventory-setup/services/product-service';
import { CustomerService } from '../../../../crm/services/customer-service';
import { EmployeeService } from '../../../../hrm/services/employee-service';
import { BranchService } from '../../../../company/services/branch-service';
import { WarehouseService } from '../../../../product-purchase/services/warehouse-service';
import { ProductSearchOption, Product } from '../../../../inventory-setup/types/product';
import { CustomerSearchOption, Customer } from '../../../../crm/types/customer';
import { EmployeeSearchOption, Employee } from '../../../../hrm/types/employee';
import { BranchSearchOption, Branch } from '../../../../company/types/branch';
import { WarehouseSearchOption, Warehouse } from '../../../../product-purchase/types/warehouse';
import { currency } from '@/app/constants';
import { InventoryReportsService } from '../../../../reports/inventory-reports-service';
import { AlertService } from '@core/services/alert.service';

interface WarehouseStock {
  WarehouseId: string;
  WarehouseName: string;
  AvailableQuantity: number;
  SupplierId: string;
  SupplierName: string;
}

@Component({
  selector: 'app-sales-order-view',
  imports: [
    PageTitle,
    RouterLink,
    NgIcon,
    DatePipe,
    FormsModule,
    ReactiveFormsModule,
    FlatpickrDirective
  ],
  templateUrl: './sales-order-view.html',
  styleUrls: ['./sales-order-view.scss']
})
export class SalesOrderView implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private salesOrderService = inject(SalesOrderService);
  private productService = inject(ProductService);
  private customerService = inject(CustomerService);
  private employeeService = inject(EmployeeService);
  private branchService = inject(BranchService);
  private warehouseService = inject(WarehouseService);
  private inventoryReportsService = inject(InventoryReportsService);
  private alertService = inject(AlertService);

  salesOrderForm: FormGroup;

  isViewMode: boolean = true;
  isEditMode: boolean = false;
  isCreateMode: boolean = false;

  salesOrderId: string | null = null;

  products: Product[] = [];
  customers: Customer[] = [];
  employees: Employee[] = [];
  branches: Branch[] = [];
  warehouses: Warehouse[] = [];

  itemWarehouseOptions: { [index: number]: WarehouseStock[] } = {};
  isLoadingStock: boolean = false;
  currentLoadingIndex: number | null = null;

  protected readonly currency = currency;

  constructor() {
    this.salesOrderForm = this.fb.group({
      id: [''],
      invoiceNo: [''],
      orderDate: [new Date(), Validators.required],
      lastPaymentDate: [new Date()],
      customerId: ['', Validators.required],
      customerName: [''],
      branchId: ['', Validators.required],
      branchName: [''],
      employeeId: ['', Validators.required],
      employeeName: [''],
      items: this.fb.array([]),
      subtotal: [{ value: 0, disabled: true }],
      totalDiscount: [{ value: 0, disabled: true }],
      totalVAT: [{ value: 0, disabled: true }],
      totalAmount: [{ value: 0, disabled: true }],
      amountPaid: [0, [Validators.min(0)]],
      transactionVoucherId: [''],
      notes: ['']
    });
  }

  ngOnInit(): void {
    this.loadProducts();
    this.loadCustomers();
    this.loadEmployees();
    this.loadBranches();
    this.loadWarehouses();

    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      const url = this.router.url;
      this.salesOrderId = id;

      if (url.includes('/sales-order/new') || url.includes('/sales-order/add')) {
        this.isCreateMode = true;
        this.isEditMode = false;
        this.isViewMode = false;
        this.salesOrderForm.enable();
        this.salesOrderForm.get('subtotal')?.disable();
        this.salesOrderForm.get('totalDiscount')?.disable();
        this.salesOrderForm.get('totalVAT')?.disable();
        this.salesOrderForm.get('totalAmount')?.disable();
        this.initializeNewSalesOrder();
        this.addItem();
      } else if (id && url.endsWith('/edit')) {
        this.isEditMode = true;
        this.isCreateMode = false;
        this.isViewMode = false;
        this.salesOrderForm.enable();
        this.salesOrderForm.get('subtotal')?.disable();
        this.salesOrderForm.get('totalDiscount')?.disable();
        this.salesOrderForm.get('totalVAT')?.disable();
        this.salesOrderForm.get('totalAmount')?.disable();
        this.loadSalesOrder(id);
      } else if (id) {
        this.isViewMode = true;
        this.isEditMode = false;
        this.isCreateMode = false;
        this.loadSalesOrder(id);
      }
    });
  }

  get items(): FormArray {
    return this.salesOrderForm.get('items') as FormArray;
  }

  loadProducts(): void {
    const searchOption = new ProductSearchOption('ProductName', 'asc');
    this.productService.getProducts(searchOption).subscribe({
      next: (response) => {
        this.products = response.Records.filter((p: Product) => p.IsActive === true);
      }
    });
  }

  loadCustomers(): void {
    const searchOption = new CustomerSearchOption('CustomerName', 'asc');
    this.customerService.getCustomers(searchOption).subscribe({
      next: (response) => {
        this.customers = response.Records.filter((c: Customer) => c.IsActive === true);
      }
    });
  }

  loadEmployees(): void {
    const searchOption = new EmployeeSearchOption('EmployeeName', 'asc');
    this.employeeService.getEmployees(searchOption).subscribe({
      next: (response) => {
        this.employees = response.Records.filter((e: Employee) => e.IsActive === true);
      }
    });
  }

  loadBranches(): void {
    const searchOption = new BranchSearchOption('BranchName', 'asc');
    this.branchService.getBranches(searchOption).subscribe({
      next: (response) => {
        this.branches = response.Records.filter((b: Branch) => b.IsActive === true);
      }
    });
  }

  loadWarehouses(): void {
    const searchOption = new WarehouseSearchOption('WarehouseName', 'asc');
    this.warehouseService.getWarehouses(searchOption).subscribe({
      next: (response) => {
        this.warehouses = response.Records.filter((w: Warehouse) => w.IsActive === true);
      }
    });
  }

  initializeNewSalesOrder(): void {
    this.salesOrderForm.patchValue({
      orderDate: new Date(),
      lastPaymentDate: new Date(),
      amountPaid: 0
    });
  }

  loadSalesOrder(id: string): void {
    this.salesOrderService.getSalesOrderById(id).subscribe({
      next: (response) => {
        const so = response.Result as SalesOrder;

        while (this.items.length) {
          this.items.removeAt(0);
        }

        // First add all items
        so.SalesOrderDetails.forEach((detail: SalesOrderDetail) => {
          const itemForm = this.createItemFormGroup(detail);
          this.items.push(itemForm);
        });

        this.salesOrderForm.patchValue({
          id: so.Id,
          invoiceNo: so.InvoiceNo,
          orderDate: so.OrderDate,
          lastPaymentDate: so.LastPaymentDate,
          customerId: so.CustomerId,
          customerName: so.CustomerName,
          branchId: so.BranchId,
          branchName: so.BranchName,
          employeeId: so.EmployeeId,
          employeeName: so.EmployeeName,
          subtotal: this.calculateSubtotalFromDetails(so.SalesOrderDetails),
          totalDiscount: so.TotalDiscount,
          totalVAT: this.calculateTotalVATFromDetails(so.SalesOrderDetails),
          totalAmount: so.TotalAmount,
          amountPaid: so.AmountPaid || 0,
          transactionVoucherId: so.TransactionVoucherId
        });

        // Then load stock availability for each item
        if (!this.isViewMode) {
          so.SalesOrderDetails.forEach((detail: SalesOrderDetail, index: number) => {
            if (detail.ProductId && so.BranchId) {
              this.loadStockAvailability(index, detail.ProductId, so.BranchId);
            }
          });
        }

        if (this.isViewMode) {
          this.salesOrderForm.disable();
        } else {
          this.salesOrderForm.enable();
          this.salesOrderForm.get('subtotal')?.disable();
          this.salesOrderForm.get('totalDiscount')?.disable();
          this.salesOrderForm.get('totalVAT')?.disable();
          this.salesOrderForm.get('totalAmount')?.disable();
        }
      }
    });
  }

  createItemFormGroup(detail?: SalesOrderDetail): FormGroup {
    return this.fb.group({
      productId: [detail?.ProductId || '', Validators.required],
      productName: [detail?.ProductName || ''],
      warehouseId: [detail?.WareHouseId || '', Validators.required],
      warehouseName: [detail?.WareHouseName || ''],
      supplierId: [detail?.SupplierId || ''],
      supplierName: [detail?.SupplierName || ''],
      quantity: [detail?.Quantity || 1, [Validators.required, Validators.min(1)]],
      unitPrice: [detail?.UnitPrice || 0, [Validators.required, Validators.min(0)]],
      discount: [detail?.Discount || 0, [Validators.min(0), Validators.max(100)]],
      unitVAT: [detail?.UnitVAT || 0, [Validators.min(0)]],
      totalVAT: [{ value: detail?.TotalVAT || 0, disabled: true }],
      totalPrice: [{ value: detail?.TotalPrice || 0, disabled: true }],
      maxQuantity: [detail?.Quantity || 0]
    });
  }

  calculateSubtotalFromDetails(details: SalesOrderDetail[]): number {
    return details.reduce((sum, detail) => sum + (detail.Quantity * detail.UnitPrice), 0);
  }

  calculateTotalVATFromDetails(details: SalesOrderDetail[]): number {
    return details.reduce((sum, detail) => sum + (detail.TotalVAT || 0), 0);
  }

  onBranchChange(): void {
    this.clearItemSelections();
  }

  clearItemSelections(): void {
    this.items.controls.forEach((item, index) => {
      item.patchValue({
        productId: '',
        productName: '',
        warehouseId: '',
        warehouseName: '',
        supplierId: '',
        supplierName: '',
        quantity: 1,
        unitPrice: 0,
        discount: 0,
        unitVAT: 0,
        totalVAT: 0,
        totalPrice: 0,
        maxQuantity: 0
      });
      this.itemWarehouseOptions[index] = [];
    });
  }

  onProductSelect(index: number): void {
    const item = this.items.at(index);
    const productId = item.get('productId')?.value;
    const branchId = this.salesOrderForm.get('branchId')?.value;

    if (!productId || !branchId) {
      return;
    }

    const selectedProduct = this.products.find(p => p.Id === productId);

    if (selectedProduct) {
      item.patchValue({
        productName: selectedProduct.ProductName,
        warehouseId: '',
        warehouseName: '',
        supplierId: '',
        supplierName: '',
        quantity: 1,
        unitPrice: selectedProduct.SellingPrice || selectedProduct.BuyingPrice || 0,
        unitVAT: selectedProduct.VAT || 0,
        maxQuantity: 0
      });

      this.loadStockAvailability(index, productId, branchId);
    }
  }

  loadStockAvailability(index: number, productId: string, branchId: string): void {
    this.isLoadingStock = true;
    this.currentLoadingIndex = index;
    this.itemWarehouseOptions[index] = [];

    this.salesOrderService.getStockAvailability(productId, branchId).subscribe({
      next: (response: any) => {
        const stockData = response.Result || response;

        if (stockData?.StockBySupplier && Array.isArray(stockData.StockBySupplier)) {
          const allWarehouses: WarehouseStock[] = [];

          stockData.StockBySupplier.forEach((supplier: any) => {
            if (supplier.StockByWarehouse && Array.isArray(supplier.StockByWarehouse)) {
              supplier.StockByWarehouse.forEach((warehouse: any) => {
                const availableQty = warehouse.PurchasedQuantity - warehouse.SoldQuantity;
                if (availableQty > 0) {
                  allWarehouses.push({
                    WarehouseId: warehouse.WarehouseId,
                    WarehouseName: warehouse.WarehouseName,
                    AvailableQuantity: availableQty,
                    SupplierId: supplier.SupplierId,
                    SupplierName: supplier.SupplierName
                  });
                }
              });
            }
          });

          // Remove duplicates by warehouse ID
          const uniqueWarehouses = allWarehouses.reduce((acc: WarehouseStock[], current) => {
            const existing = acc.find(w => w.WarehouseId === current.WarehouseId);
            if (!existing) {
              acc.push(current);
            } else {
              existing.AvailableQuantity += current.AvailableQuantity;
            }
            return acc;
          }, []);

          this.itemWarehouseOptions[index] = uniqueWarehouses;
        } else {
          this.itemWarehouseOptions[index] = [];
        }

        this.isLoadingStock = false;
        this.currentLoadingIndex = null;
      },
      error: () => {
        this.itemWarehouseOptions[index] = [];
        this.isLoadingStock = false;
        this.currentLoadingIndex = null;
      }
    });
  }

  onWarehouseSelect(index: number): void {
    const item = this.items.at(index);
    const warehouseId = item.get('warehouseId')?.value;

    if (!warehouseId) {
      item.patchValue({
        warehouseName: '',
        maxQuantity: 0,
        supplierId: '',
        supplierName: ''
      });
      this.calculateItemTotal(index);
      return;
    }

    const selectedWarehouse = this.itemWarehouseOptions[index]?.find(
      w => w.WarehouseId === warehouseId
    );

    if (selectedWarehouse) {
      item.patchValue({
        warehouseName: selectedWarehouse.WarehouseName,
        maxQuantity: selectedWarehouse.AvailableQuantity,
        quantity: Math.min(item.get('quantity')?.value || 1, selectedWarehouse.AvailableQuantity),
        supplierId: selectedWarehouse.SupplierId,
        supplierName: selectedWarehouse.SupplierName
      });

      const currentQty = item.get('quantity')?.value;
      if (currentQty > selectedWarehouse.AvailableQuantity) {
        item.get('quantity')?.setErrors({ max: true });
      } else {
        item.get('quantity')?.setErrors(null);
      }

      this.calculateItemTotal(index);
    }
  }

  addItem(): void {
    const itemForm = this.createItemFormGroup();
    this.items.push(itemForm);
    const newIndex = this.items.length - 1;
    this.itemWarehouseOptions[newIndex] = [];
  }

  removeItem(index: number): void {
    this.items.removeAt(index);

    const newOptions: { [index: number]: WarehouseStock[] } = {};
    Object.keys(this.itemWarehouseOptions).forEach(key => {
      const numKey = parseInt(key);
      if (numKey < index) {
        newOptions[numKey] = this.itemWarehouseOptions[numKey];
      } else if (numKey > index) {
        newOptions[numKey - 1] = this.itemWarehouseOptions[numKey];
      }
    });
    this.itemWarehouseOptions = newOptions;

    this.calculateTotals();
  }

  calculateItemTotal(index: number): void {
    const item = this.items.at(index);
    const quantity = item.get('quantity')?.value || 0;
    const unitPrice = item.get('unitPrice')?.value || 0;
    const discountPercent = item.get('discount')?.value || 0;
    const unitVAT = item.get('unitVAT')?.value || 0;

    const maxQty = item.get('maxQuantity')?.value;
    if (maxQty && quantity > maxQty) {
      item.get('quantity')?.setErrors({ max: true });
      return;
    }

    const lineTotal = quantity * unitPrice;
    const lineDiscount = (lineTotal * discountPercent) / 100;
    const totalVAT = quantity * unitVAT;
    const totalPrice = lineTotal - lineDiscount + totalVAT;

    item.patchValue({
      totalVAT: totalVAT,
      totalPrice: totalPrice
    }, { emitEvent: false });

    this.calculateTotals();
  }

  calculateTotals(): void {
    let subtotal = 0;
    let totalDiscount = 0;
    let totalVAT = 0;

    this.items.controls.forEach(item => {
      const quantity = item.get('quantity')?.value || 0;
      const unitPrice = item.get('unitPrice')?.value || 0;
      const discountPercent = item.get('discount')?.value || 0;
      const unitVAT = item.get('unitVAT')?.value || 0;

      const lineTotal = quantity * unitPrice;
      const lineDiscount = (lineTotal * discountPercent) / 100;

      subtotal += lineTotal;
      totalDiscount += lineDiscount;
      totalVAT += quantity * unitVAT;
    });

    const totalAmount = subtotal - totalDiscount + totalVAT;

    this.salesOrderForm.patchValue({
      subtotal: subtotal,
      totalDiscount: totalDiscount,
      totalVAT: totalVAT,
      totalAmount: totalAmount
    });

    this.updateBalance();
  }

  calculateSubtotal(): number {
    if (!this.items || this.items.length === 0) return 0;
    let subtotal = 0;
    this.items.controls.forEach(item => {
      subtotal += (item.get('quantity')?.value || 0) * (item.get('unitPrice')?.value || 0);
    });
    return subtotal;
  }

  calculateTotalDiscount(): number {
    if (!this.items || this.items.length === 0) return 0;
    let totalDiscount = 0;
    this.items.controls.forEach(item => {
      const quantity = item.get('quantity')?.value || 0;
      const unitPrice = item.get('unitPrice')?.value || 0;
      const discountPercent = item.get('discount')?.value || 0;
      totalDiscount += (quantity * unitPrice * discountPercent) / 100;
    });
    return totalDiscount;
  }

  calculateTotalVAT(): number {
    if (!this.items || this.items.length === 0) return 0;
    let totalVAT = 0;
    this.items.controls.forEach(item => {
      totalVAT += (item.get('quantity')?.value || 0) * (item.get('unitVAT')?.value || 0);
    });
    return totalVAT;
  }

  calculateBalanceDue(): string {
    const totalAmount = this.salesOrderForm.get('totalAmount')?.value || 0;
    const amountPaid = this.salesOrderForm.get('amountPaid')?.value || 0;
    return (totalAmount - amountPaid).toFixed(2);
  }

  updateBalance(): void {
    const amountPaid = this.salesOrderForm.get('amountPaid')?.value;
    const totalAmount = this.salesOrderForm.get('totalAmount')?.value;

    if (amountPaid > totalAmount) {
      this.salesOrderForm.get('amountPaid')?.setErrors({ exceededTotal: true });
    } else {
      const errors = this.salesOrderForm.get('amountPaid')?.errors;
      if (errors) {
        delete errors['exceededTotal'];
        this.salesOrderForm.get('amountPaid')?.setErrors(Object.keys(errors).length ? errors : null);
      }
    }
  }

  formatAmount(amount: number | undefined | null): string {
    if (amount === undefined || amount === null) return '0.00';
    return amount.toFixed(2);
  }

  cancelEdit(): void {
    if (this.salesOrderId) {
      this.router.navigate(['/product-sales/sales-order', this.salesOrderId]);
    } else {
      this.router.navigate(['/product-sales/sales-order']);
    }
  }

  saveSalesOrder(): void {
    if (this.salesOrderForm.invalid) {
      Object.keys(this.salesOrderForm.controls).forEach(key => {
        const control = this.salesOrderForm.get(key);
        control?.markAsTouched();
      });

      this.items.controls.forEach(item => {
        Object.keys((item as FormGroup).controls).forEach(key => {
          item.get(key)?.markAsTouched();
        });
      });

      const firstInvalidElement = document.querySelector('.ng-invalid');
      if (firstInvalidElement) {
        firstInvalidElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
      }
      return;
    }

    const formData = this.prepareFormData();

    if (this.isCreateMode) {
      this.salesOrderService.createSalesOrder(formData).subscribe({
        next: (response) => {
          this.router.navigate(['/product-sales/sales-order', response.Result.Id]);
        }
      });
    } else if (this.isEditMode && this.salesOrderId) {
      this.salesOrderService.updateSalesOrder(this.salesOrderId, formData).subscribe({
        next: () => {
          this.router.navigate(['/product-sales/sales-order', this.salesOrderId]);
        }
      });
    }
  }

  prepareFormData(): any {
    const formValue = this.salesOrderForm.getRawValue();

    const selectedCustomer = this.customers.find(c => c.Id === formValue.customerId);
    const selectedBranch = this.branches.find(b => b.Id === formValue.branchId);
    const selectedEmployee = this.employees.find(e => e.Id === formValue.employeeId);

    return {
      Id: this.salesOrderId,
      InvoiceNo: formValue.invoiceNo,
      OrderDate: formValue.orderDate,
      LastPaymentDate: formValue.lastPaymentDate,
      CustomerId: formValue.customerId,
      CustomerName: selectedCustomer?.CustomerName || '',
      BranchId: formValue.branchId,
      BranchName: selectedBranch?.BranchName || '',
      EmployeeId: formValue.employeeId,
      EmployeeName: selectedEmployee?.EmployeeName || '',
      TotalAmount: formValue.totalAmount,
      TotalDiscount: formValue.totalDiscount,
      AmountPaid: formValue.amountPaid,
      Notes: formValue.notes,
      SalesOrderDetails: formValue.items.map((item: any) => ({
        ProductId: item.productId,
        ProductName: item.productName,
        WareHouseId: item.warehouseId,
        WareHouseName: item.warehouseName,
        SupplierId: item.supplierId,
        SupplierName: item.supplierName,
        Quantity: item.quantity,
        UnitPrice: item.unitPrice,
        Discount: item.discount,
        UnitVAT: item.unitVAT,
        TotalVAT: item.totalVAT,
        TotalPrice: item.totalPrice
      }))
    };
  }

  printSalesOrder(): void {
    window.print();
  }

  downloadPDF(): void {
    if (!this.salesOrderId) {
      this.alertService.showErrorAlert('Error', 'No sales order ID found');
      return;
    }

    this.alertService.showInfoAlert('Info', 'Generating sales order report...');
    
    // Use the inventory reports service
    this.inventoryReportsService.getSalesOrderReport(
      this.salesOrderId,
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
          link.download = `SalesOrder_${this.salesOrderId}.pdf`;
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
  
}