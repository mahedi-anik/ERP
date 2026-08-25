using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Suppliers;

public class GetSupplierQueryValidator(ISupplierRepository repository)
    : AbstractValidator<GetSupplierQuery>
{ }
