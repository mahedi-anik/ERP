import { Component, OnInit, ViewChild, TemplateRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PageTitle } from "@app/components/page-title";
import { NgIcon } from '@ng-icons/core';
import { PdfViewerModule } from 'ng2-pdf-viewer';
import { NgbModal, NgbModalRef, NgbModalModule } from '@ng-bootstrap/ng-bootstrap';
import { InventoryReportsService } from '../inventory-reports-service';
import { AlertService } from '@core/services/alert.service';
import { BranchService } from '../../company/services/branch-service';
import { QueryRecordResponse } from '@core/models/query-response';
import { BranchSearchOption } from '../../company/types/branch';
import { ProductService } from '../../inventory-setup/services/product-service';
import { ProductSearchOption } from '../../inventory-setup/types/product';
import { SupplierService } from '../../product-purchase/services/supplier-service';
import { SupplierSearchOption } from '../../product-purchase/types/supplier';
import { CustomerService } from '../../crm/services/customer-service';
import { CustomerSearchOption } from '../../crm/types/customer';
import { EmployeeService } from '../../hrm/services/employee-service';
import { EmployeeSearchOption } from '../../hrm/types/employee';
import { WarehouseService } from '../../product-purchase/services/warehouse-service';
import { WarehouseSearchOption } from '../../product-purchase/types/warehouse';
import { ProductCategoryService } from '../../inventory-setup/services/product-category-service';
import { ProductCategorySearchOption } from '../../inventory-setup/types/product-category';
import { HttpErrorResponse } from '@angular/common/http';

export type ReportCategory = 'purchase' | 'sales' | 'stock';
export type ReportType = 
    // Purchase Reports
    'purchaseDateWise' | 'purchaseSupplierWise' | 'purchaseProductWise' |
    // Sales Reports
    'salesDateWise' | 'salesProductWise' | 'salesCustomerWise' | 'salesSalesmanWise' | 'salesSupplierWise' |
    // Stock Reports
    'stockAvailable' | 'stockLowAlert' | 'stockProfitMargin' | 'stockMovement' | 
    'stockSupplierWise' | 'stockTopSelling' | 'stockWarehouseWise' | 'stockPurchaseSalesComparison';

export interface ReportFilters {
    // Common filters
    branchId: string;
    fromDate: string;
    toDate: string;
    reportType: number; // 0=PDF, 1=Word, 2=Excel
    
    // Purchase/Sales filters
    productId: string;
    supplierId: string;
    customerId: string;
    salesmanId: string;
    categoryId: string;
    
    // Stock specific filters
    warehouseId: string;
    minimumStockThreshold: number;
    topCount: number;
    comparisonPeriod: number; // 0=Daily, 1=Monthly, 2=Quarterly, 3=Yearly
}

export interface FileResponse {
    bytes: string;
    reportName: string;
    reportType: string;
}

// Define proper types for API responses
interface Branch {
    Id: string;
    BranchName: string;
    IsActive: boolean;
}

interface Product {
    Id: string;
    ProductName: string;
    Code: string;
    IsActive: boolean;
}

interface Supplier {
    Id: string;
    SupplierName: string;
    IsActive: boolean;
}

interface Customer {
    Id: string;
    CustomerName: string;
    IsActive: boolean;
}

interface Employee {
    Id: string;
    EmployeeName: string;
    EmployeeType: string;
    IsActive: boolean;
}

interface Warehouse {
    Id: string;
    WarehouseName: string;
    IsActive: boolean;
}

interface Category {
    Id: string;
    CategoryName: string;
    IsActive: boolean;
}

@Component({
    selector: 'app-inventory-reports',
    standalone: true,
    imports: [CommonModule, FormsModule, PageTitle, NgIcon, PdfViewerModule, NgbModalModule],
    templateUrl: './inventory-reports.html',
    styleUrl: './inventory-reports.scss'
})
export class InventoryReports implements OnInit {
    @ViewChild('reportPreviewModal') reportPreviewModal!: TemplateRef<any>;
    
    // Report category selection
    selectedReportCategory: ReportCategory = 'purchase';
    
    // Report type selection
    selectedReportType: ReportType = 'purchaseDateWise';
    
    // Filters
    filters: ReportFilters = {
        branchId: '',
        supplierId: '',
        productId: '',
        customerId: '',
        salesmanId: '',
        categoryId: '',
        warehouseId: '',
        fromDate: '',
        toDate: '',
        reportType: 0,
        minimumStockThreshold: 10,
        topCount: 10,
        comparisonPeriod: 1 // Default Monthly
    };

    // Dropdown data
    branches: Branch[] = [];
    products: Product[] = [];
    suppliers: Supplier[] = [];
    customers: Customer[] = [];
    salesmen: Employee[] = [];
    warehouses: Warehouse[] = [];
    categories: Category[] = [];
    
    // State
    isLoading = false;
    reportData: QueryRecordResponse<FileResponse> | null = null;
    
    // PDF Viewer properties
    pdfData: string | null = null;
    currentPage = 1;
    totalPages = 0;
    zoom = 1.0;
    
    // Modal reference
    private modalRef: NgbModalRef | null = null;

    // Period options for Comparison Report
    periodOptions = [
        { value: 0, label: 'Daily' },
        { value: 1, label: 'Monthly' },
        { value: 2, label: 'Quarterly' },
        { value: 3, label: 'Yearly' }
    ];

    constructor(
        private inventoryReportsService: InventoryReportsService,
        private alertService: AlertService,
        private branchService: BranchService,
        private productService: ProductService,
        private supplierService: SupplierService,
        private customerService: CustomerService,
        private employeeService: EmployeeService,
        private warehouseService: WarehouseService,
        private categoryService: ProductCategoryService,
        private modalService: NgbModal
    ) { }

    ngOnInit(): void {
        this.loadBranches();
        this.loadProducts();
        this.loadSuppliers();
        this.loadCustomers();
        this.loadSalesmen();
        this.loadWarehouses();
        this.loadCategories();
        this.setDefaultDates();
    }

    setDefaultDates(): void {
        const today = new Date();
        const lastMonth = new Date();
        lastMonth.setMonth(today.getMonth() - 1);
        this.filters.fromDate = lastMonth.toISOString().split('T')[0];
        this.filters.toDate = today.toISOString().split('T')[0];
    }

    loadBranches(): void {
        const searchOption = new BranchSearchOption('BranchName', 'asc');
        this.branchService.getBranches(searchOption).subscribe({
            next: (response: any) => {
                this.branches = response.Records.filter((c: Branch) => c.IsActive === true);
                if (this.branches.length > 0 && !this.filters.branchId) {
                    this.filters.branchId = this.branches[0].Id;
                }
            },
            error: (err: HttpErrorResponse) => console.error('Error loading branches', err)
        });
    }

    loadProducts(): void {
        const searchOption = new ProductSearchOption('ProductName', 'asc');
        this.productService.getProducts(searchOption).subscribe({
            next: (response: any) => this.products = response.Records.filter((c: Product) => c.IsActive === true),
            error: (err: HttpErrorResponse) => console.error('Error loading products', err)
        });
    }

    loadSuppliers(): void {
        const searchOption = new SupplierSearchOption('SupplierName', 'asc');
        this.supplierService.getSuppliers(searchOption).subscribe({
            next: (response: any) => this.suppliers = response.Records.filter((c: Supplier) => c.IsActive === true),
            error: (err: HttpErrorResponse) => console.error('Error loading suppliers', err)
        });
    }

    loadCustomers(): void {
        const searchOption = new CustomerSearchOption('CustomerName', 'asc');
        this.customerService.getCustomers(searchOption).subscribe({
            next: (response: any) => this.customers = response.Records.filter((c: Customer) => c.IsActive === true),
            error: (err: HttpErrorResponse) => console.error('Error loading customers', err)
        });
    }

    loadSalesmen(): void {
        const searchOption = new EmployeeSearchOption('EmployeeName', 'asc');
        this.employeeService.getEmployees(searchOption).subscribe({
            next: (response: any) => {
                this.salesmen = response.Records.filter((c: Employee) => 
                    c.IsActive === true
                );
            },
            error: (err: HttpErrorResponse) => console.error('Error loading salesmen', err)
        });
    }

    loadWarehouses(): void {
        const searchOption = new WarehouseSearchOption('WarehouseName', 'asc');
        this.warehouseService.getWarehouses(searchOption).subscribe({
            next: (response: any) => this.warehouses = response.Records.filter((w: Warehouse) => w.IsActive === true),
            error: (err: HttpErrorResponse) => console.error('Error loading warehouses', err)
        });
    }

    loadCategories(): void {
        const searchOption = new ProductCategorySearchOption('CategoryName', 'asc');
        this.categoryService.getProductCategories(searchOption).subscribe({
            next: (response: any) => this.categories = response.Records.filter((c: Category) => c.IsActive === true),
            error: (err: HttpErrorResponse) => console.error('Error loading categories', err)
        });
    }

    // Report category change handler
    onReportCategoryChange(): void {
        // Reset report type to default for the category
        if (this.selectedReportCategory === 'purchase') {
            this.selectedReportType = 'purchaseDateWise';
        } else if (this.selectedReportCategory === 'sales') {
            this.selectedReportType = 'salesDateWise';
        } else {
            this.selectedReportType = 'stockAvailable';
        }
        this.resetFilters();
    }

    // Report type change handler
    onReportTypeChange(): void {
        this.resetFilters();
    }

    resetFilters(): void {
        this.filters.supplierId = '';
        this.filters.productId = '';
        this.filters.customerId = '';
        this.filters.salesmanId = '';
        this.filters.warehouseId = '';
        this.filters.categoryId = '';
        // Reset stock-specific filters to defaults
        this.filters.minimumStockThreshold = 10;
        this.filters.topCount = 10;
        this.filters.comparisonPeriod = 1;
    }

    // Get report title
    getReportTitle(): string {
        if (this.selectedReportCategory === 'purchase') {
            switch (this.selectedReportType) {
                case 'purchaseDateWise': return 'Date Wise Product Purchase Report';
                case 'purchaseSupplierWise': return 'Supplier Wise Purchase Report';
                case 'purchaseProductWise': return 'Product Wise Purchase Report';
                default: return 'Purchase Report';
            }
        } else if (this.selectedReportCategory === 'sales') {
            switch (this.selectedReportType) {
                case 'salesDateWise': return 'Date Wise Product Sales Report';
                case 'salesProductWise': return 'Product Wise Sales Report';
                case 'salesCustomerWise': return 'Customer Wise Sales Report';
                case 'salesSalesmanWise': return 'Salesman Wise Sales Report';
                case 'salesSupplierWise': return 'Supplier Wise Sales Report';
                default: return 'Sales Report';
            }
        } else {
            switch (this.selectedReportType) {
                case 'stockAvailable': return 'Available Stock Report';
                case 'stockLowAlert': return 'Low Stock Alert Report';
                case 'stockProfitMargin': return 'Profit Margin Report';
                case 'stockMovement': return 'Stock Movement Report';
                case 'stockSupplierWise': return 'Supplier Wise Available Stock Report';
                case 'stockTopSelling': return 'Top Selling Products Report';
                case 'stockWarehouseWise': return 'Warehouse Wise Available Stock Report';
                case 'stockPurchaseSalesComparison': return 'Purchase vs Sales Comparison Report';
                default: return 'Stock Report';
            }
        }
    }

    // Get dynamic label for filter
    getDynamicFilterLabel(): string {
        if (this.selectedReportCategory === 'purchase') {
            switch (this.selectedReportType) {
                case 'purchaseSupplierWise': return 'Supplier';
                case 'purchaseProductWise': return 'Product';
                default: return '';
            }
        } else if (this.selectedReportCategory === 'sales') {
            switch (this.selectedReportType) {
                case 'salesCustomerWise': return 'Customer';
                case 'salesSalesmanWise': return 'Salesman';
                case 'salesSupplierWise': return 'Supplier';
                case 'salesProductWise': return 'Product';
                default: return '';
            }
        } else {
            switch (this.selectedReportType) {
                case 'stockSupplierWise': return 'Supplier';
                case 'stockWarehouseWise': return 'Warehouse';
                case 'stockProfitMargin':
                case 'stockMovement':
                case 'stockPurchaseSalesComparison':
                    return 'Product';
                case 'stockLowAlert':
                    return 'Warehouse';
                default: return '';
            }
        }
    }

    // Get dynamic filter options
    getDynamicFilterOptions(): any[] {
        const label = this.getDynamicFilterLabel();
        if (label === 'Supplier') return this.suppliers;
        if (label === 'Product') return this.products;
        if (label === 'Customer') return this.customers;
        if (label === 'Salesman') return this.salesmen;
        if (label === 'Warehouse') return this.warehouses;
        return [];
    }

    // Get dynamic filter value
    getDynamicFilterValue(): string {
        const label = this.getDynamicFilterLabel();
        if (label === 'Supplier') return this.filters.supplierId;
        if (label === 'Product') return this.filters.productId;
        if (label === 'Customer') return this.filters.customerId;
        if (label === 'Salesman') return this.filters.salesmanId;
        if (label === 'Warehouse') return this.filters.warehouseId;
        return '';
    }

    // Set dynamic filter value
    setDynamicFilterValue(value: string): void {
        const label = this.getDynamicFilterLabel();
        if (label === 'Supplier') this.filters.supplierId = value;
        if (label === 'Product') this.filters.productId = value;
        if (label === 'Customer') this.filters.customerId = value;
        if (label === 'Salesman') this.filters.salesmanId = value;
        if (label === 'Warehouse') this.filters.warehouseId = value;
    }

    // Check if dynamic filter should be shown
    showDynamicFilter(): boolean {
        if (this.selectedReportCategory === 'purchase') {
            return this.selectedReportType === 'purchaseSupplierWise' || 
                   this.selectedReportType === 'purchaseProductWise';
        } else if (this.selectedReportCategory === 'sales') {
            return this.selectedReportType === 'salesCustomerWise' || 
                   this.selectedReportType === 'salesSalesmanWise' || 
                   this.selectedReportType === 'salesSupplierWise' || 
                   this.selectedReportType === 'salesProductWise';
        } else {
            return this.selectedReportType === 'stockSupplierWise' || 
                   this.selectedReportType === 'stockWarehouseWise' ||
                   this.selectedReportType === 'stockLowAlert' ||
                   this.selectedReportType === 'stockProfitMargin' ||
                   this.selectedReportType === 'stockMovement' ||
                   this.selectedReportType === 'stockPurchaseSalesComparison';
        }
    }

    // Check if threshold field should be shown (for Low Stock Alert Report)
    showThresholdField(): boolean {
        return this.selectedReportCategory === 'stock' && this.selectedReportType === 'stockLowAlert';
    }

    // Check if top count field should be shown (for Top Selling Products Report)
    showTopCountField(): boolean {
        return this.selectedReportCategory === 'stock' && this.selectedReportType === 'stockTopSelling';
    }

    // Check if period field should be shown (for Purchase vs Sales Comparison Report)
    showPeriodField(): boolean {
        return this.selectedReportCategory === 'stock' && this.selectedReportType === 'stockPurchaseSalesComparison';
    }

    // Check if category filter should be shown (for Purchase vs Sales Comparison Report)
    showCategoryFilter(): boolean {
        return this.selectedReportCategory === 'stock' && this.selectedReportType === 'stockPurchaseSalesComparison';
    }

    // Get category filter options
    getCategoryOptions(): Category[] {
        return this.categories;
    }

    // Check if date range should be shown
    showDateRange(): boolean {
        if (this.selectedReportCategory === 'stock') {
            // These stock reports don't require date range
            const noDateReports = ['stockAvailable', 'stockLowAlert', 'stockSupplierWise', 'stockWarehouseWise'];
            return !noDateReports.includes(this.selectedReportType);
        }
        return true;
    }

    // Validate dates and branch
    validateForm(): boolean {
        if (!this.filters.branchId) {
            this.alertService.showErrorAlert('Validation Error', 'Please select a Branch');
            return false;
        }
        
        if (this.showDateRange()) {
            if (!this.filters.fromDate || !this.filters.toDate) {
                this.alertService.showErrorAlert('Validation Error', 'Please select both From Date and To Date');
                return false;
            }
            
            const fromDateObj = new Date(this.filters.fromDate);
            const toDateObj = new Date(this.filters.toDate);
            if (fromDateObj > toDateObj) {
                this.alertService.showErrorAlert('Validation Error', 'From Date must be less than or equal to To Date');
                return false;
            }
        }
        
        // Validate threshold for low stock report
        if (this.showThresholdField() && this.filters.minimumStockThreshold <= 0) {
            this.alertService.showErrorAlert('Validation Error', 'Minimum stock threshold must be greater than 0');
            return false;
        }
        
        // Validate top count for top selling products
        if (this.showTopCountField() && (this.filters.topCount <= 0 || this.filters.topCount > 100)) {
            this.alertService.showErrorAlert('Validation Error', 'Top count must be between 1 and 100');
            return false;
        }
        
        // Validate supplier for supplier wise stock report
        if (this.selectedReportType === 'stockSupplierWise' && !this.filters.supplierId) {
            this.alertService.showErrorAlert('Validation Error', 'Please select a Supplier');
            return false;
        }
        
        // Validate warehouse for warehouse wise stock report
        if (this.selectedReportType === 'stockWarehouseWise' && !this.filters.warehouseId) {
            this.alertService.showErrorAlert('Validation Error', 'Please select a Warehouse');
            return false;
        }
        
        return true;
    }

    // Main search method that calls appropriate API
    onSearch(): void {
        if (!this.validateForm()) return;

        this.isLoading = true;
        this.reportData = null;
        this.pdfData = null;

        const fromDate = new Date(this.filters.fromDate);
        const toDate = new Date(this.filters.toDate);
        const branchId = this.filters.branchId;
        const reportTypeNum = this.filters.reportType;

        let apiCall: any;

        if (this.selectedReportCategory === 'purchase') {
            apiCall = this.getPurchaseApiCall(branchId, fromDate, toDate, reportTypeNum);
        } else if (this.selectedReportCategory === 'sales') {
            apiCall = this.getSalesApiCall(branchId, fromDate, toDate, reportTypeNum);
        } else {
            apiCall = this.getStockApiCall(branchId, fromDate, toDate, reportTypeNum);
        }

        if (!apiCall) {
            this.isLoading = false;
            return;
        }

        apiCall.subscribe({
            next: (response: any) => {
                this.isLoading = false;
                this.handleApiResponse(response);
            },
            error: (error: HttpErrorResponse) => {
                console.error('Error generating report:', error);
                this.alertService.showErrorAlert('Error', error.message || 'An error occurred while generating the report');
                this.isLoading = false;
            }
        });
    }

    private getPurchaseApiCall(branchId: string, fromDate: Date, toDate: Date, reportTypeNum: number): any {
        switch (this.selectedReportType) {
            case 'purchaseDateWise':
                return this.inventoryReportsService.getDateWiseProductPurchaseReport(
                    branchId, fromDate, toDate, reportTypeNum
                );
            
            case 'purchaseSupplierWise':
                const supplierId = this.filters.supplierId?.trim() || undefined;
                return this.inventoryReportsService.getSupplierDateWiseProductPurchaseReport(
                    branchId, supplierId, fromDate, toDate, reportTypeNum
                );
            
            case 'purchaseProductWise':
                const productId = this.filters.productId?.trim() || undefined;
                return this.inventoryReportsService.getProductDateWisePurchaseReport(
                    branchId, productId, fromDate, toDate, reportTypeNum
                );
            
            default:
                return null;
        }
    }

    private getSalesApiCall(branchId: string, fromDate: Date, toDate: Date, reportTypeNum: number): any {
        switch (this.selectedReportType) {
            case 'salesDateWise':
                return this.inventoryReportsService.getDateWiseProductSalesReport(
                    branchId, fromDate, toDate, reportTypeNum
                );
            
            case 'salesProductWise':
                const productId = this.filters.productId?.trim() || undefined;
                return this.inventoryReportsService.getProductDateWiseSalesReport(
                    branchId, productId, fromDate, toDate, reportTypeNum
                );
            
            case 'salesCustomerWise':
                const customerId = this.filters.customerId?.trim() || undefined;
                return this.inventoryReportsService.getCustomerDateWiseProductSalesReport(
                    branchId, customerId, fromDate, toDate, reportTypeNum
                );
            
            case 'salesSalesmanWise':
                const salesmanId = this.filters.salesmanId?.trim() || undefined;
                return this.inventoryReportsService.getSalesmanDateWiseProductSalesReport(
                    branchId, salesmanId, fromDate, toDate, reportTypeNum
                );
            
            case 'salesSupplierWise':
                const supplierId = this.filters.supplierId?.trim() || undefined;
                return this.inventoryReportsService.getSupplierDateWiseProductSalesReport(
                    branchId, supplierId, fromDate, toDate, reportTypeNum
                );
            
            default:
                return null;
        }
    }

    private getStockApiCall(branchId: string, fromDate: Date, toDate: Date, reportTypeNum: number): any {
        switch (this.selectedReportType) {
            case 'stockAvailable':
                return this.inventoryReportsService.getAvailableStockReport(
                    branchId, reportTypeNum
                );
            
            case 'stockLowAlert':
                const warehouseId = this.filters.warehouseId?.trim() || undefined;
                return this.inventoryReportsService.getLowStockAlertReport(
                    branchId, warehouseId, this.filters.minimumStockThreshold, reportTypeNum
                );
            
            case 'stockProfitMargin':
                const profitWarehouseId = this.filters.warehouseId?.trim() || undefined;
                const profitProductId = this.filters.productId?.trim() || undefined;
                return this.inventoryReportsService.getProfitMarginReport(
                    branchId, profitWarehouseId, profitProductId, fromDate, toDate, reportTypeNum
                );
            
            case 'stockMovement':
                const movementWarehouseId = this.filters.warehouseId?.trim() || undefined;
                const movementProductId = this.filters.productId?.trim() || undefined;
                return this.inventoryReportsService.getStockMovementReport(
                    branchId, movementWarehouseId, movementProductId, fromDate, toDate, reportTypeNum
                );
            
            case 'stockSupplierWise':
                const supplierId = this.filters.supplierId;
                if (!supplierId) return null;
                return this.inventoryReportsService.getSupplierWiseAvailableStockReport(
                    branchId, supplierId, reportTypeNum
                );
            
            case 'stockTopSelling':
                const topWarehouseId = this.filters.warehouseId?.trim() || undefined;
                return this.inventoryReportsService.getTopSellingProductsReport(
                    branchId, topWarehouseId, fromDate, toDate, this.filters.topCount, reportTypeNum
                );
            
            case 'stockWarehouseWise':
                const whId = this.filters.warehouseId;
                if (!whId) return null;
                return this.inventoryReportsService.getWarehouseWiseAvailableStockReport(
                    branchId, whId, reportTypeNum
                );
            
            case 'stockPurchaseSalesComparison':
                const compWarehouseId = this.filters.warehouseId?.trim() || undefined;
                const compProductId = this.filters.productId?.trim() || undefined;
                const compCategoryId = this.filters.categoryId?.trim() || undefined;
                return this.inventoryReportsService.getPurchaseSalesComparisonReport(
                    branchId, compWarehouseId, compProductId, compCategoryId, 
                    fromDate, toDate, this.filters.comparisonPeriod, reportTypeNum
                );
            
            default:
                return null;
        }
    }

    private handleApiResponse(response: any): void {
        // Handle PDF blob response (reportType 0)
        if (this.filters.reportType === 0 && response instanceof Blob) {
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

            const blobUrl = URL.createObjectURL(response);
            this.pdfData = blobUrl;
            this.currentPage = 1;
            this.totalPages = 0;

            this.reportData = {
                IsSuccess: true,
                Result: {
                    bytes: '',
                    reportName: `${this.getReportTitle().replace(/\s/g, '')}_${this.filters.fromDate}_${this.filters.toDate}.pdf`,
                    reportType: 'PDF'
                },
                Errors: { Errors: [] },
                RequestUri: ''
            };

            this.alertService.showSuccessAlert('Success', 'PDF report generated successfully');
            this.openPreviewModal();
        }
        // Handle Word/Excel JSON response
        else if (response.IsSuccess && response.Result) {
            this.reportData = response;
            this.alertService.showSuccessAlert('Success', `${this.getReportTypeName()} report generated successfully`);
            this.openPreviewModal();
        }
        else {
            const errorMessage = response.Errors?.Errors?.join(', ') || 'Failed to generate report';
            this.alertService.showErrorAlert('Error', errorMessage);
        }
    }

    // Open modal preview
    openPreviewModal(): void {
        this.modalRef = this.modalService.open(this.reportPreviewModal, {
            size: 'xl',
            centered: true,
            backdrop: 'static',
            scrollable: true
        });
    }

    // Close modal
    closeModal(): void {
        if (this.modalRef) {
            this.modalRef.close();
            this.modalRef = null;
        }
    }

    // Download from modal or button
    onDownload(): void {
        if (this.filters.reportType === 0 && this.pdfData) {
            const link = document.createElement('a');
            link.href = this.pdfData;
            link.download = `${this.getReportTitle().replace(/\s/g, '')}_${this.filters.fromDate}_${this.filters.toDate}.pdf`;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            this.alertService.showSuccessAlert('Success', 'PDF downloaded successfully');
            return;
        }

        if (!this.reportData?.Result?.bytes) {
            this.alertService.showErrorAlert('Error', 'No data to download');
            return;
        }

        const { bytes, reportName } = this.reportData.Result;
        const mimeType = this.getMimeType(this.filters.reportType);
        const blob = this.base64ToBlob(bytes, mimeType);
        const downloadUrl = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = downloadUrl;
        link.download = reportName;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(downloadUrl);

        this.alertService.showSuccessAlert('Success', `${this.getReportTypeName()} downloaded successfully`);
    }

    // Helper methods
    base64ToBlob(base64: string, mimeType: string): Blob {
        let cleanBase64 = base64;
        if (base64.includes(',')) {
            cleanBase64 = base64.split(',')[1];
        }
        const byteCharacters = atob(cleanBase64);
        const byteNumbers = new Array(byteCharacters.length);
        for (let i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i] = byteCharacters.charCodeAt(i);
        }
        const byteArray = new Uint8Array(byteNumbers);
        return new Blob([byteArray], { type: mimeType });
    }

    getMimeType(reportType: number): string {
        switch (reportType) {
            case 0: return 'application/pdf';
            case 1: return 'application/msword';
            case 2: return 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet';
            default: return 'application/octet-stream';
        }
    }

    getReportTypeName(): string {
        switch (this.filters.reportType) {
            case 0: return 'PDF';
            case 1: return 'Word';
            case 2: return 'Excel';
            default: return 'Report';
        }
    }

    // PDF Viewer Methods
    afterLoadComplete(pdf: any): void {
        this.totalPages = pdf.numPages;
    }

    goToPrevPage(): void {
        if (this.currentPage > 1) this.currentPage--;
    }

    goToNextPage(): void {
        if (this.currentPage < this.totalPages) this.currentPage++;
    }

    goToPage(page: number): void {
        const pageNum = Number(page);
        if (!isNaN(pageNum) && pageNum >= 1 && pageNum <= this.totalPages) {
            this.currentPage = pageNum;
        }
    }

    zoomIn(): void {
        this.zoom = Math.min(3, this.zoom + 0.2);
    }

    zoomOut(): void {
        this.zoom = Math.max(0.5, this.zoom - 0.2);
    }

    zoomFit(): void {
        this.zoom = 1.0;
    }
}