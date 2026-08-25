using FluentValidation;

namespace InventoryManagement.Application.Queries.UnitOfMeasurements;

public class GetUnitOfMeasurementsQueryValidator : AbstractValidator<GetUnitOfMeasurementsQuery>
{

    public GetUnitOfMeasurementsQueryValidator()
    {
        RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }

}
