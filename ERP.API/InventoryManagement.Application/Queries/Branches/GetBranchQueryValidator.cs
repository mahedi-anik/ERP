using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Queries.Branches;

public class GetBranchQueryValidator(IBranchRepository repository)
    : AbstractValidator<GetBranchQuery> { }
