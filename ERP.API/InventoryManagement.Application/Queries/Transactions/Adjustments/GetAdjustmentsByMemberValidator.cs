using FluentValidation;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsByMemberValidator : AbstractValidator<GetAdjustmentsByMemberQuery>
{
    public GetAdjustmentsByMemberValidator() { }
}
