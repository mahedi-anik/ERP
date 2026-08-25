using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationQueryValidator(IDesignationRepository repository)
    : AbstractValidator<GetDesignationQuery>
{ }
