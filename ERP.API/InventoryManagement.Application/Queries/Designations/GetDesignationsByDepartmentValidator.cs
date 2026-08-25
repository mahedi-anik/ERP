using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationsByDepartmentValidator(
    IDesignationRepository repository
) : AbstractValidator<GetDesignationsByDepartmentQuery>
{ }
