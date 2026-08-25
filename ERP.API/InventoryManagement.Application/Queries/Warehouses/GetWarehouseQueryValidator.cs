using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Warehouses;

public class GetWarehouseQueryValidator(IWarehouseRepository repository)
    : AbstractValidator<GetWarehouseQuery>
{ }
