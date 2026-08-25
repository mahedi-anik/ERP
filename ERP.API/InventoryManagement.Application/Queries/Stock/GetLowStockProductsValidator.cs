using FluentValidation;

namespace InventoryManagement.Application.Queries.Stock;

public class GetLowStockProductsValidator : AbstractValidator<GetLowStockProductsQuery>
{
    public GetLowStockProductsValidator()
    {
        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("BranchId is required");

        RuleFor(x => x.Threshold)
            .GreaterThan(0).WithMessage("Threshold must be greater than 0");
    }
}
