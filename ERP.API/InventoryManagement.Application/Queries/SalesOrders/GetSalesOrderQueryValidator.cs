using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrderQueryValidator(ISalesOrderRepository repository)
    : AbstractValidator<GetSalesOrderQuery>
{ }
