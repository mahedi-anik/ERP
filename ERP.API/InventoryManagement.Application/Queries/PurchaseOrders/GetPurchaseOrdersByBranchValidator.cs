using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrdersByBranchValidator(
    IPurchaseOrderRepository repository
) : AbstractValidator<GetPurchaseOrdersByBranchQuery>
{ }
