namespace InventoryManagement.Application.DTOs.Response;

public class StockAvailabilityResponse
{
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductCode { get; set; }
    public string BranchId { get; set; }
    public string BranchName { get; set; }
    public decimal TotalPurchasedQuantity { get; set; }
    public decimal TotalSoldQuantity { get; set; }
    public decimal TotalAvailableQuantity => TotalPurchasedQuantity - TotalSoldQuantity;
    public List<StockDetailBySupplier> StockBySupplier { get; set; }
}

public class StockDetailBySupplier
{
    public string SupplierId { get; set; }
    public string SupplierName { get; set; }
    public decimal PurchasedQuantity { get; set; }
    public decimal SoldQuantity { get; set; }
    public decimal AvailableQuantity => PurchasedQuantity - SoldQuantity;
    public List<StockDetailByWarehouse> StockByWarehouse { get; set; }
}

public class StockDetailByWarehouse
{
    public string WarehouseId { get; set; }
    public string WarehouseName { get; set; }
    public decimal PurchasedQuantity { get; set; }
    public decimal SoldQuantity { get; set; }
    public decimal AvailableQuantity => PurchasedQuantity - SoldQuantity;
    public List<PurchaseOrderStockInfo> PurchaseOrders { get; set; }
    public List<SalesOrderStockInfo> SalesOrders { get; set; }
}

public class PurchaseOrderStockInfo
{
    public string PurchaseOrderId { get; set; }
    public string ChallanNo { get; set; }
    public DateTime OrderDate { get; set; }
    public string SupplierId { get; set; }
    public string SupplierName { get; set; }
    public string WarehouseId { get; set; }
    public string WarehouseName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}

public class SalesOrderStockInfo
{
    public string SalesOrderId { get; set; }
    public string InvoiceNo { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string WarehouseId { get; set; }
    public string WarehouseName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
}
