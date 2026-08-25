using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Customers;

public class GetCustomerQueryValidator(ICustomerRepository repository)
    : AbstractValidator<GetCustomerQuery>
{ }
