using FluentValidation;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationsQueryValidator : AbstractValidator<GetDesignationsQuery>
{

    public GetDesignationsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
