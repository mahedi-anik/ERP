using FluentValidation;

namespace InventoryManagement.Application.Queries.Stock;

public class GetAllStocksByBranchQueryValidator : AbstractValidator<GetAllStocksByBranchQuery>
{
    public GetAllStocksByBranchQueryValidator()
    {
        RuleFor(x => x.BranchId)
            .NotEmpty().WithMessage("BranchId is required");
    }
}
