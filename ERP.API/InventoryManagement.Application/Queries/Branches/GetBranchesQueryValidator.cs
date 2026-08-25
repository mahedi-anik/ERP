using FluentValidation;

namespace InventoryManagement.Application.Queries.Branches;

public class GetBranchesQueryValidator : AbstractValidator<GetBranchesQuery>
{

    public GetBranchesQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
