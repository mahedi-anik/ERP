using Application.DataModel.Context;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services.IImplementations;

public class StockQueryService(
     ApplicationDbContext dbContext
    ) : IStockQueryService
{

    public async Task<StockAvailabilityResponse> GetStockAvailability(string productId, string branchId)
    {
        // Get all purchase orders for this product in this branch
        var purchaseDetails = await dbContext.PurchaseOrderDetails
            .Include(pod => pod.PurchaseOrder)
                .ThenInclude(po => po.Supplier)
            .Include(pod => pod.PurchaseOrder)
                .ThenInclude(po => po.Warehouse)
            .Include(pod => pod.Product)
            .Where(pod => pod.ProductId == productId
                         && pod.PurchaseOrder.BranchId == branchId)
            .ToListAsync();

        // Get all sales orders for this product in this branch
        var salesDetails = await dbContext.SalesOrderDetails
            .Include(sod => sod.SalesOrder)
                .ThenInclude(so => so.Customer)
            .Include(sod => sod.Warehouse)
            .Include(sod => sod.Supplier)
            .Where(sod => sod.ProductId == productId
                         && sod.SalesOrder.BranchId == branchId)
            .ToListAsync();

        var product = await dbContext.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        var branch = await dbContext.Branches
            .FirstOrDefaultAsync(b => b.Id == branchId);

        // Group purchases by supplier
        var stockBySupplier = purchaseDetails
            .GroupBy(pod => pod.PurchaseOrder.SupplierId)
            .Select(supplierGroup => new StockDetailBySupplier
            {
                SupplierId = supplierGroup.Key,
                SupplierName = supplierGroup.First().PurchaseOrder.Supplier?.SupplierName,
                PurchasedQuantity = supplierGroup.Sum(pod => (decimal)pod.Quantity),
                SoldQuantity = (decimal)salesDetails
                    .Where(sod => sod.SupplierId == supplierGroup.Key)
                    .Sum(sod => sod.Quantity),
                StockByWarehouse = supplierGroup
                    .GroupBy(pod => pod.PurchaseOrder.WarehouseId)
                    .Select(warehouseGroup => new StockDetailByWarehouse
                    {
                        WarehouseId = warehouseGroup.Key,
                        WarehouseName = warehouseGroup.First().PurchaseOrder.Warehouse?.WarehouseName,
                        PurchasedQuantity = (decimal)warehouseGroup.Sum(pod => pod.Quantity),
                        SoldQuantity = (decimal)salesDetails
                            .Where(sod => sod.SupplierId == supplierGroup.Key
                                       && sod.WareHouseId == warehouseGroup.Key)
                            .Sum(sod => sod.Quantity),
                        PurchaseOrders = warehouseGroup.Select(pod => new PurchaseOrderStockInfo
                        {
                            PurchaseOrderId = pod.PurchaseOrderId,
                            ChallanNo = pod.PurchaseOrder.ChallanNo,
                            OrderDate = pod.PurchaseOrder.OrderDate,
                            SupplierId = pod.PurchaseOrder.SupplierId,
                            SupplierName = pod.PurchaseOrder.Supplier?.SupplierName,
                            WarehouseId = pod.PurchaseOrder.WarehouseId,
                            WarehouseName = pod.PurchaseOrder.Warehouse?.WarehouseName,
                            Quantity = pod.Quantity,
                            UnitPrice = pod.UnitPrice ?? 0,
                            TotalPrice = pod.TotalPrice ?? 0
                        }).ToList(),
                        SalesOrders = salesDetails
                            .Where(sod => sod.SupplierId == supplierGroup.Key
                                       && sod.WareHouseId == warehouseGroup.Key)
                            .Select(sod => new SalesOrderStockInfo
                            {
                                SalesOrderId = sod.SalesOrderId,
                                InvoiceNo = sod.SalesOrder.InvoiceNo,
                                OrderDate = sod.SalesOrder.OrderDate,
                                CustomerId = sod.SalesOrder.CustomerId,
                                CustomerName = sod.SalesOrder.Customer?.CustomerName,
                                WarehouseId = sod.WareHouseId,
                                WarehouseName = sod.Warehouse?.WarehouseName,
                                Quantity = sod.Quantity,
                                UnitPrice = sod.UnitPrice,
                                TotalPrice = sod.TotalPrice
                            }).ToList()
                    }).ToList()
            }).ToList();

        return new StockAvailabilityResponse
        {
            ProductId = productId,
            ProductName = product?.ProductName,
            ProductCode = product?.Code,
            BranchId = branchId,
            BranchName = branch?.BranchName,
            TotalPurchasedQuantity = (decimal)purchaseDetails.Sum(pod => pod.Quantity),
            TotalSoldQuantity = (decimal)salesDetails.Sum(sod => sod.Quantity),
            StockBySupplier = stockBySupplier
        };
    }

    public async Task<List<StockAvailabilityResponse>> GetAllStocksByBranch(string branchId)
    {
        var products = await dbContext.Products.ToListAsync();
        var stockList = new List<StockAvailabilityResponse>();

        foreach (var product in products)
        {
            var stock = await GetStockAvailability(product.Id, branchId);
            if (stock.TotalPurchasedQuantity > 0 || stock.TotalSoldQuantity > 0)
            {
                stockList.Add(stock);
            }
        }

        return stockList;
    }

    public async Task<List<StockAvailabilityResponse>> GetLowStockProducts(string branchId, int threshold = 10)
    {
        var products = await dbContext.Products.ToListAsync();
        var lowStockList = new List<StockAvailabilityResponse>();

        foreach (var product in products)
        {
            var stock = await GetStockAvailability(product.Id, branchId);
            if (stock.TotalAvailableQuantity <= threshold && stock.TotalAvailableQuantity > 0)
            {
                lowStockList.Add(stock);
            }
        }

        return lowStockList;
    }

    public async Task<Dictionary<string, decimal>> GetProductStockBySupplier(string productId, string branchId)
    {
        var purchaseDetails = await dbContext.PurchaseOrderDetails
            .Include(pod => pod.PurchaseOrder)
            .Where(pod => pod.ProductId == productId
                         && pod.PurchaseOrder.BranchId == branchId)
            .ToListAsync();

        var salesDetails = await dbContext.SalesOrderDetails
            .Include(sod => sod.SalesOrder)
            .Where(sod => sod.ProductId == productId
                         && sod.SalesOrder.BranchId == branchId)
            .ToListAsync();

        return purchaseDetails
            .GroupBy(pod => pod.PurchaseOrder.SupplierId)
            .ToDictionary(
                g => g.Key,
                g => (decimal)(g.Sum(pod => pod.Quantity) -
                     salesDetails.Where(sod => sod.SupplierId == g.Key).Sum(sod => sod.Quantity))
            );
    }

    public async Task<bool> ValidateStockForSalesOrder(string productId, string branchId, string warehouseId, int requestedQuantity)
    {
        var purchaseDetails = await dbContext.PurchaseOrderDetails
            .Include(pod => pod.PurchaseOrder)
            .Where(pod => pod.ProductId == productId
                         && pod.PurchaseOrder.BranchId == branchId
                         && pod.PurchaseOrder.WarehouseId == warehouseId)
            .SumAsync(pod => (decimal?)pod.Quantity) ?? 0;

        var salesDetails = await dbContext.SalesOrderDetails
            .Include(sod => sod.SalesOrder)
            .Where(sod => sod.ProductId == productId
                         && sod.SalesOrder.BranchId == branchId
                         && sod.WareHouseId == warehouseId)
            .SumAsync(sod => (decimal?)sod.Quantity) ?? 0;

        var availableStock = purchaseDetails - salesDetails;
        return availableStock >= requestedQuantity;
    }
}