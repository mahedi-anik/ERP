using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrderQueryValidator(IPurchaseOrderRepository repository)
    : AbstractValidator<GetPurchaseOrderQuery>
{ }
