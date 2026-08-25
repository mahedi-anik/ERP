using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsTotalQueryValidator : AbstractValidator<GetAdjustmentsTotalQuery>
{
    public GetAdjustmentsTotalQueryValidator() { }
}
