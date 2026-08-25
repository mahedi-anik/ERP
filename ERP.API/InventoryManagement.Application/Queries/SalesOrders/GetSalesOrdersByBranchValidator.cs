using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrdersByBranchValidator(
    ISalesOrderRepository repository
) : AbstractValidator<GetSalesOrdersByBranchQuery>
{ }
