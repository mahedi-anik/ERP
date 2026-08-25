using FluentValidation;

namespace InventoryManagement.Application.Queries.Stock;

public class GetStockAvailabilityQueryValidator : AbstractValidator<GetStockAvailabilityQuery>
{
    public GetStockAvailabilityQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ProductId is required");

        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("BranchId is required");
    }
}
