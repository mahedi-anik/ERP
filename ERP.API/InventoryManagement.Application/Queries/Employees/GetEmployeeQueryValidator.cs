using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Employees;

public class GetEmployeeQueryValidator(IEmployeeRepository repository)
    : AbstractValidator<GetEmployeeQuery>
{ }
