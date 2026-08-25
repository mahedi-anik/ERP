using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Departments;

public class GetDepartmentQueryValidator(IDepartmentRepository repository)
    : AbstractValidator<GetDepartmentQuery>
{ }
