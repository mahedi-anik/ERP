import { Injectable } from '@angular/core';
import { ApiService } from '../../core/services/api.service';
import { Observable } from 'rxjs';
import { QueryRecordResponse } from '../../core/models/query-response';

@Injectable({
    providedIn: 'root'
})
export class InventoryReportsService {
    constructor(
        private apiService: ApiService
    ) { }

    // ==================== PURCHASE REPORTS ====================

     getPurchaseOrderReport(
        purchaseOrderId: string,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const formattedFromDate = this.formatDate(fromDate);
        const formattedToDate = this.formatDate(toDate);

        const params: any = {
            FromDate: formattedFromDate,
            ToDate: formattedToDate,
            ReportType: reportType
        };

        if (purchaseOrderId && purchaseOrderId.trim() !== '') {
            params.PurchaseOrderId = purchaseOrderId.trim();
        }

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetPurchaseOrderReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetPurchaseOrderReport', params);
    }
    
    getDateWiseProductPurchaseReport(
        branchId: string,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const formattedFromDate = this.formatDate(fromDate);
        const formattedToDate = this.formatDate(toDate);

        const params: any = {
            FromDate: formattedFromDate,
            ToDate: formattedToDate,
            ReportType: reportType
        };

        if (branchId && branchId.trim() !== '') {
            params.BranchId = branchId;
        }

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetDateWiseProductPurchaseReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetDateWiseProductPurchaseReport', params);
    }

    getSupplierDateWiseProductPurchaseReport(
        branchId: string | null | undefined,
        supplierId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (branchId?.trim()) params.BranchId = branchId.trim();
        if (supplierId?.trim()) params.SupplierId = supplierId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetSupplierDateWiseProductPurchaseReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetSupplierDateWiseProductPurchaseReport', params);
    }

    getProductDateWisePurchaseReport(
        branchId: string | null | undefined,
        productId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (branchId?.trim()) params.BranchId = branchId.trim();
        if (productId?.trim()) params.ProductId = productId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetProductDateWisePurchaseReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetProductDateWisePurchaseReport', params);
    }

    // ==================== SALES REPORTS ====================
    getSalesOrderReport(
        salesOrderId: string,
        reportType: number = 0
    ): Observable<any> {
        const params: any = {
            SalesOrderId: salesOrderId.trim(),
            ReportType: reportType
        };

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetSalesOrderReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetSalesOrderReport', params);
    }

    getDateWiseProductSalesReport(
        branchId: string,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const formattedFromDate = this.formatDate(fromDate);
        const formattedToDate = this.formatDate(toDate);

        const params: any = {
            FromDate: formattedFromDate,
            ToDate: formattedToDate,
            ReportType: reportType
        };

        if (branchId && branchId.trim() !== '') {
            params.BranchId = branchId;
        }

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetDateWiseProductSalesReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetDateWiseProductSalesReport', params);
    }

    getSupplierDateWiseProductSalesReport(
        branchId: string | null | undefined,
        supplierId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (branchId?.trim()) params.BranchId = branchId.trim();
        if (supplierId?.trim()) params.SupplierId = supplierId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetSupplierDateWiseProductSalesReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetSupplierDateWiseProductSalesReport', params);
    }

    getProductDateWiseSalesReport(
        branchId: string | null | undefined,
        productId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (branchId?.trim()) params.BranchId = branchId.trim();
        if (productId?.trim()) params.ProductId = productId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetProductDateWiseSalesReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetProductDateWiseSalesReport', params);
    }

    getSalesmanDateWiseProductSalesReport(
        branchId: string | null | undefined,
        salesmanId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (branchId?.trim()) params.BranchId = branchId.trim();
        if (salesmanId?.trim()) params.SalesmanId = salesmanId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetSalesmanDateWiseProductSalesReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetSalesmanDateWiseProductSalesReport', params);
    }

    getCustomerDateWiseProductSalesReport(
        branchId: string | null | undefined,
        customerId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (branchId?.trim()) params.BranchId = branchId.trim();
        if (customerId?.trim()) params.CustomerId = customerId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetCustomerDateWiseProductSalesReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetCustomerDateWiseProductSalesReport', params);
    }

    // ==================== STOCK REPORTS ====================

    /**
     * 1. Available Stock Report
     * Shows current stock levels for all products in a branch
     */
    getAvailableStockReport(
        branchId: string,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            ReportType: reportType
        };

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetAvailableStockReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetAvailableStockReport', params);
    }

    /**
     * 2. Low Stock Alert Report
     * Shows products with stock below the minimum threshold
     */
    getLowStockAlertReport(
        branchId: string,
        warehouseId: string | null | undefined,
        minimumStockThreshold: number,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            MinimumStockThreshold: minimumStockThreshold,
            ReportType: reportType
        };

        if (warehouseId?.trim()) params.WarehouseId = warehouseId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetLowStockAlertReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetLowStockAlertReport', params);
    }

    /**
     * 3. Profit Margin Report
     * Shows profit margins for products sold in a date range
     */
    getProfitMarginReport(
        branchId: string,
        warehouseId: string | null | undefined,
        productId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (warehouseId?.trim()) params.WarehouseId = warehouseId.trim();
        if (productId?.trim()) params.ProductId = productId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetProfitMarginReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetProfitMarginReport', params);
    }

    /**
     * 4. Stock Movement Report
     * Shows all stock movements (purchases, sales, returns) in a date range
     */
    getStockMovementReport(
        branchId: string,
        warehouseId: string | null | undefined,
        productId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            ReportType: reportType
        };

        if (warehouseId?.trim()) params.WarehouseId = warehouseId.trim();
        if (productId?.trim()) params.ProductId = productId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetStockMovementReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetStockMovementReport', params);
    }

    /**
     * 5. Supplier Wise Available Stock Report
     * Shows current stock levels grouped by supplier
     */
    getSupplierWiseAvailableStockReport(
        branchId: string,
        supplierId: string,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            SupplierId: supplierId,
            ReportType: reportType
        };

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetSupplierWiseAvailableStockReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetSupplierWiseAvailableStockReport', params);
    }

    /**
     * 6. Top Selling Products Report
     * Shows the best selling products in a date range
     */
    getTopSellingProductsReport(
        branchId: string,
        warehouseId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        topCount: number,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            TopCount: topCount,
            ReportType: reportType
        };

        if (warehouseId?.trim()) params.WarehouseId = warehouseId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetTopSellingProductsReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetTopSellingProductsReport', params);
    }

    /**
     * 7. Warehouse Wise Available Stock Report
     * Shows current stock levels for a specific warehouse
     */
    getWarehouseWiseAvailableStockReport(
        branchId: string,
        warehouseId: string,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            WarehouseId: warehouseId,
            ReportType: reportType
        };

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetWarehouseWiseAvailableStockReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetWarehouseWiseAvailableStockReport', params);
    }

    /**
     * 8. Purchase vs Sales Comparison Report
     * Compares purchase and sales data over time periods
     * Period: 0=Daily, 1=Monthly, 2=Quarterly, 3=Yearly
     */
    getPurchaseSalesComparisonReport(
        branchId: string,
        warehouseId: string | null | undefined,
        productId: string | null | undefined,
        categoryId: string | null | undefined,
        fromDate: Date,
        toDate: Date,
        period: number,
        reportType: number
    ): Observable<any> {
        const params: any = {
            BranchId: branchId,
            FromDate: this.formatDate(fromDate),
            ToDate: this.formatDate(toDate),
            Period: period,
            ReportType: reportType
        };

        if (warehouseId?.trim()) params.WarehouseId = warehouseId.trim();
        if (productId?.trim()) params.ProductId = productId.trim();
        if (categoryId?.trim()) params.CategoryId = categoryId.trim();

        if (reportType === 0) {
            return this.apiService.getFile('Report/GetPurchaseSalesComparisonReport', params);
        }
        return this.apiService.get<QueryRecordResponse<any>>('Report/GetPurchaseSalesComparisonReport', params);
    }

    // ==================== HELPER METHODS ====================

    private formatDate(date: Date): string {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    }
}